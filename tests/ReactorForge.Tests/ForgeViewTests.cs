using System.Collections;
using System.Net;
using System.Reflection;
using System.Text.Json.Nodes;
using MauiReactor.Internals;
using Microsoft.Extensions.DependencyInjection;

namespace ReactorForge.Tests;

public sealed class ForgeViewTests
{
    public ForgeViewTests() => Forge.ClearDocuments();

    [Fact]
    public void Render_shows_the_loading_view_before_the_document_loads()
    {
        using var services = Services(new CountingHandler("{}"));
        var view = new ForgeView();

        Assert.Equal("Loading the document.", Text(view.Render()));
    }

    [Fact]
    public void Render_uses_the_loading_view_that_was_provided()
    {
        using var services = Services(new CountingHandler("{}"));
        var view = new ForgeView().Loading(() => new MauiReactor.Label().Text("Wait"));

        Assert.Equal("Wait", Text(view.Render()));
    }

    [Fact]
    public async Task Load_shows_the_label_from_the_data()
    {
        var handler = new CountingHandler(Page("42-one", "title"));
        using var services = Services(handler);
        var seen = false;
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .Screen("home")
            .Rendered(page =>
            {
                seen = true;
                return page;
            });
        Mount(view);
        await Done(view);
        var node = view.Render();

        Assert.True(seen);
        Assert.Equal("One", Text(node));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_data_value_renders_the_loaded_structure_again()
    {
        var handler = new CountingHandler(Page("42-data", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .Screen("home");
        Mount(view);
        await Done(view);
        view.Data(Data("""{"title":"Two"}"""));
        Changed(view);

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_screen_renders_the_loaded_structure_again()
    {
        var handler = new CountingHandler(NamedScreens);
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One","name":"Two"}"""))
            .Screen("home");
        Mount(view);
        await Done(view);
        view.Screen("detail");
        Changed(view);

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_data_change_during_the_load_uses_the_latest_value()
    {
        var handler = new GateHandler(Page("42-live", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .Screen("home");
        Mount(view);
        view.Data(Data("""{"title":"Two"}"""));
        Changed(view);
        handler.Release();
        await Done(view);

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_url_cancels_the_previous_load()
    {
        var handler = new ReplaceHandler(Page("42-next", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/a")
            .Data(Data("""{"title":"Two"}"""))
            .Screen("home");
        Mount(view);
        var first = view.State.Work ?? throw new InvalidOperationException("Expected a load.");
        view.Url("http://localhost/b");
        Changed(view);
        await Done(view);
        await first.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(2, handler.Count);
    }

    [Fact]
    public async Task Load_shows_the_failed_view_when_the_request_fails()
    {
        var handler = new CountingHandler("{}", HttpStatusCode.InternalServerError);
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge");
        Mount(view);
        await Done(view);

        Assert.Contains("500", Text(view.Render()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Load_uses_the_failed_view_that_was_provided()
    {
        var handler = new CountingHandler("{}", HttpStatusCode.InternalServerError);
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Failed(message => new MauiReactor.Label().Text(message));
        Mount(view);
        await Done(view);

        Assert.Contains("500", Text(view.Render()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unmount_cancels_the_load()
    {
        var handler = new HoldHandler();
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}"""));
        Mount(view);
        Unmount(view);
        await Done(view);

        Assert.True(view.State.Phase is Loading);
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public void A_blank_url_fails_before_the_request()
    {
        var handler = new CountingHandler("{}");
        using var services = Services(handler);
        var missing = new ForgeView();
        var blank = new ForgeView().Url(" ");
        Mount(missing);
        Mount(blank);

        Assert.Equal("A document URL is required.", FailedMessage(missing));
        Assert.Equal("A document URL is required.", FailedMessage(blank));
        Assert.Equal(0, handler.Count);
    }

    [Fact]
    public async Task Load_uses_the_only_screen_when_the_name_is_omitted()
    {
        var handler = new CountingHandler(Page("42-only", "title"));
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}"""));
        Mount(view);
        await Done(view);

        Assert.Equal("One", Text(view.Render()));
    }

    [Fact]
    public async Task A_url_tap_loads_the_next_document_and_back_returns()
    {
        Forge.ClearComponents();
        var returned = false;
        Forge.Back((_, _) => returned = true);
        var handler = new RoutingHandler();
        handler.Page("http://localhost/forge", Page("43-self-home", "title", """{ "action": "navigate", "url": { "path": "href" } }"""));
        handler.Page("http://localhost/detail", Page("43-self-detail", "name", """{ "action": "back" }""", "detail"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One","name":"Two","href":"detail"}"""))
            .Screen("home");
        Mount(view);
        await Done(view);
        Tap(Child(view));
        await Done(view);
        view.Data(Data("""{"title":"Three","name":"Four","href":"detail"}"""));
        Changed(view);

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(["http://localhost/forge", "http://localhost/detail"], handler.Urls);

        Tap(Child(view));
        await Done(view);

        Assert.False(returned);
        Assert.Equal("One", Text(view.Render()));
        Assert.Equal(["http://localhost/forge", "http://localhost/detail", "http://localhost/forge"], handler.Urls);
    }

    [Fact]
    public async Task OnNavigate_passes_the_url_and_the_row()
    {
        Forge.ClearComponents();
        var handler = new RoutingHandler();
        handler.Page("http://localhost/forge", Page("43-shell-home", "title", """{ "action": "navigate", "url": { "path": "href" } }"""));
        using var services = Services(handler);
        string? address = null;
        JsonNode? row = null;
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One","href":"detail"}"""))
            .Screen("home")
            .OnNavigate((url, item) =>
            {
                address = url;
                row = item;
            });
        Mount(view);
        await Done(view);
        Tap(Child(view));

        Assert.Equal("http://localhost/detail", address);
        Assert.Equal("One", row?["title"]?.GetValue<string>());
        Assert.Equal("One", Text(view.Render()));
        Assert.Equal(["http://localhost/forge"], handler.Urls);
    }

    [Fact]
    public async Task Back_uses_the_registered_handler_when_the_shell_owns_the_stack()
    {
        Forge.ClearComponents();
        var handler = new RoutingHandler();
        handler.Page("http://localhost/forge", Page("43-shell-back", "title", """{ "action": "back" }"""));
        using var services = Services(handler);
        JsonNode? row = null;
        Forge.Back((item, _) => row = item);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .OnNavigate((_, _) => { });
        Mount(view);
        await Done(view);
        Tap(Child(view));

        Assert.Equal("One", row?["title"]?.GetValue<string>());
        Assert.Equal(["http://localhost/forge"], handler.Urls);
    }

    [Fact]
    public async Task Back_throws_when_the_view_has_no_previous_document()
    {
        Forge.ClearComponents();
        var returned = false;
        Forge.Back((_, _) => returned = true);
        var handler = new RoutingHandler();
        handler.Page("http://localhost/forge", Page("43-empty-back", "title", """{ "action": "back" }"""));
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}"""));
        Mount(view);
        await Done(view);

        var error = Assert.Throws<InvalidOperationException>(() => Tap(Child(view)));
        Assert.Contains("back handler", error.Message, StringComparison.Ordinal);
        Assert.False(returned);
        Assert.Equal(["http://localhost/forge"], handler.Urls);
    }

    private static ServiceContext Services(HttpMessageHandler handler) =>
        new(collection => collection.AddSingleton<IForgeService>(_ => new ForgeService(new HttpClient(handler))));

    private static async Task Done(ForgeView view)
    {
        var work = view.State.Work ?? throw new InvalidOperationException("Expected a load.");
        await work.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
    }

    private static void Mount(ForgeView view) => Invoke(view, "OnMounted");

    private static void Changed(ForgeView view) => Invoke(view, "OnPropsChanged");

    private static void Unmount(ForgeView view) => Invoke(view, "OnWillUnmount");

    private static VisualNode Child(ForgeView view) => Assert.Single(Nodes(view.Render()));

    private static void Tap(VisualNode node)
    {
        var recognizers = ((MauiReactor.IView)node).GestureRecognizers;
        var tap = Assert.IsType<MauiReactor.TapGestureRecognizer>(Assert.Single(recognizers!));
        var command = ((ITapGestureRecognizer)tap).TappedEvent;
        Assert.NotNull(command);
        command.Execute(null, new Microsoft.Maui.Controls.TappedEventArgs(null));
    }

    private static void Invoke(ForgeView view, string name)
    {
        var method = typeof(ForgeView).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(method);
        method.Invoke(view, null);
    }

    private static string FailedMessage(ForgeView view)
    {
        return view.State.Phase is Failed failed
            ? failed.Message
            : throw new InvalidOperationException("Expected a failed phase.");
    }

    private static string Page(string version, string path, string? action = null, string screen = "home")
    {
        var actions = action is null ? string.Empty : $$""", "actions": [ {{action}} ]""";
        return $$"""
            {
              "version": "{{version}}",
              "screens": {
                "{{screen}}": {
                  "name": "page",
                  "children": [ { "name": "label", "value": "{{path}}"{{actions}} } ]
                }
              }
            }
            """;
    }

    private const string NamedScreens = """
        {
          "version": "42-screens",
          "screens": {
            "home": {
              "name": "page",
              "children": [ { "name": "label", "value": "title" } ]
            },
            "detail": {
              "name": "page",
              "children": [ { "name": "label", "value": "name" } ]
            }
          }
        }
        """;

    private static JsonNode Data(string json) =>
        JsonNode.Parse(json) ?? throw new InvalidOperationException("Expected a JSON document.");

    private static string Text(VisualNode node)
    {
        if (node is MauiReactor.Label label)
        {
            return Value(label);
        }

        var page = Assert.IsType<MauiReactor.ContentPage>(node);
        return Value(Assert.IsType<MauiReactor.Label>(Assert.Single(Nodes(page))));
    }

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

    private static IDictionary Bag(VisualNode node)
    {
        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) as IDictionary
            ?? throw new InvalidOperationException("MauiReactor did not keep the property bag.");
    }

    private sealed class RoutingHandler : HttpMessageHandler
    {
        private readonly Dictionary<string, string> _pages = [with(StringComparer.Ordinal)];

        public List<string> Urls { get; } = [];

        public void Page(string url, string body) => _pages[new Uri(url).AbsoluteUri] = body;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var url = request.RequestUri?.AbsoluteUri ?? string.Empty;
            Urls.Add(url);
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(_pages.TryGetValue(url, out var body)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) }
                : new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent(url) });
        }
    }

    private sealed class CountingHandler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body),
            });
        }
    }

    private sealed class GateHandler(string body) : HttpMessageHandler
    {
        private readonly TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public int Count { get; private set; }

        public void Release() => _release.TrySetResult();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            await _release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body),
            };
        }
    }

    private sealed class ReplaceHandler(string body) : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            if (Count == 1)
            {
                await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            }

            cancellationToken.ThrowIfCancellationRequested();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body),
            };
        }
    }

    private sealed class HoldHandler : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
