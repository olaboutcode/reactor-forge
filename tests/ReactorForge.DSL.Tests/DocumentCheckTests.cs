using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class DocumentCheckTests
{
    [Fact]
    public void Check_names_an_unknown_property()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title")) with
        {
            Properties = new Dictionary<string, PropertyValue>(StringComparer.Ordinal)
            {
                ["fontSizee"] = new Literal(new Number(12)),
            },
        };
        var document = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.VStack(ForgeDsl.Label(ForgeDsl.Path("one")), ForgeDsl.Label(ForgeDsl.Path("two")), label));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains(
            "pages.home.children[2].properties.fontSizee: Unknown property 'fontSizee' on 'label'.",
            error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Check_names_an_unknown_opcode()
    {
        var error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ForgeDocument>(
            """{"version":"1","pages":{"home":{"name":"label","value":{"nope":1}}}}""",
            JsonSerializerOptions.Web));

        Assert.Contains("pages.home.value: Unknown opcode 'nope'.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Check_names_a_missing_page_body()
    {
        var document = JsonSerializer.Deserialize<ForgeDocument>(
            """{"version":"1","pages":{"home":{}}}""",
            JsonSerializerOptions.Web);

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document!));

        Assert.Contains("pages.home: A page needs a body.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Check_names_a_missing_component()
    {
        var document = JsonSerializer.Deserialize<ForgeDocument>(
            """{"version":"1","components":{"card":{}},"pages":{"home":{"name":"label"}}}""",
            JsonSerializerOptions.Web);

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document!));

        Assert.Contains(
            "components.card: A Reactor.Forge document entry must be a named component.",
            error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Check_rejects_a_property_value_of_the_wrong_shape()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title")) with
        {
            Properties = new Dictionary<string, PropertyValue>(StringComparer.Ordinal)
            {
                ["fontSize"] = new Literal(new Flag(true)),
            },
        };
        var document = ForgeDsl.Document().Page("home", label);

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains(
            "pages.home.properties.fontSize: Property 'fontSize' on 'label' does not take a boolean.",
            error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Check_accepts_a_valid_document()
    {
        var body = ForgeDsl.VStack(
                ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22).TextColor(Colors.White).Padding(12),
                ForgeDsl.Label(ForgeDsl.Path("note")).FontSize(ForgeDsl.Path("size")),
                ForgeDsl.BoxView().CornerRadius(4).IsEnabled(true),
                ForgeDsl.Grid().Columns("*", "*"),
                ForgeDsl.Border().Shadow("#000000", 4, 0.2, 0, 1).StrokeCornerRadius(1, 2, 3, 4),
                ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("title")))
                    .ItemsLayout(new VerticalGridItemsLayout(2))
                    .Header(ForgeDsl.Label(ForgeDsl.Path("heading")))
                    .EmptyView(ForgeDsl.Label(ForgeDsl.Lit("None"))),
                ForgeDsl.Use("badge"))
            .SafeAreaEdges(SafeAreaEdges.Container);
        var document = ForgeDsl.Document()
            .Define("badge", ForgeDsl.Component("badge").Property("tone", "gold"))
            .Page("home", body);

        ForgeDsl.Check(document);
    }
}
