using System.Collections;
using System.Net;
using System.Reflection;
using System.Text.Json.Nodes;

namespace ReactorForge.Tests;

public sealed class ForgeServiceTests
{
    public ForgeServiceTests() => Forge.ClearDocuments();

    [Fact]
    public void Render_uses_the_only_screen_when_the_name_is_omitted()
    {
        var service = Service();
        var data = Data("""{"title":"One"}""");

        Assert.Equal("One", Label(service.Render(OneScreen, data), data));
        Assert.Equal("One", Label(service.Render(OneScreen, data, "  "), data));
    }

    [Fact]
    public void Render_uses_the_named_screen()
    {
        var service = Service();

        var data = Data("""{"title":"One","name":"Two"}""");
        var text = Label(service.Render(NamedScreens, data, "detail"), data, "detail");

        Assert.Equal("Two", text);
    }

    [Fact]
    public void Render_returns_failed_when_several_screens_have_no_name()
    {
        var phase = Service().Render(NamedScreens, Data("""{"title":"One"}"""));

        Assert.Equal("The document has more than one page.", FailedOf(phase).Message);
    }

    [Fact]
    public void Render_returns_failed_when_the_document_has_no_screen()
    {
        const string document = """
            {
              "version": "41-none",
              "pages": {}
            }
            """;

        var phase = Service().Render(document, Data("{}"));

        Assert.Equal("A Reactor.Forge document needs a page.", FailedOf(phase).Message);
    }

    [Fact]
    public void Render_returns_failed_when_the_screen_is_missing()
    {
        var phase = Service().Render(OneScreen, Data("""{"title":"One"}"""), "detail");

        Assert.Equal("No page is named 'detail'.", FailedOf(phase).Message);
    }

    [Fact]
    public void Render_returns_failed_when_the_document_is_invalid()
    {
        var phase = Service().Render("""{"pages":{}}""", Data("{}"));

        Assert.Contains("version", FailedOf(phase).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_returns_failed_when_the_screen_is_empty()
    {
        const string document = """
            {
              "version": "41-empty",
              "pages": {
                "home": { "name": "contentView", "when": { "eq": [1, 0] } }
              }
            }
            """;

        var phase = Service().Render(document, Data("{}"));
        var loaded = phase is ForgeLoaded page
            ? page
            : throw new InvalidOperationException(phase is Failed failed ? failed.Message : "Expected a loaded document.");

        Assert.Null(Forge.Render(loaded.Document, "home", Data("{}")));
    }

    [Fact]
    public void Render_applies_each_data_document()
    {
        var service = Service();

        var one = Data("""{"title":"One"}""");
        var two = Data("""{"title":"Two"}""");
        var first = Label(service.Render(OneScreen, one), one);
        var second = Label(service.Render(OneScreen, two), two);

        Assert.Equal("One", first);
        Assert.Equal("Two", second);
    }

    [Fact]
    public void Render_rejects_a_missing_structure()
    {
        var error = Assert.Throws<ArgumentNullException>(() => Service().Render(null!, Data("""{"title":"One"}""")));

        Assert.Equal("structure", error.ParamName);
    }

    [Fact]
    public void Render_rejects_missing_data()
    {
        var error = Assert.Throws<ArgumentNullException>(() => Service().Render(OneScreen, (JsonNode)null!));

        Assert.Equal("data", error.ParamName);
    }

    [Fact]
    public async Task Render_awaits_the_data_callback()
    {
        var data = Data("""{"title":"One"}""");
        var phase = await Service().Render(
            OneScreen,
            async cancellation =>
            {
                await Task.Yield();
                cancellation.ThrowIfCancellationRequested();
                return data;
            });

        Assert.Equal("One", Label(phase, data));
    }

    [Fact]
    public async Task Render_uses_an_empty_object_when_the_callback_returns_null()
    {
        var phase = await Service().Render(OneScreen, _ => Task.FromResult<JsonNode?>(null));

        Assert.Equal("", Label(phase));
    }

    [Fact]
    public async Task Render_returns_failed_when_the_callback_throws()
    {
        var phase = await Service().Render(
            OneScreen,
            _ => Task.FromException<JsonNode?>(new InvalidOperationException("missing row")));

        Assert.Equal("missing row", FailedOf(phase).Message);
    }

    [Fact]
    public async Task Render_returns_failed_when_the_callback_cancels_itself()
    {
        var phase = await Service().Render(
            OneScreen,
            _ => Task.FromException<JsonNode?>(new OperationCanceledException("stopped")));

        Assert.Equal("stopped", FailedOf(phase).Message);
    }

    [Fact]
    public async Task Render_throws_when_the_caller_cancels_the_callback()
    {
        using var cancellation = new CancellationTokenSource();
        var pending = Service().Render(
            OneScreen,
            async token =>
            {
                await Task.Delay(Timeout.Infinite, token).ConfigureAwait(false);
                return Data("""{"title":"One"}""");
            },
            cancellation: cancellation.Token);
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
    }

    [Fact]
    public async Task Render_rejects_a_missing_callback()
    {
        var error = await Assert.ThrowsAsync<ArgumentNullException>(
            () => Service().Render(OneScreen, (Func<CancellationToken, Task<JsonNode?>>)null!));

        Assert.Equal("data", error.ParamName);
    }

    [Fact]
    public async Task Load_returns_the_rendered_screen()
    {
        var handler = new StubHandler(OneScreen);
        var data = Data("""{"title":"One"}""");
        var phase = await Service(handler).Load("http://localhost/forge", data);

        Assert.Equal("One", Label(phase, data));
        Assert.Equal("http://localhost/forge", handler.Address?.AbsoluteUri);
    }

    [Fact]
    public async Task Load_renders_when_data_is_omitted()
    {
        const string document = """
            {
              "version": "41-page",
              "pages": { "home": { "name": "contentView" } }
            }
            """;

        var phase = await Service(new StubHandler(document)).Load("http://localhost/forge");
        var loaded = phase is ForgeLoaded page
            ? page
            : throw new InvalidOperationException(phase is Failed failed ? failed.Message : "Expected a loaded document.");

        Assert.IsType<MauiReactor.ContentView>(Forge.Render(loaded.Document, null, new JsonObject()));
        Assert.False(phase is Rendered);
    }

    [Fact]
    public async Task Load_returns_failed_when_the_request_fails()
    {
        var phase = await Service(new StubHandler("{}", HttpStatusCode.InternalServerError)).Load("http://localhost/forge");

        Assert.Contains("500", FailedOf(phase).Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Load_returns_failed_when_the_request_times_out()
    {
        using var client = new HttpClient(new HoldHandler()) { Timeout = TimeSpan.FromMilliseconds(100) };

        var phase = await new ForgeService(client).Load("http://localhost/forge");

        Assert.False(string.IsNullOrWhiteSpace(FailedOf(phase).Message));
    }

    [Fact]
    public async Task Load_throws_when_the_caller_cancels()
    {
        using var cancellation = new CancellationTokenSource();
        var pending = Service(new HoldHandler()).Load("http://localhost/forge", cancellation: cancellation.Token);
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
    }

    [Fact]
    public async Task Load_applies_each_response()
    {
        const string firstDocument = """
            {
              "version": "41-load-a",
              "pages": {
                "home": { "name": "label", "value": "title" }
              }
            }
            """;
        const string secondDocument = """
            {
              "version": "41-load-b",
              "pages": {
                "home": { "name": "label", "value": "name" }
              }
            }
            """;
        var service = Service(new SequenceHandler(firstDocument, secondDocument));
        var data = Data("""{"title":"One","name":"Two"}""");

        var first = Label(await service.Load("http://localhost/a", data), data);
        var second = Label(await service.Load("http://localhost/b", data), data);

        Assert.Equal("One", first);
        Assert.Equal("Two", second);
    }

    [Fact]
    public async Task Load_returns_the_lowered_document_and_the_title()
    {
        var renders = 0;
        Forge.Component("label", (_, _) =>
        {
            renders++;
            return new MauiReactor.Label();
        });
        try
        {
            const string document = """
                {
                  "version": "122-title",
                  "pages": {
                    "home": { "name": "label", "title": "Home", "value": { "lit": "Body" } }
                  }
                }
                """;
            var phase = await Service(new StubHandler(document)).Load("http://localhost/forge");
            var loaded = phase is ForgeLoaded page
                ? page
                : throw new InvalidOperationException(phase is Failed failed ? failed.Message : "Expected a loaded document.");

            Assert.Equal("122-title", loaded.Document.Version);
            Assert.Equal("Home", loaded.Title);
            Assert.Equal(0, renders);
            Assert.False(phase is Rendered);
        }
        finally
        {
            Forge.ClearComponents();
        }
    }

    [Fact]
    public async Task Load_rejects_a_blank_url()
    {
        var service = Service();

        var missing = await Assert.ThrowsAsync<ArgumentNullException>(() => service.Load(null!));
        var blank = await Assert.ThrowsAsync<ArgumentException>(() => service.Load(" "));

        Assert.Equal("url", missing.ParamName);
        Assert.Equal("url", blank.ParamName);
    }

    private const string OneScreen = """
        {
          "version": "41-one",
          "pages": {
            "home": { "name": "label", "value": "title" }
          }
        }
        """;

    private const string NamedScreens = """
        {
          "version": "41-named",
          "pages": {
            "home": { "name": "label", "value": "title" },
            "detail": { "name": "label", "value": "name" }
          }
        }
        """;

    private static ForgeService Service(HttpMessageHandler? handler = null) => new(new HttpClient(handler ?? new StubHandler("{}")));

    private static JsonNode Data(string json) =>
        JsonNode.Parse(json) ?? throw new InvalidOperationException("Expected a JSON document.");

    private static string Label(ForgePhase phase, JsonNode? data = null, string? page = null)
    {
        var loaded = phase is ForgeLoaded document
            ? document
            : throw new InvalidOperationException(phase is Failed failed ? failed.Message : "Expected a loaded document.");
        var node = Forge.Render(loaded.Document, page, data ?? new JsonObject())
            ?? throw new InvalidOperationException("The page is empty.");
        var label = Assert.IsType<MauiReactor.Label>(node);
        return Assert.IsType<string>(Assigned(label, Microsoft.Maui.Controls.Label.TextProperty));
    }

    private static Failed FailedOf(ForgePhase phase)
    {
        return phase is Failed failed
            ? failed
            : throw new InvalidOperationException("Expected a failed phase.");
    }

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

    private sealed class StubHandler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        public Uri? Address { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Address = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body),
            });
        }
    }

    private sealed class SequenceHandler(string first, string second) : HttpMessageHandler
    {
        private int _count;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = _count == 0 ? first : second;
            _count++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body),
            });
        }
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
