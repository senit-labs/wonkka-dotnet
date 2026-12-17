using System;
using System.Collections.Generic;

namespace Wonkka;

/// <summary>
/// A request the API refused. Branch on <see cref="Code"/>, which never
/// changes; the message is for people.
/// </summary>
public sealed class WonkkaException : Exception
{
    public WonkkaException(
        string code,
        string message,
        int status,
        string? requestId,
        IReadOnlyList<ErrorIssuesItem> issues)
        : base(message)
    {
        Code = code;
        Status = status;
        RequestId = requestId;
        Issues = issues;
    }

    /// <summary>The stable name of what went wrong: "order.cannot_move".</summary>
    public string Code { get; }

    /// <summary>The HTTP status of the answer.</summary>
    public int Status { get; }

    /// <summary>What to quote when asking Wonkka about this request.</summary>
    public string? RequestId { get; }

    /// <summary>Each field the API did not accept; empty for any other refusal.</summary>
    public IReadOnlyList<ErrorIssuesItem> Issues { get; }
}

/// <summary>
/// The request never got an answer: the connection failed, or it took longer
/// than the timeout. The cause is the inner exception, a
/// <see cref="TimeoutException"/> when it was the timeout.
/// </summary>
public sealed class WonkkaConnectionException : Exception
{
    public WonkkaConnectionException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// A webhook that does not come from Wonkka, was altered on the way, or is
/// older than the tolerance.
/// </summary>
public sealed class WebhookVerificationException : Exception
{
    public WebhookVerificationException(string message)
        : base(message)
    {
    }
}
