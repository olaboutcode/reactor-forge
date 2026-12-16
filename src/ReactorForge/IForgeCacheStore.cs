namespace ReactorForge;

/// <summary>
/// Stores a structure document for a scope and a URL.
/// The service decides when to read or write. The store does not interpret the JSON.
/// The app owns the lifetime. The service does not dispose the store.
/// </summary>
public interface IForgeCacheStore
{
    /// <summary>
    /// Returns the body stored for <paramref name="scope"/> and <paramref name="url"/>, or null when it is missing.
    /// </summary>
    ValueTask<ForgeCacheRecord?> ReadAsync(string scope, string url, CancellationToken cancellation = default);

    /// <summary>
    /// Replaces the body stored for <paramref name="scope"/> and <paramref name="url"/>.
    /// </summary>
    ValueTask WriteAsync(string scope, string url, string json, DateTimeOffset storedAt, CancellationToken cancellation = default);

    /// <summary>
    /// Removes the body stored for <paramref name="scope"/> and <paramref name="url"/>.
    /// A missing body stays missing.
    /// </summary>
    ValueTask RemoveAsync(string scope, string url, CancellationToken cancellation = default);

    /// <summary>
    /// Removes one <paramref name="scope"/>, or every scope when <paramref name="scope"/> is null.
    /// </summary>
    ValueTask ClearAsync(string? scope, CancellationToken cancellation = default);
}
