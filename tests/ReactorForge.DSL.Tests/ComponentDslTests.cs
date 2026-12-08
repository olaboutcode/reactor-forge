using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class ComponentDslTests
{
    [Fact]
    public void Label_and_stack_round_trip_as_json()
    {
        var when = ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article"));
        var stack = ForgeDsl.VStack(
            ForgeDsl.Label("title")
                .TextColor("#FFFFFF")
                .When(when));

        var json = JsonSerializer.Serialize(stack, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("vStack", restored.Name);
        Assert.Null(restored.Id);
        Assert.Null(restored.Value);
        Assert.Null(restored.Items);
        Assert.Null(restored.When);
        Assert.Null(restored.Properties);
        Assert.Null(restored.State);
        Assert.Empty(restored.Actions);
        Assert.Empty(restored.Motions);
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
            ForgeDsl.CollectionView("prayers", ForgeDsl.Label(ForgeDsl.Lit("Caption"))),
            ForgeDsl.BoxView());

        Assert.Equal("vStack", stack.Name);
        Assert.Equal("collectionView", stack.Children[0].Name);
        Assert.Equal("prayers", stack.Children[0].Items?.Key);
        var label = Assert.Single(stack.Children[0].Children);
        Assert.Equal("label", label.Name);
        Assert.True(label.Value is Literal literal && literal is Text { Value: "Caption" });
        Assert.Equal("boxView", stack.Children[1].Name);
    }

    [Fact]
    public void Id_and_play_fill_the_node()
    {
        var card = ForgeDsl.VStack(
                ForgeDsl.Label("title").Id("title"),
                ForgeDsl.Label("author.city"))
            .Motion(ForgeDsl.Play("fade-in", target: "title"))
            .Motion(ForgeDsl.Play("slide-in", target: "card", after: "fade-in", stagger: 60));

        Assert.Equal("title", card.Children[0].Id);
        Assert.Null(card.Children[1].Id);
        Assert.Equal("fade-in", card.Motions[0].Name);
        Assert.Equal("title", card.Motions[0].Target);
        Assert.Null(card.Motions[0].After);
        Assert.Null(card.Motions[0].Stagger);
        Assert.Equal("slide-in", card.Motions[1].Name);
        Assert.Equal("card", card.Motions[1].Target);
        Assert.Equal("fade-in", card.Motions[1].After);
        Assert.Equal(60, card.Motions[1].Stagger);

        var json = JsonSerializer.Serialize(card, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("title", restored.Children[0].Id);
        Assert.Equal(2, restored.Motions.Count);
        Assert.Equal("fade-in", restored.Motions[1].After);
        Assert.Equal(60, restored.Motions[1].Stagger);
        Assert.Contains("\"id\":\"title\"", json, StringComparison.Ordinal);
        Assert.Contains(
            """{"name":"fade-in","target":"title"}""",
            json,
            StringComparison.Ordinal);
        Assert.Contains(
            """{"name":"slide-in","target":"card","after":"fade-in","stagger":60}""",
            json,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Property_methods_write_literals_and_expressions()
    {
        var label = ForgeDsl.Label("title")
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
        var label = ForgeDsl.Label("title").TextColor(Colors.White);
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
        Assert.Null(restored.When);
        Assert.Null(restored.Properties);
        Assert.Null(restored.State);
        Assert.Empty(restored.Children);
        Assert.Empty(restored.Actions);
        Assert.Empty(restored.Motions);
    }

    [Fact]
    public void State_stores_initial_literals()
    {
        var node = ForgeDsl.VStack().State("filter", "all").State("expanded", false);

        Assert.True(node.State?["filter"] is Text { Value: "all" });
        Assert.True(node.State?["expanded"] is Flag { Value: false });
    }

    [Fact]
    public void Actions_motions_and_state_round_trip()
    {
        const string json = """
            {
              "name": "label",
              "id": "home",
              "items": "prayers",
              "actions": [ { "source": "tap", "popup": "confirm" } ],
              "motions": [ { "name": "fade-in", "target": "title" } ],
              "state": { "count": 0 }
            }
            """;

        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("home", restored.Id);
        Assert.Equal("prayers", restored.Items?.Key);
        var action = Assert.Single(restored.Actions);
        Assert.Equal("tap", action.Source);
        Assert.True(action.Command is Popup { Name: "confirm" });
        var motion = Assert.Single(restored.Motions);
        Assert.Equal("fade-in", motion.Name);
        Assert.Equal("title", motion.Target);
        Assert.Null(motion.After);
        Assert.Null(motion.Stagger);
        Assert.True(restored.State?["count"] is Number { Value: 0d });

        var written = JsonSerializer.Serialize(restored, JsonSerializerOptions.Web);
        var again = JsonSerializer.Deserialize<ComponentNode>(written, JsonSerializerOptions.Web);
        Assert.True(again?.Actions[0].Command is Popup { Name: "confirm" });
        Assert.True(again?.State?["count"] is Number { Value: 0d });
    }

    [Fact]
    public void Motion_rejects_recipe_timing()
    {
        var duration = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{ "name": "label", "motions": [ { "name": "fade-in", "duration": 280 } ] }""",
            JsonSerializerOptions.Web));
        Assert.Contains("duration", duration.Message, StringComparison.Ordinal);

        var delay = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{ "name": "label", "motions": [ { "name": "fade-in", "delay": 80 } ] }""",
            JsonSerializerOptions.Web));
        Assert.Contains("delay", delay.Message, StringComparison.Ordinal);

        var trigger = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{ "name": "label", "motions": [ { "name": "fade-in", "trigger": "appear" } ] }""",
            JsonSerializerOptions.Web));
        Assert.Contains("trigger", trigger.Message, StringComparison.Ordinal);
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
    public void Document_parses_two_pages()
    {
        var document = ForgeDsl.Document("2026-12-04.1")
            .Define("title", ForgeDsl.Label("document.title"))
            .Page("home", ForgeDsl.VStack(ForgeDsl.Use("title")), "Home")
            .Page("detail", ForgeDsl.Label(ForgeDsl.Lit("More")), "Detail");

        var json = JsonSerializer.Serialize(document, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ForgeDocument>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("2026-12-04.1", restored.Version);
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
        Assert.Empty(restored.Components);
        Assert.Empty(restored.Pages);
    }

    [Fact]
    public void Define_rejects_a_duplicate_name()
    {
        var document = ForgeDsl.Document("1").Define("title", ForgeDsl.Label("document.title"));

        Assert.Throws<ArgumentException>(() => document.Define("title", ForgeDsl.Label("other")));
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
}
