using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Wonkka;

/// <summary>The check of what Wonkka sends to a webhook endpoint.</summary>
public static class Webhooks
{
    private static readonly TimeSpan DefaultTolerance = TimeSpan.FromSeconds(300);

    /// <summary>
    /// The event of a webhook, once its signature is checked.
    /// </summary>
    /// <param name="body">The raw request body, before any parsing.</param>
    /// <param name="headers">The request's headers; names in any casing.</param>
    /// <param name="secret">The endpoint's signing secret (<c>whsec_...</c>).</param>
    /// <param name="tolerance">How far from now it may have been sent; 5 minutes by default.</param>
    /// <exception cref="WebhookVerificationException">
    /// The request does not come from Wonkka, was altered, or is too old.
    /// </exception>
    public static Event Verify(
        string body,
        IDictionary<string, string> headers,
        string secret,
        TimeSpan? tolerance = null)
    {
        var found = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in headers) found[header.Key] = header.Value;
        found.TryGetValue("webhook-id", out var id);
        found.TryGetValue("webhook-timestamp", out var timestamp);
        found.TryGetValue("webhook-signature", out var signatures);
        if (string.IsNullOrEmpty(id)
            || string.IsNullOrEmpty(timestamp)
            || string.IsNullOrEmpty(signatures))
        {
            throw new WebhookVerificationException(
                "The webhook is missing its signature headers.");
        }

        if (!long.TryParse(timestamp, NumberStyles.Integer, CultureInfo.InvariantCulture, out var sentAt))
            throw new WebhookVerificationException("The webhook is too old.");
        var age = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - sentAt;
        if (Math.Abs(age) > (tolerance ?? DefaultTolerance).TotalSeconds)
            throw new WebhookVerificationException("The webhook is too old.");

        if (string.IsNullOrEmpty(secret))
            throw new WebhookVerificationException("The webhook secret is empty.");
        const string prefix = "whsec_";
        byte[] key;
        try
        {
            key = Convert.FromBase64String(
                secret.StartsWith(prefix, StringComparison.Ordinal)
                    ? secret[prefix.Length..]
                    : secret);
        }
        catch (FormatException)
        {
            throw new WebhookVerificationException("The webhook secret is not valid.");
        }

        // An empty key would accept a signature anyone can compute.
        if (key.Length == 0)
            throw new WebhookVerificationException("The webhook secret is empty.");

        var expected = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes($"{id}.{timestamp}.{body}"));
        // The largest buffer a signature of the right size decodes to.
        var sent = new byte[expected.Length + 2];
        foreach (var signature in signatures.Split(' '))
        {
            var comma = signature.IndexOf(',');
            if (comma < 0 || signature[..comma] != "v1") continue;
            if (!Convert.TryFromBase64String(signature[(comma + 1)..], sent, out var written))
                continue;
            if (CryptographicOperations.FixedTimeEquals(sent.AsSpan(0, written), expected))
            {
                return JsonSerializer.Deserialize<Event>(body, WonkkaJson.Options)
                    ?? throw new WebhookVerificationException("The webhook has no event.");
            }
        }

        throw new WebhookVerificationException("The webhook's signature does not match.");
    }
}
