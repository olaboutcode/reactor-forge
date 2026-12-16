#pragma warning disable MA0048 // Cases of one policy share this file.

namespace ReactorForge;

/// <summary>
/// How a load uses the document store.
/// <see cref="None"/> fetches and leaves the store unread.
/// <see cref="NetworkFirst(System.TimeSpan?)"/> fetches, writes a success, and renders a fresh stored body when the request fails.
/// <see cref="CacheFirst(System.TimeSpan?)"/> renders a fresh stored body, then fetches. A failed fetch renders the stored body, including an expired one.
/// <see cref="CacheOnly()"/> renders the stored body and sends no request.
/// </summary>
public abstract record ForgeCachePolicy
{
    /// <summary>
    /// Fetches every load. The store is left unread and unwritten.
    /// </summary>
    public static ForgeCachePolicy None { get; } = new Unstored();

    /// <summary>
    /// Fetches, and writes the body when it parses.
    /// A failed request renders a fresh stored body.
    /// A null <paramref name="maxAge"/> stays fresh until a newer body arrives or the app clears that entry.
    /// </summary>
    /// <param name="maxAge">How long a stored body stays fresh. A negative age is rejected.</param>
    public static ForgeCachePolicy NetworkFirst(TimeSpan? maxAge = null) => new Network(Checked(maxAge));

    /// <summary>
    /// Renders a fresh stored body, then fetches.
    /// A failed request renders the stored body, including an expired one.
    /// A null <paramref name="maxAge"/> stays fresh until a newer body arrives or the app clears that entry.
    /// </summary>
    /// <param name="maxAge">How long a stored body stays fresh. A negative age is rejected.</param>
    public static ForgeCachePolicy CacheFirst(TimeSpan? maxAge = null) => new First(Checked(maxAge));

    /// <summary>
    /// Renders the stored body and sends no request.
    /// A missing body fails.
    /// </summary>
    public static ForgeCachePolicy CacheOnly() => new Only();

    private protected ForgeCachePolicy(CacheKind kind, TimeSpan? maxAge)
    {
        Kind = kind;
        MaxAge = maxAge;
    }

    internal CacheKind Kind { get; }

    internal TimeSpan? MaxAge { get; }

    internal enum CacheKind
    {
        None,
        NetworkFirst,
        CacheFirst,
        CacheOnly,
    }

    private static TimeSpan? Checked(TimeSpan? maxAge) =>
        maxAge < TimeSpan.Zero ? throw new ArgumentOutOfRangeException(nameof(maxAge)) : maxAge;

    private sealed record Unstored() : ForgeCachePolicy(CacheKind.None, maxAge: null);

    private sealed record Network : ForgeCachePolicy
    {
        internal Network(TimeSpan? maxAge)
            : base(CacheKind.NetworkFirst, maxAge)
        {
        }
    }

    private sealed record First : ForgeCachePolicy
    {
        internal First(TimeSpan? maxAge)
            : base(CacheKind.CacheFirst, maxAge)
        {
        }
    }

    private sealed record Only() : ForgeCachePolicy(CacheKind.CacheOnly, null);
}
