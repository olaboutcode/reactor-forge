using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ReactorForge;

/// <summary>
/// Stores one structure document per scope and URL as a file.
/// The folder name is the ordinal SHA-256 of the scope. The file name is the ordinal SHA-256 of the URL.
/// The file starts with the timestamp the service passed, then the structure JSON.
/// A lowered sibling uses the same name with a <c>.lowered</c> suffix. Remove deletes both.
/// A write replaces the file through a temporary file.
/// </summary>
public sealed class ForgeFileCacheStore : IForgeCacheStore
{
    private readonly string _directory;

    private readonly Lock _gate = new();

    /// <summary>
    /// Stores files under <paramref name="directory"/>. The directory is created on the first write.
    /// </summary>
    public ForgeFileCacheStore(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = directory;
    }

    /// <inheritdoc />
    public ValueTask<ForgeCacheRecord?> ReadAsync(string scope, string url, CancellationToken cancellation = default)
    {
        Require(scope, url);
        cancellation.ThrowIfCancellationRequested();
        lock (_gate)
        {
            return ValueTask.FromResult(Read(scope, url));
        }
    }

    /// <inheritdoc />
    public ValueTask WriteAsync(
        string scope,
        string url,
        string json,
        DateTimeOffset storedAt,
        CancellationToken cancellation = default)
    {
        Require(scope, url);
        ArgumentNullException.ThrowIfNull(json);
        cancellation.ThrowIfCancellationRequested();
        lock (_gate)
        {
            Write(scope, url, json, storedAt);
        }

        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask RemoveAsync(string scope, string url, CancellationToken cancellation = default)
    {
        Require(scope, url);
        cancellation.ThrowIfCancellationRequested();
        lock (_gate)
        {
            Remove(scope, url);
        }

        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask ClearAsync(string? scope, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (scope is null)
            {
                ClearAll();
            }
            else
            {
                ClearScope(scope);
            }
        }

        return ValueTask.CompletedTask;
    }

    private ForgeCacheRecord? Read(string scope, string url)
    {
        var path = PathOf(scope, url);
        if (!File.Exists(path))
        {
            return null;
        }

        var text = File.ReadAllText(path);
        var split = text.IndexOf('\n');
        if (split <= 0
            || !DateTimeOffset.TryParse(
                text[..split].TrimEnd('\r'),
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out var storedAt))
        {
            File.Delete(path);
            return null;
        }

        return new ForgeCacheRecord(text[(split + 1)..], storedAt);
    }

    private void Write(string scope, string url, string json, DateTimeOffset storedAt)
    {
        var path = PathOf(scope, url);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var body = storedAt.ToString("o", CultureInfo.InvariantCulture) + "\n" + json;
        File.WriteAllText(temporary, body, Encoding.UTF8);
        File.Move(temporary, path, overwrite: true);
    }

    private void Remove(string scope, string url)
    {
        Delete(PathOf(scope, url));
        Delete(LoweredPath(scope, url));
    }

    internal ForgeDocument? TryReadLowered(string scope, string url, string json)
    {
        lock (_gate)
        {
            var path = LoweredPath(scope, url);
            return File.Exists(path) ? Internals.LoweredFile.TryRead(path, json) : null;
        }
    }

    internal bool TryWriteLowered(string scope, string url, ForgeDocument document)
    {
        lock (_gate)
        {
            var path = LoweredPath(scope, url);
            if (File.Exists(path))
            {
                return true;
            }

            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
            return Internals.LoweredFile.TryWrite(path, document);
        }
    }

    internal string LoweredPath(string scope, string url) =>
        System.IO.Path.Combine(_directory, Hash(scope), Hash(url) + ".lowered");

    private static void Delete(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private void ClearScope(string scope)
    {
        var directory = System.IO.Path.Combine(_directory, Hash(scope));
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private void ClearAll()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private string PathOf(string scope, string url) =>
        System.IO.Path.Combine(_directory, Hash(scope), Hash(url) + ".json");

    private static string Hash(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    private static void Require(string scope, string url)
    {
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(url);
    }
}
