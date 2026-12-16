namespace ReactorForge.Tests;

sealed class DictionaryCacheStore : IForgeCacheStore
{
    private readonly Dictionary<string, ForgeCacheRecord> _entries = CreateEntries();

    private static Dictionary<string, ForgeCacheRecord> CreateEntries()
    {
        var entries = new Dictionary<string, ForgeCacheRecord>(StringComparer.Ordinal);
        return entries;
    }

    public int Reads { get; private set; }

    public int Writes { get; private set; }

    public int Removes { get; private set; }

    public void ResetCounts()
    {
        Reads = 0;
        Writes = 0;
        Removes = 0;
    }

    public bool Contains(string scope, string url) => _entries.ContainsKey(Key(scope, url));

    public ForgeCacheRecord? Record(string scope, string url) =>
        _entries.TryGetValue(Key(scope, url), out var record) ? record : null;

    public ValueTask<ForgeCacheRecord?> ReadAsync(string scope, string url, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        Reads++;
        return ValueTask.FromResult(_entries.TryGetValue(Key(scope, url), out var record) ? record : null);
    }

    public ValueTask WriteAsync(
        string scope,
        string url,
        string json,
        DateTimeOffset storedAt,
        CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        Writes++;
        _entries[Key(scope, url)] = new ForgeCacheRecord(json, storedAt);
        return ValueTask.CompletedTask;
    }

    public ValueTask RemoveAsync(string scope, string url, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        Removes++;
        _entries.Remove(Key(scope, url));
        return ValueTask.CompletedTask;
    }

    public ValueTask ClearAsync(string? scope, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        if (scope is null)
        {
            _entries.Clear();
            return ValueTask.CompletedTask;
        }

        var prefix = scope + "\n";
        foreach (var key in _entries.Keys.Where(key => key.StartsWith(prefix, StringComparison.Ordinal)).ToArray())
        {
            _entries.Remove(key);
        }

        return ValueTask.CompletedTask;
    }

    private static string Key(string scope, string url) => scope + "\n" + url;
}
