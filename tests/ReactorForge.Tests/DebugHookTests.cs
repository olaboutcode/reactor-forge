using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using MauiReactor.Internals;

namespace ReactorForge.Tests;

public sealed class DebugHookTests : IDisposable
{
    public DebugHookTests()
    {
        Forge.ClearDocuments();
        DebugHook.Handler = null;
        Tokens.Clear();
    }

    public void Dispose()
    {
        DebugHook.Handler = null;
        Forge.ClearDocuments();
        Tokens.Clear();
    }

    [Fact]
    public async Task A_cold_load_is_a_parse_miss_and_a_first_load()
    {
        var events = Listen();
        var handler = new CountingHandler(Page("dbg-cold", "title"));
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}""")).Page("home");
        Mount(view);
        await Done(view);

        Assert.Contains(events, item => item.Kind == ForgeDebugKind.ParseCacheMiss && SamePath(item, "dbg-cold"));
        Assert.Contains(events, item => Started(item, ForgeRenderReason.FirstLoad));
        Assert.Equal("One", Text(view.Render()));
    }

    [Fact]
    public void The_same_version_again_is_a_parse_hit()
    {
        var events = Listen();
        var payload = Page("dbg-hit", "title");
        var first = Forge.Parse(payload);
        events.Clear();

        var second = Forge.Parse(payload);

        Assert.Same(first, second);
        var hit = Assert.Single(events);
        Assert.Equal(ForgeDebugKind.ParseCacheHit, hit.Kind);
        Assert.Equal("dbg-hit", hit.Path);
    }

    [Fact]
    public async Task A_new_data_document_is_data_changed_and_does_not_fetch()
    {
        var events = Listen();
        var handler = new CountingHandler(Page("dbg-data", "title"));
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}""")).Page("home");
        Mount(view);
        await Done(view);
        events.Clear();

        view.Data(Data("""{"title":"Two"}"""));
        Changed(view);

        Assert.Contains(events, item => Started(item, ForgeRenderReason.DataChanged));
        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_data_document_reuses_the_lowered_document_and_builds_another_tree()
    {
        var payload = Page("dbg-reuse", "title");
        var lowered = Forge.Parse(payload);
        var events = Listen();
        var handler = new CountingHandler(payload);
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}""")).Page("home");
        Mount(view);
        await Done(view);
        var loaded = Node(view);
        events.Clear();

        view.Data(Data("""{"title":"Two"}"""));
        Changed(view);

        var shown = Node(view);
        Assert.Same(lowered, view.State.Document);
        Assert.NotSame(loaded, shown);
        Assert.Equal("One", Text(loaded));
        Assert.Equal("Two", Text(shown));
        Assert.DoesNotContain(events, item => item.Kind == ForgeDebugKind.ParseCacheHit);
        Assert.DoesNotContain(events, item => item.Kind == ForgeDebugKind.ParseCacheMiss);
        Assert.Contains(events, item => Started(item, ForgeRenderReason.DataChanged));
        Assert.DoesNotContain(events, item => Started(item, ForgeRenderReason.VersionUnchanged));
        Assert.Equal(1, handler.Count);

        events.Clear();
        Assert.Same(lowered, Forge.Parse(payload));
        var hit = Assert.Single(events);
        Assert.Equal(ForgeDebugKind.ParseCacheHit, hit.Kind);
        Assert.Equal("dbg-reuse", hit.Path);

        events.Clear();
        var drawn = view.Render();
        Assert.Same(shown, drawn);
        Assert.Empty(events);
    }

    [Fact]
    public async Task A_new_version_restores_a_stable_id_and_skips_a_changed_id()
    {
        const string url = "http://localhost/forge";
        var events = Listen();
        var store = new DictionaryCacheStore();
        await store.WriteAsync(string.Empty, url, PlacePage("place-1", "gone"), DateTimeOffset.UtcNow);
        var handler = new GateHandler(PlacePage("place-2", "other"));
        using var services = Cached(handler, store);
        var view = new ForgeView()
            .Url(url)
            .Data(Data("""{"rows":[{"name":"Ada"},{"name":"Grace"}]}"""))
            .Cache(ForgeCachePolicy.CacheFirst());
        Mount(view);
        await Shown(view);
        Scroll(Assert.IsType<MauiReactor.CollectionView>(Nodes(view.Render())[0]), 4d, 20d, 1);
        events.Clear();

        handler.Release();
        await Done(view);

        Assert.Contains(events, item => Started(item, ForgeRenderReason.VersionChanged));
        Assert.Contains(events, item => item.Kind == ForgeDebugKind.PositionRestored && SamePath(item, "list") && item.Place == ForgePlace.Scroll);
        Assert.DoesNotContain(events, item => item.Kind == ForgeDebugKind.PositionRestored && (SamePath(item, "gone") || SamePath(item, "other")));
    }

    [Fact]
    public async Task A_new_url_clears_the_local_literals()
    {
        var events = Listen();
        using var services = Services(new CountingHandler(Page("dbg-url", "title")));
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}""")).Page("home");
        Mount(view);
        await Done(view);
        events.Clear();

        view.Url("http://localhost/other");
        Changed(view);
        await Done(view);

        Assert.Contains(events, item => item.Kind == ForgeDebugKind.LocalLiteralsCleared && item.Cleared == ForgeClearReason.Url);
    }

    [Fact]
    public async Task A_set_records_a_local_literal()
    {
        var events = Listen();
        using var services = Services(new CountingHandler(SetPage));
        var view = new ForgeView().Url("http://localhost/forge").Page("home");
        Mount(view);
        await Done(view);
        var button = Nodes(view.Render())[1];
        Own(button, view);
        events.Clear();

        Click(button);
        var rendered = view.Render();

        Assert.Contains(events, item => Started(item, ForgeRenderReason.LocalLiteral));
        Assert.Equal("On", Value(Nodes(rendered)[0]));
    }

    [Fact]
    public async Task A_render_failure_is_render_failed_and_the_phase_stays_failed()
    {
        var events = Listen();
        using var services = Services(new CountingHandler(MissingToken));
        var view = new ForgeView().Url("http://localhost/forge").Page("home");
        Mount(view);
        await Done(view);

        var failed = FailedOf(view);
        Assert.Equal("Unknown token 'missing'.", failed.Message);
        var reported = Assert.Single(events, item => item.Kind == ForgeDebugKind.RenderFailed);
        Assert.Equal("Unknown token 'missing'.", reported.Message);
        Assert.Null(reported.Path);
        Assert.IsType<FormatException>(reported.Error);
    }

    [Fact]
    public async Task A_render_failure_without_a_callback_stays_failed()
    {
        using var services = Services(new CountingHandler(MissingToken));
        var view = new ForgeView().Url("http://localhost/forge").Page("home");
        Mount(view);
        await Done(view);

        Assert.Equal("Unknown token 'missing'.", FailedOf(view).Message);
    }

    [Fact]
    public async Task A_cache_first_fetch_failure_reports_and_leaves_the_stored_page()
    {
        const string url = "http://localhost/forge";
        var events = Listen();
        var store = new DictionaryCacheStore();
        await store.WriteAsync(string.Empty, url, Page("dbg-offline", "title"), DateTimeOffset.UtcNow);
        using var services = Cached(new OfflineHandler(), store);
        var view = new ForgeView().Url(url).Data(Data("""{"title":"Stored"}""")).Cache(ForgeCachePolicy.CacheFirst());
        Mount(view);
        await Done(view);

        Assert.True(view.State.Phase is Rendered, PhaseText(view));
        Assert.Equal("Stored", Text(view.Render()));
        var reported = Assert.Single(events, item => item.Kind == ForgeDebugKind.RenderFailed);
        Assert.Equal("offline", reported.Message);
        Assert.IsType<HttpRequestException>(reported.Error);
    }

    [Fact]
    public async Task A_cache_first_fetch_failure_without_a_callback_leaves_the_stored_page()
    {
        const string url = "http://localhost/forge";
        var store = new DictionaryCacheStore();
        await store.WriteAsync(string.Empty, url, Page("dbg-offline-quiet", "title"), DateTimeOffset.UtcNow);
        using var services = Cached(new OfflineHandler(), store);
        var view = new ForgeView().Url(url).Data(Data("""{"title":"Stored"}""")).Cache(ForgeCachePolicy.CacheFirst());
        Mount(view);
        await Done(view);

        Assert.True(view.State.Phase is Rendered, PhaseText(view));
        Assert.Equal("Stored", Text(view.Render()));
    }

    [Fact]
    public void ConfigureDebug_rejects_a_null_callback()
    {
        var error = Assert.Throws<ArgumentNullException>(() => new ForgeBuilder().ConfigureDebug(null!));

        Assert.Equal("onDebug", error.ParamName);
    }

    [Fact]
    public void A_later_ConfigureDebug_replaces_the_callback()
    {
        var first = 0;
        var second = 0;
        using var app = MauiApp.CreateBuilder().UseReactorForge(forge => forge
            .ConfigureDebug(_ => first++)
            .ConfigureDebug(_ => second++))
            .Build();
        Forge.ClearDocuments();

        Forge.Parse(Page("dbg-replace", "title"));

        Assert.Equal(0, first);
        Assert.Equal(1, second);
    }

    [Fact]
    public async Task Reopening_a_url_reads_the_lowered_file_and_does_not_parse()
    {
        const string url = "http://localhost/forge";
        var payload = Page("dbg-file", "title");
        using var directory = new TempFolder();
        var store = new ForgeFileCacheStore(directory.Path);
        await ShowFile(url, payload, store, "One");
        Assert.True(File.Exists(store.LoweredPath(string.Empty, url)));
        Forge.ClearDocuments();
        var events = Listen();

        await ShowFile(url, payload, store, "One");

        Assert.DoesNotContain(events, item => item.Kind == ForgeDebugKind.ParseCacheMiss);
    }

    [Fact]
    public async Task A_new_version_lowers_once_after_deleting_the_lowered_file()
    {
        const string url = "http://localhost/forge";
        const string older = """
            { "version": "file-old", "pages": { "home": { "name": "label", "value": { "lit": "Old" } } } }
            """;
        const string newer = """
            { "version": "file-new", "pages": { "home": { "name": "label", "value": { "lit": "New" } } } }
            """;
        using var directory = new TempFolder();
        var store = new ForgeFileCacheStore(directory.Path);
        await ShowFile(url, older, store, "Old");
        Forge.ClearDocuments();
        var events = Listen();

        await ShowFile(url, newer, store, "New");

        Assert.Equal(1, events.Count(item => item.Kind == ForgeDebugKind.ParseCacheMiss && SamePath(item, "file-new")));
        Assert.True(File.Exists(store.LoweredPath(string.Empty, url)));
    }

    [Fact]
    public async Task A_bad_catalog_stamp_lowers_once()
    {
        const string url = "http://localhost/forge";
        var payload = Page("dbg-stamp", "title");
        using var directory = new TempFolder();
        var store = new ForgeFileCacheStore(directory.Path);
        await ShowFile(url, payload, store, "One");
        var path = store.LoweredPath(string.Empty, url);
        var bytes = File.ReadAllBytes(path);
        var at = Encoding.UTF8.GetString(bytes).IndexOf(PropertyTables.CatalogId, StringComparison.Ordinal);
        Assert.True(at > 0);
        bytes[at] ^= 0x1;
        File.WriteAllBytes(path, bytes);
        Forge.ClearDocuments();
        var events = Listen();

        await ShowFile(url, payload, store, "One");

        Assert.Equal(1, events.Count(item => item.Kind == ForgeDebugKind.ParseCacheMiss && SamePath(item, "dbg-stamp")));
        Assert.True(File.Exists(path));
    }

    private static async Task ShowFile(string url, string payload, ForgeFileCacheStore store, string text)
    {
        using var services = FileServices(new CountingHandler(payload), store);
        var view = new ForgeView()
            .Url(url)
            .Data(Data("""{"title":"One"}"""))
            .Page("home")
            .Cache(ForgeCachePolicy.CacheFirst());
        Mount(view);
        await Done(view).ConfigureAwait(false);
        Assert.Equal(text, Text(view.Render()));
    }

    private static List<ForgeDebugEvent> Listen()
    {
        var events = new List<ForgeDebugEvent>();
        DebugHook.Handler = events.Add;
        return events;
    }

    private static bool Started(ForgeDebugEvent item, ForgeRenderReason reason) =>
        item.Kind == ForgeDebugKind.RenderStarted && item.Reason is { } flags && flags.HasFlag(reason);

    private static bool SamePath(ForgeDebugEvent item, string path) =>
        string.Equals(item.Path, path, StringComparison.Ordinal);

    private static void Own(VisualNode node, ForgeView view)
    {
        var field = typeof(VisualNode).GetField("_containerComponent", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(field);
        field.SetValue(node, view);
    }

    private static ServiceContext Services(HttpMessageHandler handler) =>
        new(collection => collection.AddSingleton<IForgeService>(_ => new ForgeService(new HttpClient(handler))));

    private static ServiceContext Cached(HttpMessageHandler handler, DictionaryCacheStore store) =>
        new(collection => collection.AddSingleton<IForgeService>(_ =>
            new ForgeService(new HttpClient(handler), store, ForgeCachePolicy.None, string.Empty, TimeProvider.System)));

    private static ServiceContext FileServices(HttpMessageHandler handler, ForgeFileCacheStore store) =>
        new(collection => collection.AddSingleton<IForgeService>(_ =>
            new ForgeService(new HttpClient(handler), store, ForgeCachePolicy.None, string.Empty, TimeProvider.System)));

    private static async Task Done(ForgeView view)
    {
        var work = view.State.Work ?? throw new InvalidOperationException("Expected a load.");
        await work.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
    }

    private static async Task Shown(ForgeView view)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (view.State.Phase is not Rendered && DateTime.UtcNow < deadline)
        {
            await Task.Delay(10).ConfigureAwait(false);
        }

        Assert.True(view.State.Phase is Rendered, PhaseText(view));
    }

    private static VisualNode Node(ForgeView view)
    {
        return view.State.Phase is Rendered rendered
            ? rendered.Node
            : throw new InvalidOperationException(PhaseText(view));
    }

    private static Failed FailedOf(ForgeView view)
    {
        return view.State.Phase is Failed failed
            ? failed
            : throw new InvalidOperationException(PhaseText(view));
    }

    private static string PhaseText(ForgeView view)
    {
        return view.State.Phase switch
        {
            Failed failed => failed.Message,
            Rendered => "Rendered",
            ForgeLoaded => "Loaded",
            Loading => "Loading",
        };
    }

    private static void Mount(ForgeView view) => Invoke(view, "OnMounted");

    private static void Changed(ForgeView view)
    {
        Invoke(view, "OnPropsChanged");
        view.Render();
    }

    private static void Invoke(ForgeView view, string name)
    {
        var method = typeof(ForgeView).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(method);
        method.Invoke(view, null);
    }

    private static void Click(VisualNode node)
    {
        var command = ((MauiReactor.IButton)node).ClickedEvent;
        Assert.NotNull(command);
        command.Execute(null, EventArgs.Empty);
    }

    private static void Scroll(VisualNode node, double horizontal, double vertical, int first)
    {
        var command = ((IItemsView)node).ScrolledEvent;
        Assert.NotNull(command);
        command.Execute(null, new Microsoft.Maui.Controls.ItemsViewScrolledEventArgs
        {
            HorizontalOffset = horizontal,
            VerticalOffset = vertical,
            FirstVisibleItemIndex = first,
        });
    }

    private static string Page(string version, string path) => $$"""
        {
          "version": "{{version}}",
          "pages": {
            "home": { "name": "label", "value": "{{path}}" }
          }
        }
        """;

    private static string PlacePage(string version, string extraId) => $$"""
        {
          "version": "{{version}}",
          "pages": {
            "home": {
              "name": "vStack",
              "children": [
                { "name": "collectionView", "id": "list", "items": "rows", "children": [ { "name": "label", "value": "name" } ] },
                { "name": "collectionView", "id": "{{extraId}}", "items": "rows", "children": [ { "name": "label", "value": "name" } ] }
              ]
            }
          }
        }
        """;

    private const string SetPage = """
        {
          "version": "dbg-set",
          "pages": {
            "home": {
              "name": "vStack",
              "state": { "ready": "Off" },
              "children": [
                { "name": "label", "value": "state.ready" },
                { "name": "button", "actions": [ { "source": "tap", "set": { "ready": "On" } } ] }
              ]
            }
          }
        }
        """;

    private const string MissingToken = """
        {
          "version": "dbg-token",
          "pages": {
            "home": { "name": "label", "value": { "token": "missing" } }
          }
        }
        """;

    private static JsonNode Data(string json) =>
        JsonNode.Parse(json) ?? throw new InvalidOperationException("Expected a JSON document.");

    private static string Text(VisualNode node) =>
        node is MauiReactor.Label label
            ? Value(label)
            : Value(Assert.IsType<MauiReactor.Label>(Assert.Single(Nodes(node))));

    private static string Value(VisualNode label) =>
        Assert.IsType<string>(Assigned(label, Microsoft.Maui.Controls.Label.TextProperty));

    private static object? Assigned(VisualNode node, BindableProperty property)
    {
        var bag = Bag(node);
        return bag.Contains(property) ? bag[property] : null;
    }

    private static VisualNode[] Nodes(VisualNode node)
    {
        var value = ChildField(node.GetType())?.GetValue(node);
        return value is System.Collections.IEnumerable items
            ? [.. items.Cast<VisualNode>()]
            : throw new InvalidOperationException("MauiReactor did not keep the child list.");
    }

    private static FieldInfo? ChildField(Type? type)
    {
        while (type is not null)
        {
            var field = type.GetField("_internalChildren", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field is not null)
            {
                return field;
            }

            type = type.BaseType;
        }

        return null;
    }

    private static System.Collections.IDictionary Bag(VisualNode node)
    {
        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) as System.Collections.IDictionary
            ?? throw new InvalidOperationException("MauiReactor did not keep the property bag.");
    }

    private sealed class CountingHandler(string body) : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
        }
    }

    private sealed class GateHandler(string body) : HttpMessageHandler
    {
        private readonly TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public void Release() => _release.TrySetResult();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await _release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) };
        }
    }

    private sealed class TempFolder : IDisposable
    {
        public TempFolder()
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

    private sealed class OfflineHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            throw new HttpRequestException("offline");
        }
    }
}
