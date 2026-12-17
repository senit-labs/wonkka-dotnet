using System.Collections.Generic;

namespace Wonkka;

/// <summary>One page of a list, as every list endpoint answers.</summary>
public interface IPage<out T>
{
    IReadOnlyList<T> Data { get; }

    /// <summary>Where the next page starts; null on the last one.</summary>
    string? NextCursor { get; }
}

/// <summary>
/// The query of a list endpoint: it knows which items its list holds, so
/// <see cref="WonkkaClient.Paginate"/> can be called without naming types.
/// </summary>
public interface ICursorQuery<out TSelf, out TItem>
{
    string? Cursor { get; }

    /// <summary>The same query, starting at another page.</summary>
    TSelf WithCursor(string? cursor);
}
