using System.Collections;
using System.Net;
using System.Reflection;
using System.Text.Json.Nodes;

namespace ReactorForge.Tests;

public sealed class ForgeCacheTests
{
    private const string Url = "http://localhost/forge";

    public ForgeCacheTests() => Forge.ClearDocuments();

    [Fact]
    public async Task Load_with_only_a_client_fetches_and_writes_nothing()
    {
        var handler = new BodyHandler(Document("78-client", "One"));
        using var client = new HttpClient(handler);
        var phase = await new ForgeService(client).Load(Url);

        Assert.Equal("One", Label(phase));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task Load_leaves_the_store_unread_when_the_policy_is_none()
    {
        var store = await Seed("", Document("78-none", "Stored"), DateTimeOffset.UnixEpoch);
        var handler = new BodyHandler(Document("78-none-net", "Fetched"));

        var phase = await Service(handler, store, ForgeCachePolicy.None).Load(Url);

        Assert.Equal("Fetched", Label(phase));
        Assert.Equal(1, handler.Count);
        Assert.Equal(0, store.Reads);
        Assert.Equal(0, store.Writes);
    }

    [Fact]
    public async Task Cache_only_renders_a_stored_document_without_a_request()
    {
        var store = await Seed("", Document("78-only-hit", "Stored"), DateTimeOffset.UnixEpoch);
        var handler = new BodyHandler(Document("78-only-net", "Fetched"));

        var phase = await Service(handler, store, ForgeCachePolicy.CacheOnly()).Load(Url, Data("""{"title":"Ignored"}"""));

        Assert.Equal("Stored", Label(phase));
        Assert.Equal(0, handler.Count);
        Assert.Equal(0, store.Writes);
    }

    [Fact]
    public async Task Cache_only_renders_the_data_passed_to_the_load()
    {
        var store = await Seed("", PathDocument("78-only-data"), DateTimeOffset.UnixEpoch);
        var handler = new BodyHandler("{}");
        var service = Service(handler, store, ForgeCachePolicy.CacheOnly());

        var one = Data("""{"title":"One"}""");
        var two = Data("""{"title":"Two"}""");
        var first = Label(await service.Load(Url, one), one);
        var second = Label(await service.Load(Url, two), two);

        Assert.Equal("One", first);
        Assert.Equal("Two", second);
        Assert.Equal(0, handler.Count);
    }

    [Fact]
    public async Task Cache_only_fails_when_the_document_is_missing()
    {
        var store = new DictionaryCacheStore();
        var handler = new BodyHandler(Document("78-only-miss", "Fetched"));

        var phase = await Service(handler, store, ForgeCachePolicy.CacheOnly()).Load(Url);

        Assert.Equal("A stored document is missing.", FailedOf(phase).Message);
        Assert.Equal(0, handler.Count);
    }

    [Fact]
    public async Task Cache_only_removes_a_body_that_fails_parse()
    {
        var store = await Seed("", "not-json", DateTimeOffset.UnixEpoch);
        var handler = new BodyHandler(Document("78-only-bad", "Fetched"));

        var phase = await Service(handler, store, ForgeCachePolicy.CacheOnly()).Load(Url);

        Assert.Equal("A stored document is missing.", FailedOf(phase).Message);
        Assert.Equal(0, handler.Count);
        Assert.False(store.Contains("", Url));
        Assert.Equal(1, store.Removes);
    }

    [Fact]
    public async Task Cache_only_throws_when_the_caller_cancels()
    {
        var store = await Seed("", Document("78-only-cancel", "Stored"), DateTimeOffset.UnixEpoch);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Service(new BodyHandler("{}"), store, ForgeCachePolicy.CacheOnly()).Load(Url, cancellation: cancellation.Token));
        Assert.Equal(0, store.Reads);
    }

    [Fact]
    public async Task Network_first_writes_a_fetched_document()
    {
        var now = new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);
        var store = new DictionaryCacheStore();
        var handler = new BodyHandler(Document("78-net-hit", "Fetched"));

        var phase = await Service(handler, store, ForgeCachePolicy.NetworkFirst(), now).Load(Url);

        Assert.Equal("Fetched", Label(phase));
        Assert.Equal(1, handler.Count);
        var record = store.Record("", Url);
        Assert.NotNull(record);
        Assert.Equal(now, record.StoredAt);
        Assert.Contains("78-net-hit", record.Json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Network_first_fails_when_the_request_fails_and_nothing_is_stored()
    {
        var store = new DictionaryCacheStore();

        var phase = await Service(new OfflineHandler(), store, ForgeCachePolicy.NetworkFirst()).Load(Url);

        Assert.Equal("offline", FailedOf(phase).Message);
        Assert.Equal(0, store.Writes);
    }

    [Fact]
    public async Task Network_first_fails_when_the_stored_body_is_expired()
    {
        var now = new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);
        var store = await Seed("", Document("78-net-old", "Stored"), now.AddHours(-2));

        var phase = await Service(new OfflineHandler(), store, ForgeCachePolicy.NetworkFirst(TimeSpan.FromHours(1)), now).Load(Url);

        Assert.Equal("offline", FailedOf(phase).Message);
        Assert.Equal(0, store.Writes);
    }

    [Fact]
    public async Task Network_first_renders_a_fresh_body_when_the_request_fails()
    {
        var now = new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);
        var store = await Seed("", Document("78-net-fresh", "Stored"), now.AddMinutes(-5));

        var phase = await Service(new OfflineHandler(), store, ForgeCachePolicy.NetworkFirst(TimeSpan.FromHours(1)), now).Load(Url);

        Assert.Equal("Stored", Label(phase));
        Assert.Equal(0, store.Writes);
    }

    [Fact]
    public async Task Network_first_renders_a_fresh_body_when_the_request_times_out()
    {
        var store = await Seed("", Document("78-net-timeout", "Stored"), DateTimeOffset.UnixEpoch);

        var phase = await Service(new TimeoutHandler(), store, ForgeCachePolicy.NetworkFirst()).Load(Url);

        Assert.Equal("Stored", Label(phase));
    }

    [Fact]
    public async Task Network_first_keeps_a_fresh_body_when_the_payload_fails_parse()
    {
        var store = await Seed("", Document("78-net-keep", "Stored"), DateTimeOffset.UnixEpoch);
        var handler = new BodyHandler("not-json");

        var phase = await Service(handler, store, ForgeCachePolicy.NetworkFirst()).Load(Url);

        Assert.Equal("Stored", Label(phase));
        Assert.Contains("78-net-keep", store.Record("", Url)!.Json, StringComparison.Ordinal);
        Assert.Equal(0, store.Writes);
    }

    [Fact]
    public async Task Network_first_throws_when_the_caller_cancels()
    {
        var store = await Seed("", Document("78-net-cancel", "Stored"), DateTimeOffset.UnixEpoch);
        using var cancellation = new CancellationTokenSource();
        var pending = Service(new HoldHandler(), store, ForgeCachePolicy.NetworkFirst()).Load(Url, cancellation: cancellation.Token);
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        Assert.Equal(0, store.Writes);
    }

    [Fact]
    public async Task Cache_first_replaces_a_fresh_body_when_the_version_changes()
    {
        var now = new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);
        var store = await Seed("", Document("78-first-old", "Stored"), now.AddMinutes(-1));
        var handler = new BodyHandler(Document("78-first-new", "Fetched"));

        var phase = await Service(handler, store, ForgeCachePolicy.CacheFirst(TimeSpan.FromHours(1)), now).Load(Url);

        Assert.Equal("Fetched", Label(phase));
        Assert.Equal(1, handler.Count);
        Assert.Contains("78-first-new", store.Record("", Url)!.Json, StringComparison.Ordinal);
        Assert.Equal(now, store.Record("", Url)!.StoredAt);
    }

    [Fact]
    public async Task Cache_first_fails_when_nothing_is_stored_and_the_request_fails()
    {
        var phase = await Service(new OfflineHandler(), new DictionaryCacheStore(), ForgeCachePolicy.CacheFirst()).Load(Url);

        Assert.Equal("offline", FailedOf(phase).Message);
    }

    [Fact]
    public async Task Cache_first_renders_an_expired_body_when_the_request_fails()
    {
        var now = new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);
        var store = await Seed("", Document("78-first-expired", "Stored"), now.AddHours(-2));

        var phase = await Service(new OfflineHandler(), store, ForgeCachePolicy.CacheFirst(TimeSpan.FromHours(1)), now).Load(Url);

        Assert.Equal("Stored", Label(phase));
        Assert.Equal(0, store.Writes);
    }

    [Fact]
    public async Task Cache_first_renders_a_fresh_body_when_the_request_fails()
    {
        var store = await Seed("", Document("78-first-fresh", "Stored"), DateTimeOffset.UnixEpoch);

        var phase = await Service(new OfflineHandler(), store, ForgeCachePolicy.CacheFirst()).Load(Url);

        Assert.Equal("Stored", Label(phase));
    }

    [Fact]
    public async Task Cache_first_removes_a_body_that_fails_parse_and_fetches()
    {
        var store = await Seed("", "not-json", DateTimeOffset.UnixEpoch);
        var handler = new BodyHandler(Document("78-first-repaired", "Fetched"));

        var phase = await Service(handler, store, ForgeCachePolicy.CacheFirst()).Load(Url);

        Assert.Equal("Fetched", Label(phase));
        Assert.Equal(1, handler.Count);
        Assert.Contains("78-first-repaired", store.Record("", Url)!.Json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Cache_first_throws_when_the_caller_cancels()
    {
        var store = await Seed("", Document("78-first-cancel", "Stored"), DateTimeOffset.UnixEpoch);
        using var cancellation = new CancellationTokenSource();
        var pending = Service(new HoldHandler(), store, ForgeCachePolicy.CacheFirst()).Load(Url, cancellation: cancellation.Token);
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        Assert.Equal(0, store.Writes);
    }

    [Fact]
    public async Task A_scope_keeps_its_own_copy_of_a_url()
    {
        var store = new DictionaryCacheStore();
        var handler = new BodyHandler(Document("78-scope", "Fetched"));
        await Service(handler, store, ForgeCachePolicy.NetworkFirst(), scope: "ada").Load(Url);

        var other = await Service(new BodyHandler(Document("78-scope-other", "Other")), store, ForgeCachePolicy.CacheOnly(), scope: "grace").Load(Url);
        var same = await Service(new BodyHandler("{}"), store, ForgeCachePolicy.CacheOnly(), scope: "ada").Load(Url);

        Assert.Equal("A stored document is missing.", FailedOf(other).Message);
        Assert.Equal("Fetched", Label(same));
    }

    [Fact]
    public void A_negative_max_age_is_rejected()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => ForgeCachePolicy.CacheFirst(TimeSpan.FromMinutes(-1)));

        Assert.Equal("maxAge", error.ParamName);
    }

    private static async Task<DictionaryCacheStore> Seed(string scope, string json, DateTimeOffset storedAt)
    {
        var store = new DictionaryCacheStore();
        await store.WriteAsync(scope, Url, json, storedAt).ConfigureAwait(false);
        store.ResetCounts();
        return store;
    }

    private static ForgeService Service(
        HttpMessageHandler handler,
        IForgeCacheStore store,
        ForgeCachePolicy policy,
        DateTimeOffset? now = null,
        string scope = "") =>
        new(new HttpClient(handler), store, policy, scope, now is { } clock ? new FixedClock(clock) : TimeProvider.System);

    private static string Document(string version, string title) => $$"""
        {
          "version": "{{version}}",
          "pages": {
            "home": { "name": "label", "value": { "lit": "{{title}}" } }
          }
        }
        """;

    private static string PathDocument(string version) => $$"""
        {
          "version": "{{version}}",
          "pages": {
            "home": { "name": "label", "value": "title" }
          }
        }
        """;

    private static JsonNode Data(string json) =>
        JsonNode.Parse(json) ?? throw new InvalidOperationException("Expected a JSON document.");

    private static string Label(ForgePhase phase, JsonNode? data = null)
    {
        var loaded = phase is ForgeLoaded document
            ? document
            : throw new InvalidOperationException(phase is Failed failed ? failed.Message : "Expected a loaded document.");
        var node = Forge.Render(loaded.Document, null, data ?? new JsonObject())
            ?? throw new InvalidOperationException("The page is empty.");
        var label = Assert.IsType<MauiReactor.Label>(node);
        return Assert.IsType<string>(Assigned(label, Microsoft.Maui.Controls.Label.TextProperty));
    }

    private static Failed FailedOf(ForgePhase phase) =>
        phase is Failed failed
            ? failed
            : throw new InvalidOperationException("Expected a failed phase.");

    private static object? Assigned(VisualNode node, BindableProperty property)
    {
        var bag = Bag(node);
        return bag.Contains(property) ? bag[property] : null;
    }

    private static IDictionary Bag(VisualNode node)
    {
        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) as IDictionary
            ?? throw new InvalidOperationException("MauiReactor did not keep the property bag.");
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class BodyHandler(string body) : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body),
            });
        }
    }

    private sealed class OfflineHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            throw new HttpRequestException("offline");
        }
    }

    private sealed class TimeoutHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromException<HttpResponseMessage>(new TaskCanceledException("timed out"));
    }

    private sealed class HoldHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
