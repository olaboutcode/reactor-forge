using ReactorForge;

namespace ReactorForge.MauiPlayground;

/// <summary>
/// Holds the document JSON the preview already parsed, keyed by the share URL.
/// <see cref="ForgeView"/> reads it with <see cref="ForgeCachePolicy.CacheOnly"/> and sends no second request.
/// The playground response is an entry, and a load expects the document itself.
/// </summary>
internal sealed class PlaygroundDocuments : IForgeCacheStore
{
    internal const string Scope = "playground";

    internal static PlaygroundDocuments Shared { get; } = new();

    private readonly Lock gate = new();

    private readonly Dictionary<string, ForgeCacheRecord> records = [with(StringComparer.Ordinal)];

    public ValueTask<ForgeCacheRecord?> ReadAsync(string scope, string url, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        lock (gate)
        {
            return new(records.TryGetValue(Key(scope, url), out var record) ? record : null);
        }
    }

    public ValueTask WriteAsync(
        string scope,
        string url,
        string json,
        DateTimeOffset storedAt,
        CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        lock (gate)
        {
            records[Key(scope, url)] = new ForgeCacheRecord(json, storedAt);
        }

        return ValueTask.CompletedTask;
    }

    public ValueTask RemoveAsync(string scope, string url, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        lock (gate)
        {
            records.Remove(Key(scope, url));
        }

        return ValueTask.CompletedTask;
    }

    public ValueTask ClearAsync(string? scope, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        lock (gate)
        {
            if (scope is null)
            {
                records.Clear();
                return ValueTask.CompletedTask;
            }

            var prefix = scope + "\u001f";
            var keys = records.Keys.Where(key => key.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
            foreach (var key in keys)
            {
                records.Remove(key);
            }
        }

        return ValueTask.CompletedTask;
    }

    private static string Key(string scope, string url) => scope + "\u001f" + url;
}
