using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Wonkka;

/// <summary>What a <see cref="WonkkaClient"/> can be told besides its key.</summary>
public sealed class WonkkaClientOptions
{
    public string BaseUrl { get; init; } = "https://api.wonkka.app/v1";

    /// <summary>How long to wait for each answer; 30 seconds by default.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// How many times a request that failed on the way or on Wonkka's side is
    /// sent again. 2 by default; 0 never retries.
    /// </summary>
    public int MaxRetries { get; init; } = 2;

    /// <summary>
    /// The <see cref="System.Net.Http.HttpClient"/> to send with, for an
    /// application that shares one (<c>IHttpClientFactory</c>) or tests. It is
    /// neither configured nor disposed by the client.
    /// </summary>
    public HttpClient? HttpClient { get; init; }
}

/// <summary>
/// The Wonkka API. Its resources (<c>wonkka.Products</c>, <c>wonkka.Orders</c>…)
/// are generated from the API's contract; this part is what they run on.
/// One instance can be shared by the whole application.
/// </summary>
public sealed partial class WonkkaClient : IDisposable
{
    /// <summary>The SDK's version, as the <c>User-Agent</c> sends it.</summary>
    public const string Version = "1.5.0";

    // The longest the client waits because the API asked it to.
    private const double LongestWaitSeconds = 60;

    // The hosts http is allowed towards: the machine itself.
    private static readonly HashSet<string> LocalHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "localhost", "127.0.0.1", "[::1]", "host.docker.internal",
    };

    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly TimeSpan _timeout;
    private readonly int _maxRetries;
    private readonly HttpClient _http;
    private readonly bool _ownsHttp;

    public WonkkaClient(string apiKey, WonkkaClientOptions? options = null)
    {
        if (string.IsNullOrEmpty(apiKey))
            throw new ArgumentException("An API key is required.", nameof(apiKey));
        options ??= new WonkkaClientOptions();
        if (!Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var address)
            || !(address.Scheme == Uri.UriSchemeHttps
                || (address.Scheme == Uri.UriSchemeHttp && LocalHosts.Contains(address.Host))))
        {
            // Anything else would carry the key in the clear.
            throw new ArgumentException(
                "The base URL must use https (http is only for a local address).",
                nameof(options));
        }
        _apiKey = apiKey;
        _baseUrl = options.BaseUrl.TrimEnd('/');
        _timeout = options.Timeout;
        _maxRetries = Math.Max(options.MaxRetries, 0);
        _ownsHttp = options.HttpClient is null;
        // The timeout is kept per request, so a shared client is left as it is.
        _http = options.HttpClient
            ?? new HttpClient { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
    }

    /// <summary>
    /// Every item of a list, page after page:
    /// <code>
    /// await foreach (var product in wonkka.Paginate(
    ///     wonkka.Products.ListAsync, new ProductsListParams { Limit = 100 }))
    /// </code>
    /// </summary>
    public async IAsyncEnumerable<TItem> Paginate<TQuery, TPage, TItem>(
        Func<TQuery?, CancellationToken, Task<TPage>> list,
        ICursorQuery<TQuery, TItem> query,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
        where TQuery : class
        where TPage : IPage<TItem>
    {
        var cursor = query.Cursor;
        while (true)
        {
            var page = await list(query.WithCursor(cursor), cancellationToken).ConfigureAwait(false);
            foreach (var item in page.Data) yield return item;
            // The events feed keeps its cursor on an empty page: nothing is left.
            if (string.IsNullOrEmpty(page.NextCursor) || page.Data.Count == 0) yield break;
            cursor = page.NextCursor;
        }
    }

    public void Dispose()
    {
        if (_ownsHttp) _http.Dispose();
    }

    /// <summary>
    /// An id as one segment of a path. <c>.</c> and <c>..</c> are refused: a
    /// URL reads them as "this folder" and "the one above", however they are
    /// encoded, so the request would reach another endpoint.
    /// </summary>
    internal static string PathId(string id)
    {
        if (id is "." or "..")
            throw new ArgumentException($"\"{id}\" is not an id.", nameof(id));
        return Uri.EscapeDataString(id);
    }

    internal async Task<T> RequestAsync<T>(
        HttpMethod method,
        string path,
        IEnumerable<(string Name, object? Value)>? query,
        object? body,
        CancellationToken cancellationToken)
    {
        var url = new StringBuilder(_baseUrl).Append(path);
        var separator = '?';
        foreach (var (name, value) in query ?? [])
        {
            if (value is null) continue;
            url.Append(separator)
                .Append(Uri.EscapeDataString(name))
                .Append('=')
                .Append(Uri.EscapeDataString(QueryValue(value)));
            separator = '&';
        }

        var json = body is null
            ? null
            : JsonSerializer.Serialize(body, body.GetType(), WonkkaJson.Options);
        // One key for every attempt of this call: a write that was applied but
        // whose answer was lost is answered again, never applied twice.
        var idempotencyKey = method == HttpMethod.Get ? null : Guid.NewGuid().ToString();

        for (var attempt = 0; ; attempt++)
        {
            TimeSpan wait;
            try
            {
                return await SendAsync<T>(method, url.ToString(), json, idempotencyKey, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (WonkkaConnectionException) when (attempt < _maxRetries)
            {
                wait = WaitBefore(attempt + 1, null);
            }
            catch (RefusedException refused) when (refused.Again && attempt < _maxRetries)
            {
                wait = WaitBefore(attempt + 1, refused.RetryAfter);
            }
            catch (RefusedException refused)
            {
                throw refused.Error;
            }

            await Task.Delay(wait, cancellationToken).ConfigureAwait(false);
        }
    }

    // One attempt. A request message cannot be sent twice, so each builds its own.
    private async Task<T> SendAsync<T>(
        HttpMethod method,
        string url,
        string? json,
        string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Headers.TryAddWithoutValidation("User-Agent", $"wonkka-dotnet/{Version}");
        if (idempotencyKey is not null)
            request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
        if (json is not null)
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_timeout);
        try
        {
            using var response = await _http.SendAsync(request, timeout.Token).ConfigureAwait(false);
            var text = await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                var error = Refused(response, text);
                throw new RefusedException(
                    error,
                    Retryable(error.Status) || error.Code == "idempotency.in_progress",
                    RetryAfterHeader(response));
            }
            if (text.Length > 0 && JsonSerializer.Deserialize<T>(text, WonkkaJson.Options) is { } answer)
                return answer;
            throw new WonkkaException(
                "server.error",
                "The API answered with an empty body.",
                (int)response.StatusCode,
                RequestIdHeader(response),
                []);
        }
        catch (OperationCanceledException cause) when (!cancellationToken.IsCancellationRequested)
        {
            // Ours fired, not the caller's.
            throw new WonkkaConnectionException(
                $"The request to Wonkka got no answer in {_timeout.TotalSeconds.ToString(CultureInfo.InvariantCulture)} seconds.",
                new TimeoutException(cause.Message, cause));
        }
        catch (Exception cause) when (cause is HttpRequestException or System.IO.IOException)
        {
            throw new WonkkaConnectionException("The request to Wonkka got no answer.", cause);
        }
    }

    // The statuses that say "send it again": nothing was wrong with the request.
    private static bool Retryable(int status) =>
        status is 408 or 429 or 500 or 502 or 503 or 504;

    // The wait before retry number `attempt`: what the API asked, or a growing one.
    private static TimeSpan WaitBefore(int attempt, double? retryAfter)
    {
        if (retryAfter is { } asked)
            return TimeSpan.FromSeconds(Math.Min(asked, LongestWaitSeconds));
        var ceiling = Math.Min(0.5 * Math.Pow(2, attempt - 1), 8);
        return TimeSpan.FromSeconds(ceiling * (0.5 + Random.Shared.NextDouble() / 2));
    }

    private static double? RetryAfterHeader(HttpResponseMessage response) =>
        response.Headers.TryGetValues("Retry-After", out var values)
        && double.TryParse(
            values.FirstOrDefault(),
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out var seconds)
        && seconds >= 0
            ? seconds
            : null;

    // An answer that was a refusal, with what deciding on a retry needs.
    private sealed class RefusedException(WonkkaException error, bool again, double? retryAfter)
        : Exception(error.Message)
    {
        public WonkkaException Error { get; } = error;

        public bool Again { get; } = again;

        public double? RetryAfter { get; } = retryAfter;
    }

    // The API reads booleans as JSON writes them, and numbers without a culture.
    private static string QueryValue(object value) => value switch
    {
        string text => text,
        bool flag => flag ? "true" : "false",
        IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "",
    };

    private static string? RequestIdHeader(HttpResponseMessage response) =>
        response.Headers.TryGetValues("x-request-id", out var values)
            ? values.FirstOrDefault()
            : null;

    /// <summary>
    /// The API's error out of an answer, whatever came back: a proxy in
    /// between may answer with something that is not the API's JSON.
    /// </summary>
    private static WonkkaException Refused(HttpResponseMessage response, string text)
    {
        var status = (int)response.StatusCode;
        string? code = null;
        string? message = null;
        string? requestId = null;
        var issues = new List<ErrorIssuesItem>();
        try
        {
            using var document = JsonDocument.Parse(text);
            var answer = document.RootElement;
            if (answer.ValueKind == JsonValueKind.Object)
            {
                code = Text(answer, "code");
                message = Text(answer, "message");
                requestId = Text(answer, "request_id");
                if (answer.TryGetProperty("issues", out var list)
                    && list.ValueKind == JsonValueKind.Array)
                {
                    foreach (var issue in list.EnumerateArray())
                    {
                        if (issue.ValueKind != JsonValueKind.Object) continue;
                        issues.Add(new ErrorIssuesItem
                        {
                            Path = Text(issue, "path") ?? "",
                            Message = Text(issue, "message") ?? "",
                        });
                    }
                }
            }
        }
        catch (JsonException)
        {
        }

        return new WonkkaException(
            code ?? "server.error",
            message ?? $"The request failed with status {status}.",
            status,
            string.IsNullOrEmpty(requestId) ? RequestIdHeader(response) : requestId,
            issues);
    }

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
