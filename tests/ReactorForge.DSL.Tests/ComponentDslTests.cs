using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge.DSL.Tests;

public sealed class ComponentDslTests
{
    [Fact]
    public void Label_and_stack_round_trip_as_json()
    {
        var when = ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article"));
        var stack = ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Path("title"))
                .TextColor("#FFFFFF")
                .When(when));

        var json = JsonSerializer.Serialize(stack, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("vStack", restored.Name);
        Assert.Null(restored.Id);
        Assert.Null(restored.Value);
        Assert.Null(restored.Items);
        Assert.Null(restored.Key);
        Assert.Null(restored.When);
        Assert.Null(restored.Properties);
        Assert.Null(restored.State);
        Assert.Empty(restored.Actions);
        Assert.Contains("""{"eq":[{"path":"kind"},"article"]}""", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"id\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"actions\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"motions\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"state\"", json, StringComparison.Ordinal);

        var label = Assert.Single(restored.Children);
        Assert.Equal("label", label.Name);
        Assert.True(label.Value is Path { Key: "title" });
        Assert.True(label.Properties?["textColor"] is Literal literal && literal is Text { Value: "#FFFFFF" });
        Assert.True(label.When is Eq eq && eq.Left is Path { Key: "kind" } && eq.Right is Literal article && article is Text { Value: "article" });
        var labelJson = JsonSerializer.Serialize(label, JsonSerializerOptions.Web);
        Assert.DoesNotContain("\"children\"", labelJson, StringComparison.Ordinal);
        Assert.DoesNotContain("\"bindings\"", labelJson, StringComparison.Ordinal);
    }

    [Fact]
    public void Literal_value_round_trips_as_lit()
    {
        var label = ForgeDsl.Label(ForgeDsl.Lit("Home"));
        var json = JsonSerializer.Serialize(label, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("\"lit\":\"Home\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"value\":\"Home\"", json, StringComparison.Ordinal);
        Assert.True(restored?.Value is Literal literal && literal is Text { Value: "Home" });
    }

    [Fact]
    public void Collection_factory_sets_the_items_path()
    {
        var stack = ForgeDsl.VStack(
            ForgeDsl.CollectionView(ForgeDsl.Path("prayers"), ForgeDsl.Label(ForgeDsl.Lit("Caption"))),
            ForgeDsl.BoxView());

        Assert.Equal("vStack", stack.Name);
        Assert.Equal("collectionView", stack.Children[0].Name);
        Assert.True(stack.Children[0].Items is Path { Key: "prayers" });
        var label = Assert.Single(stack.Children[0].Children);
        Assert.Equal("label", label.Name);
        Assert.True(label.Value is Literal literal && literal is Text { Value: "Caption" });
        Assert.Equal("boxView", stack.Children[1].Name);
    }

    [Fact]
    public void Items_accepts_a_path_and_a_filter()
    {
        var path = JsonSerializer.Deserialize<ComponentNode>(
            """{"name":"collectionView","items":"rows","children":[{"name":"label","value":"title"}]}""",
            JsonSerializerOptions.Web);
        Assert.True(path?.Items is Path { Key: "rows" });

        var filter = JsonSerializer.Deserialize<ComponentNode>(
            """
            {
              "name": "collectionView",
              "items": {
                "filter": [
                  { "path": "rows" },
                  { "eq": [ { "path": "title" }, { "path": "state.query" } ] }
                ]
              },
              "children": [ { "name": "label", "value": "title" } ]
            }
            """,
            JsonSerializerOptions.Web);
        Assert.True(filter?.Items is Filter choice
            && choice.Items is Path { Key: "rows" }
            && choice.Predicate is Eq eq
            && eq.Left is Path { Key: "title" }
            && eq.Right is Path { Key: "state.query" });

        var written = JsonSerializer.Serialize(
            ForgeDsl.CollectionView(
                ForgeDsl.Filter(
                    ForgeDsl.Path("rows"),
                    ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Path("state.query"))),
                ForgeDsl.Label(ForgeDsl.Path("title"))),
            JsonSerializerOptions.Web);
        Assert.Contains("\"items\":{\"filter\":", written, StringComparison.Ordinal);

        var number = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{"name":"collectionView","items":1}""",
            JsonSerializerOptions.Web));
        Assert.Contains("items is a path or an expression.", number.Message, StringComparison.Ordinal);

        var flag = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{"name":"collectionView","items":true}""",
            JsonSerializerOptions.Web));
        Assert.Contains("items is a path or an expression.", flag.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Key_round_trips_and_is_omitted_when_absent()
    {
        var list = ForgeDsl.CollectionView(ForgeDsl.Path("prayers"), ForgeDsl.Use("prayer-card")).Key(ForgeDsl.Path("id"));
        var json = JsonSerializer.Serialize(list, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("\"key\":{\"path\":\"id\"}", json, StringComparison.Ordinal);
        Assert.True(restored?.Key is Path { Key: "id" });

        var plain = JsonSerializer.Serialize(
            ForgeDsl.CollectionView(ForgeDsl.Path("prayers"), ForgeDsl.Label(ForgeDsl.Path("title"))),
            JsonSerializerOptions.Web);
        Assert.DoesNotContain("\"key\"", plain, StringComparison.Ordinal);
        var omitted = JsonSerializer.Deserialize<ComponentNode>(
            """{"name":"collectionView","items":"prayers"}""",
            JsonSerializerOptions.Web);
        Assert.Null(omitted?.Key);
    }

    [Fact]
    public void Id_sets_the_child()
    {
        var card = ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Path("title")).Id("title"),
            ForgeDsl.Label(ForgeDsl.Path("author.city")));

        Assert.Equal("title", card.Children[0].Id);
        Assert.Null(card.Children[1].Id);

        var json = JsonSerializer.Serialize(card, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("title", restored.Children[0].Id);
        Assert.Contains("\"id\":\"title\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"motions\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Property_methods_write_literals_and_expressions()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title"))
            .FontSize(22)
            .TextColor("#FFFFFF")
            .Padding(16, 8)
            .BackgroundColor(ForgeDsl.Path("theme.card"))
            .HStart();

        Assert.True(label.Properties?["fontSize"] is Literal size && size is Number { Value: 22 });
        Assert.True(label.Properties?["textColor"] is Literal color && color is Text { Value: "#FFFFFF" });
        Assert.True(label.Properties?["padding"] is Thickness { Left: 16, Top: 8, Right: 16, Bottom: 8 });
        Assert.True(label.Properties?["backgroundColor"] is Expr background && background is Path { Key: "theme.card" });
        Assert.True(label.Properties?["horizontalOptions"] is Literal alignment && alignment is Text { Value: "Start" });
    }

    [Fact]
    public void Named_color_serializes_as_its_name()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title")).TextColor(Colors.White);
        var json = JsonSerializer.Serialize(label, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("\"textColor\":\"White\"", json, StringComparison.Ordinal);
        Assert.True(restored?.Properties?["textColor"] is Literal color && color is Text { Value: "White" });
    }

    [Fact]
    public void Object_property_round_trips_as_json()
    {
        var badge = ForgeDsl.Component("badge").Property(
            "shadow",
            ForgeDsl.Object()
                .Set("brush", "#000000")
                .Set("offset", ForgeDsl.Object().Set("x", 0).Set("y", 6))
                .Set("radius", 16)
                .Set("opacity", 0.16));

        var json = JsonSerializer.Serialize(badge, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);
        var shadow = restored?.Properties?["shadow"] is Fields matched
            ? matched
            : throw new InvalidOperationException("shadow is not an object.");

        Assert.True(shadow.Values["brush"] is Literal brush && brush is Text { Value: "#000000" });
        Assert.True(shadow.Values["radius"] is Literal radius && radius is Number { Value: 16 });
        Assert.True(shadow.Values["opacity"] is Literal opacity && opacity is Number { Value: 0.16 });
        var offset = shadow.Values["offset"] is Fields sides
            ? sides
            : throw new InvalidOperationException("offset is not an object.");
        Assert.True(offset.Values["x"] is Literal x && x is Number { Value: 0 });
        Assert.True(offset.Values["y"] is Literal y && y is Number { Value: 6 });
        Assert.Contains("\"shadow\":{", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Omitted_fields_deserialize_as_empty()
    {
        var restored = JsonSerializer.Deserialize<ComponentNode>(
            """{"name":"label"}""",
            JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("label", restored.Name);
        Assert.Null(restored.Id);
        Assert.Null(restored.Value);
        Assert.Null(restored.Items);
        Assert.Null(restored.Key);
        Assert.Null(restored.Case);
        Assert.False(restored.Default);
        Assert.Null(restored.When);
        Assert.Null(restored.Properties);
        Assert.Null(restored.State);
        Assert.Empty(restored.Children);
        Assert.Empty(restored.Actions);
    }

    [Fact]
    public void State_stores_initial_literals()
    {
        var node = ForgeDsl.VStack().State("filter", "all").State("expanded", false);

        Assert.True(node.State?["filter"] is Text { Value: "all" });
        Assert.True(node.State?["expanded"] is Flag { Value: false });
        Assert.Equal("string", node.StateTypes?["filter"]);
        Assert.Equal("bool", node.StateTypes?["expanded"]);
    }

    [Fact]
    public void Actions_and_state_round_trip()
    {
        const string json = """
            {
              "name": "label",
              "id": "home",
              "items": "prayers",
              "actions": [ { "source": "tap", "popup": "confirm" } ],
              "motions": [ { "name": "fade-in", "target": "title", "duration": 280 } ],
              "state": { "count": 0 }
            }
            """;

        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("home", restored.Id);
        Assert.True(restored.Items is Path { Key: "prayers" });
        var action = Assert.Single(restored.Actions);
        Assert.Equal("tap", action.Source);
        Assert.True(action.Command is Popup { Name: "confirm" });
        Assert.True(restored.State?["count"] is Number { Value: 0d });

        var written = JsonSerializer.Serialize(restored, JsonSerializerOptions.Web);
        var again = JsonSerializer.Deserialize<ComponentNode>(written, JsonSerializerOptions.Web);
        Assert.DoesNotContain("\"motions\"", written, StringComparison.Ordinal);
        Assert.True(again?.Actions[0].Command is Popup { Name: "confirm" });
        Assert.True(again?.State?["count"] is Number { Value: 0d });
    }

    [Fact]
    public void Padding_round_trips()
    {
        const string json = """
            {
              "name": "card",
              "properties": { "padding": { "left": 16, "top": 8, "right": 16, "bottom": 8 } }
            }
            """;

        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.True(restored.Properties?["padding"] is Thickness { Left: 16, Top: 8, Right: 16, Bottom: 8 });
        var again = JsonSerializer.Deserialize<ComponentNode>(
            JsonSerializer.Serialize(restored, JsonSerializerOptions.Web),
            JsonSerializerOptions.Web);
        Assert.True(again?.Properties?["padding"] is Thickness { Left: 16, Top: 8, Right: 16, Bottom: 8 });
    }

    [Fact]
    public void Version_matches_when_the_documents_match()
    {
        var first = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")));
        var second = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")));

        Assert.Equal(first.Version, second.Version, StringComparer.Ordinal);
        Assert.Equal(64, first.Version.Length);
    }

    [Fact]
    public void Version_changes_when_a_node_changes()
    {
        var first = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")));
        var second = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("note")));

        Assert.NotEqual(first.Version, second.Version, StringComparer.Ordinal);
    }

    [Fact]
    public void Document_parses_two_pages()
    {
        var document = ForgeDsl.Document()
            .Define("title", ForgeDsl.Label(ForgeDsl.Path("document.title")))
            .Page("home", ForgeDsl.VStack(ForgeDsl.Use("title")), "Home")
            .Page("detail", ForgeDsl.Label(ForgeDsl.Lit("More")), "Detail");

        var json = JsonSerializer.Serialize(document, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ForgeDocument>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal(VersionOf(json), document.Version, StringComparer.Ordinal);
        Assert.Equal(document.Version, restored.Version, StringComparer.Ordinal);
        Assert.Equal("label", restored.Components["title"].Name);
        Assert.Equal("document.title", AssertPath(restored.Components["title"]));
        Assert.Equal("vStack", restored.Pages["home"].Name);
        Assert.Equal("Home", restored.Pages["home"].Title);
        Assert.Equal("title", restored.Pages["home"].Children[0].Name);
        Assert.Equal("label", restored.Pages["detail"].Name);
        Assert.Equal("Detail", restored.Pages["detail"].Title);
        Assert.Contains("\"pages\"", json, StringComparison.Ordinal);
        Assert.Contains("\"title\":\"Home\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"screens\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"id\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Omitted_document_maps_deserialize_as_empty()
    {
        var restored = JsonSerializer.Deserialize<ForgeDocument>("""{"version":"1"}""", JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("1", restored.Version);
        Assert.Empty(restored.Components);
        Assert.Empty(restored.Pages);
    }

    [Fact]
    public void Define_rejects_a_duplicate_name()
    {
        var document = ForgeDsl.Document().Define("title", ForgeDsl.Label(ForgeDsl.Path("document.title")));

        Assert.Throws<ArgumentException>(() => document.Define("title", ForgeDsl.Label(ForgeDsl.Path("other"))));
    }

    [Fact]
    public void Submit_without_fields_omits_the_list()
    {
        var node = new ComponentNode
        {
            Name = "button",
            Actions = [new Action("submit", ForgeDsl.Submit("profile"))],
        };

        var json = JsonSerializer.Serialize(node, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("\"form\":\"profile\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"fields\"", json, StringComparison.Ordinal);
        Assert.True(restored?.Actions[0].Command is Submit { Form: "profile", Fields: null });
    }

    [Fact]
    public void Submit_with_names_keeps_the_list()
    {
        var named = new ComponentNode
        {
            Name = "button",
            Actions = [new Action("submit", ForgeDsl.Submit("profile", "name"))],
        };
        var empty = new ComponentNode
        {
            Name = "button",
            Actions = [new Action("submit", ForgeDsl.Submit("profile", []))],
        };

        var namedJson = JsonSerializer.Serialize(named, JsonSerializerOptions.Web);
        var emptyJson = JsonSerializer.Serialize(empty, JsonSerializerOptions.Web);

        Assert.Contains("\"fields\":[\"name\"]", namedJson, StringComparison.Ordinal);
        Assert.Contains("\"fields\":[]", emptyJson, StringComparison.Ordinal);
    }

    [Fact]
    public void Navigate_page_round_trips()
    {
        var node = new ComponentNode
        {
            Name = "label",
            Actions = [new Action("tap", ForgeDsl.Navigate("detail"))],
        };

        var json = JsonSerializer.Serialize(node, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("\"navigate\":{", json, StringComparison.Ordinal);
        Assert.Contains("\"page\":\"detail\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"screen\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"action\":\"navigate\"", json, StringComparison.Ordinal);
        Assert.True(restored?.Actions[0].Command is Navigate { Page: "detail", Url: null });
    }

    [Fact]
    public void Navigate_url_reads_a_path_from_the_row()
    {
        const string json = """
            {
              "name": "label",
              "actions": [ { "action": "navigate", "url": { "path": "href" } } ]
            }
            """;

        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);
        var written = JsonSerializer.Serialize(restored, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.True(restored.Actions[0].Command is Navigate { Page: null, Url: Path { Key: "href" } });
        Assert.Contains("\"action\":\"navigate\"", written, StringComparison.Ordinal);
        Assert.Contains("\"path\":\"href\"", written, StringComparison.Ordinal);
        Assert.DoesNotContain("\"navigate\":", written, StringComparison.Ordinal);
        Assert.DoesNotContain("\"screen\"", written, StringComparison.Ordinal);
    }

    [Fact]
    public void Navigate_url_string_is_that_address()
    {
        var node = new ComponentNode
        {
            Name = "label",
            Actions = [new Action(null, ForgeDsl.Navigate(ForgeDsl.Lit("https://example.com/page")))],
        };

        var json = JsonSerializer.Serialize(node, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("\"url\":\"https://example.com/page\"", json, StringComparison.Ordinal);
        Assert.True(restored?.Actions[0].Command is Navigate navigate
            && navigate.Url is Literal literal
            && literal is Text { Value: "https://example.com/page" });
    }

    [Fact]
    public void Navigate_rejects_a_screen_name()
    {
        var error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{ "name": "label", "actions": [ { "navigate": { "screen": "detail" } } ] }""",
            JsonSerializerOptions.Web));

        Assert.Contains("screen", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Navigate_sheet_round_trips()
    {
        var node = new ComponentNode
        {
            Name = "label",
            Actions = [new Action("tap", ForgeDsl.Navigate("detail", Presentation.Sheet))],
        };

        var json = JsonSerializer.Serialize(node, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("\"presentation\":\"sheet\"", json, StringComparison.Ordinal);
        Assert.True(restored?.Actions[0].Command is Navigate { Page: "detail", Presentation: Presentation.Sheet });
    }

    [Fact]
    public void Navigate_url_keeps_a_presentation()
    {
        const string json = """
            {
              "name": "label",
              "actions": [ { "action": "navigate", "url": "https://example.com/page", "presentation": "push" } ]
            }
            """;

        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);
        var written = JsonSerializer.Serialize(restored, JsonSerializerOptions.Web);

        Assert.True(restored?.Actions[0].Command is Navigate { Presentation: Presentation.Push });
        Assert.Contains("\"presentation\":\"push\"", written, StringComparison.Ordinal);
    }

    [Fact]
    public void Navigate_rejects_a_presentation_that_is_not_push_or_sheet()
    {
        var parsed = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{ "name": "label", "actions": [ { "navigate": { "page": "detail", "presentation": "modal" } } ] }""",
            JsonSerializerOptions.Web));
        Assert.Contains("presentation", parsed.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void On_keeps_a_custom_event_name()
    {
        var node = ForgeDsl.Button(ForgeDsl.Lit("Reload")).On("refresh", ForgeDsl.Intent("reload"));

        var json = JsonSerializer.Serialize(node, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("\"source\":\"refresh\"", json, StringComparison.Ordinal);
        Assert.Equal("refresh", restored!.Actions[0].Source);
    }

    [Fact]
    public void On_tap_and_submit_call_the_named_methods()
    {
        var tap = ForgeDsl.Button(ForgeDsl.Lit("Open")).On("tap", ForgeDsl.Back());
        var submit = ForgeDsl.Button(ForgeDsl.Lit("Save")).On("submit", ForgeDsl.Submit("profile"));

        var tapped = Assert.Single(tap.Actions);
        var submitted = Assert.Single(submit.Actions);
        Assert.Equal("tap", tapped.Source);
        Assert.Equal("submit", submitted.Source);
        Assert.True(tapped.Command is Back);
        Assert.True(submitted.Command is Submit { Form: "profile" });
    }

    [Fact]
    public void Navigate_rejects_a_url_without_one_target()
    {
        var missing = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{ "name": "label", "actions": [ { "action": "navigate" } ] }""",
            JsonSerializerOptions.Web));
        Assert.Contains("url", missing.Message, StringComparison.Ordinal);

        var bare = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{ "name": "label", "actions": [ { "url": { "path": "href" } } ] }""",
            JsonSerializerOptions.Web));
        Assert.Contains("navigate", bare.Message, StringComparison.Ordinal);

        var both = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{ "name": "label", "actions": [ { "action": "navigate", "url": { "path": "href" }, "navigate": { "page": "detail" } } ] }""",
            JsonSerializerOptions.Web));
        Assert.Contains("one command", both.Message, StringComparison.Ordinal);
    }

    private static string AssertPath(ComponentNode node)
    {
        return node.Value is Path path
            ? path.Key
            : throw new InvalidOperationException("Expected a path.");
    }

    private static string VersionOf(string json)
    {
        var root = JsonNode.Parse(json) as JsonObject
            ?? throw new JsonException("A Reactor.Forge document must be a JSON object.");
        var written = root["version"]?.GetValue<string>()
            ?? throw new JsonException("version must be a string.");
        root.Remove("version");
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(root.ToJsonString(JsonSerializerOptions.Web))));
        Assert.Equal(hash, written, StringComparer.Ordinal);
        return written;
    }
}
