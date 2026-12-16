using System.Security.Cryptography;
using System.Text;

namespace ReactorForge.Tests;

public sealed class ForgeFileCacheStoreTests
{
    [Fact]
    public async Task Write_then_read_returns_the_body_and_the_timestamp()
    {
        var storedAt = new DateTimeOffset(2026, 12, 16, 8, 30, 0, TimeSpan.Zero);
        await using var directory = new TempDirectory();
        var store = new ForgeFileCacheStore(directory.Path);

        await store.WriteAsync("ada", "http://localhost/one", """{"version":"1"}""", storedAt);
        var record = await store.ReadAsync("ada", "http://localhost/one");

        Assert.NotNull(record);
        Assert.Equal("""{"version":"1"}""", record.Json);
        Assert.Equal(storedAt, record.StoredAt);
    }

    [Fact]
    public async Task A_later_write_replaces_the_file()
    {
        var first = new DateTimeOffset(2026, 12, 16, 8, 0, 0, TimeSpan.Zero);
        var second = first.AddHours(1);
        await using var directory = new TempDirectory();
        var store = new ForgeFileCacheStore(directory.Path);

        await store.WriteAsync("", "http://localhost/one", "one", first);
        await store.WriteAsync("", "http://localhost/one", "two", second);
        var record = await store.ReadAsync("", "http://localhost/one");

        Assert.NotNull(record);
        Assert.Equal("two", record.Json);
        Assert.Equal(second, record.StoredAt);
    }

    [Fact]
    public async Task Clear_removes_one_scope_and_leaves_the_other()
    {
        await using var directory = new TempDirectory();
        var store = new ForgeFileCacheStore(directory.Path);
        var when = DateTimeOffset.UnixEpoch;
        await store.WriteAsync("ada", "http://localhost/one", "ada", when);
        await store.WriteAsync("grace", "http://localhost/one", "grace", when);

        await store.ClearAsync("ada");

        Assert.Null(await store.ReadAsync("ada", "http://localhost/one"));
        var grace = await store.ReadAsync("grace", "http://localhost/one");
        Assert.NotNull(grace);
        Assert.Equal("grace", grace.Json);

        await store.ClearAsync(null);
        Assert.Null(await store.ReadAsync("grace", "http://localhost/one"));
    }

    [Fact]
    public async Task Remove_deletes_one_url()
    {
        await using var directory = new TempDirectory();
        var store = new ForgeFileCacheStore(directory.Path);
        var when = DateTimeOffset.UnixEpoch;
        await store.WriteAsync("", "http://localhost/one", "one", when);
        await store.WriteAsync("", "http://localhost/two", "two", when);

        await store.RemoveAsync("", "http://localhost/one");

        Assert.Null(await store.ReadAsync("", "http://localhost/one"));
        Assert.Equal("two", (await store.ReadAsync("", "http://localhost/two"))?.Json);
    }

    [Fact]
    public async Task The_folder_is_a_hash_of_the_scope()
    {
        await using var directory = new TempDirectory();
        var store = new ForgeFileCacheStore(directory.Path);
        await store.WriteAsync("user/1", "http://localhost/one", "body", DateTimeOffset.UnixEpoch);

        var folder = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("user/1")));
        Assert.True(Directory.Exists(System.IO.Path.Combine(directory.Path, folder)));
        Assert.False(Directory.Exists(System.IO.Path.Combine(directory.Path, "user/1")));
    }

    [Fact]
    public void A_blank_directory_is_rejected()
    {
        var error = Assert.Throws<ArgumentException>(() => new ForgeFileCacheStore(" "));

        Assert.Equal("directory", error.ParamName);
    }

    private sealed class TempDirectory : IAsyncDisposable
    {
        public TempDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "reactor-forge-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public ValueTask DisposeAsync()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }

            return ValueTask.CompletedTask;
        }
    }
}
