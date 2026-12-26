using System.Collections;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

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
    public async Task A_lowered_file_round_trips_and_remove_deletes_it()
    {
        const string url = "http://localhost/one";
        const string payload = """
            { "version": "file-round", "pages": { "home": { "name": "label", "value": "title" } } }
            """;
        Forge.ClearComponents();
        var document = Forge.Parse(payload);
        await using var directory = new TempDirectory();
        var store = new ForgeFileCacheStore(directory.Path);
        await store.WriteAsync("ada", url, payload, DateTimeOffset.UnixEpoch);
        Assert.True(store.TryWriteLowered("ada", url, document));
        Forge.ClearDocuments();

        var restored = store.TryReadLowered("ada", url, payload);
        Assert.NotNull(restored);
        Assert.Equal("file-round", restored.Version);
        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(
            restored,
            "home",
            JsonNode.Parse("""{"title":"Ada"}""")!));
        Assert.Equal("Ada", Text(label));

        await store.RemoveAsync("ada", url);

        Assert.Null(await store.ReadAsync("ada", url));
        Assert.False(File.Exists(store.LoweredPath("ada", url)));
        Forge.ClearDocuments();
    }

    [Fact]
    public void A_lowered_file_round_trips_a_count()
    {
        const string url = "http://localhost/count";
        const string payload = """
            {
              "version": "file-count",
              "pages": {
                "home": { "name": "label", "value": { "count": [ { "path": "amounts" } ] } }
              }
            }
            """;
        Forge.ClearComponents();
        var document = Forge.Parse(payload);
        using var directory = new TempDirectorySync();
        var store = new ForgeFileCacheStore(directory.Path);
        Assert.True(store.TryWriteLowered("", url, document));
        Forge.ClearDocuments();

        var restored = store.TryReadLowered("", url, payload);
        Assert.NotNull(restored);
        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(
            restored,
            "home",
            JsonNode.Parse("""{"amounts":[1,1]}""")!));
        Assert.Equal("2", Text(label));
        Forge.ClearDocuments();
    }

    [Fact]
    public void A_lowered_file_round_trips_a_min()
    {
        const string url = "http://localhost/min";
        const string payload = """
            {
              "version": "file-min",
              "pages": {
                "home": { "name": "label", "value": { "min": [ { "path": "amounts" } ] } }
              }
            }
            """;
        Forge.ClearComponents();
        var document = Forge.Parse(payload);
        using var directory = new TempDirectorySync();
        var store = new ForgeFileCacheStore(directory.Path);
        Assert.True(store.TryWriteLowered("", url, document));
        Forge.ClearDocuments();

        var restored = store.TryReadLowered("", url, payload);
        Assert.NotNull(restored);
        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(
            restored,
            "home",
            JsonNode.Parse("""{"amounts":[4,1]}""")!));
        Assert.Equal("1", Text(label));
        Forge.ClearDocuments();
    }

    [Fact]
    public void A_lowered_file_round_trips_a_contains()
    {
        const string url = "http://localhost/contains";
        const string payload = """
            {
              "version": "file-contains",
              "pages": {
                "home": { "name": "label", "value": { "contains": [ { "path": "title" }, "n" ] } }
              }
            }
            """;
        Forge.ClearComponents();
        var document = Forge.Parse(payload);
        using var directory = new TempDirectorySync();
        var store = new ForgeFileCacheStore(directory.Path);
        Assert.True(store.TryWriteLowered("", url, document));
        Forge.ClearDocuments();

        var restored = store.TryReadLowered("", url, payload);
        Assert.NotNull(restored);
        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(
            restored,
            "home",
            JsonNode.Parse("""{"title":"One"}""")!));
        Assert.Equal("true", Text(label));
        Forge.ClearDocuments();
    }

    [Fact]
    public void A_lowered_file_round_trips_a_scalar()
    {
        const string url = "http://localhost/scalar";
        const string payload = """
            {
              "version": "file-scalar",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": { "toLower": [ { "path": "title" } ] } },
                    { "name": "label", "value": { "substring": [ { "path": "title" }, 1, 3 ] } },
                    { "name": "label", "value": { "clamp": [ { "path": "score" }, 0, 5 ] } },
                    { "name": "label", "value": { "slice": [ { "path": "rows" }, 1 ] } }
                  ]
                }
              }
            }
            """;
        Forge.ClearComponents();
        var document = Forge.Parse(payload);
        using var directory = new TempDirectorySync();
        var store = new ForgeFileCacheStore(directory.Path);
        Assert.True(store.TryWriteLowered("", url, document));
        Forge.ClearDocuments();

        var restored = store.TryReadLowered("", url, payload);
        Assert.NotNull(restored);
        var data = JsonNode.Parse("""
            {
              "title": "Hello",
              "score": 7,
              "rows": [ { "title": "One" }, { "title": "Two" }, { "title": "Three" } ]
            }
            """)!;
        var shown = Assert.IsType<MauiReactor.VStack>(Forge.Render(restored, "home", data));
        Assert.Equal("hello", Text(Child(shown, 0)));
        Assert.Equal("ell", Text(Child(shown, 1)));
        Assert.Equal("5", Text(Child(shown, 2)));
        var slice = restored.Pages["home"].Children[3].ValueFormula;
        Assert.NotNull(slice);
        var sliced = Assert.IsType<JsonArray>(Evaluation.Run(slice, data, null));
        Assert.Equal("Two", sliced[0]?["title"]?.GetValue<string>());
        Assert.Equal("Three", sliced[1]?["title"]?.GetValue<string>());
        Forge.ClearDocuments();
    }

    [Fact]
    public void A_bad_catalog_stamp_deletes_the_lowered_file()
    {
        const string url = "http://localhost/one";
        const string payload = """
            { "version": "file-stamp", "pages": { "home": { "name": "label", "value": "title" } } }
            """;
        var document = Forge.Parse(payload);
        using var directory = new TempDirectorySync();
        var store = new ForgeFileCacheStore(directory.Path);
        Assert.True(store.TryWriteLowered("", url, document));
        var path = store.LoweredPath("", url);
        var bytes = File.ReadAllBytes(path);
        var at = Encoding.UTF8.GetString(bytes).IndexOf(PropertyTables.CatalogId, StringComparison.Ordinal);
        Assert.True(at > 0);
        bytes[at] ^= 0x1;
        File.WriteAllBytes(path, bytes);

        Assert.Null(store.TryReadLowered("", url, payload));
        Assert.False(File.Exists(path));
        Forge.ClearDocuments();
    }

    [Fact]
    public void A_lowered_file_for_another_version_is_deleted()
    {
        const string url = "http://localhost/one";
        const string payload = """
            { "version": "file-a", "pages": { "home": { "name": "label", "value": "title" } } }
            """;
        const string newer = """
            { "version": "file-b", "pages": { "home": { "name": "label", "value": "title" } } }
            """;
        var document = Forge.Parse(payload);
        using var directory = new TempDirectorySync();
        var store = new ForgeFileCacheStore(directory.Path);
        Assert.True(store.TryWriteLowered("", url, document));

        Assert.Null(store.TryReadLowered("", url, newer));
        Assert.False(File.Exists(store.LoweredPath("", url)));
        Forge.ClearDocuments();
    }

    [Fact]
    public void A_blank_directory_is_rejected()
    {
        var error = Assert.Throws<ArgumentException>(() => new ForgeFileCacheStore(" "));

        Assert.Equal("directory", error.ParamName);
    }

    private static VisualNode Child(VisualNode node, int index)
    {
        var type = node.GetType();
        while (type is not null)
        {
            var field = type.GetField("_internalChildren", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field?.GetValue(node) is System.Collections.IEnumerable children)
            {
                var found = 0;
                foreach (var child in children)
                {
                    if (found == index)
                    {
                        return (VisualNode)child;
                    }

                    found++;
                }
            }

            type = type.BaseType;
        }

        throw new InvalidOperationException("MauiReactor did not keep the child list.");
    }

    private static string Text(VisualNode label)
    {
        var bag = Bag(label);
        return bag.Contains(Microsoft.Maui.Controls.Label.TextProperty)
            ? Assert.IsType<string>(bag[Microsoft.Maui.Controls.Label.TextProperty])
            : "";
    }

    private static IDictionary Bag(VisualNode node)
    {
        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) as IDictionary
            ?? throw new InvalidOperationException("MauiReactor did not keep the property bag.");
    }

    private sealed class TempDirectorySync : IDisposable
    {
        public TempDirectorySync()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "reactor-forge-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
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
