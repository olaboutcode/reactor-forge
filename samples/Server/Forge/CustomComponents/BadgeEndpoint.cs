using ReactorForge.DSL;

namespace Server.Forge.CustomComponents;

/// <summary>
/// The app draws each badge from the custom properties on that node. The first value is item.tag and featured is true. The second value is the literal Later.
/// </summary>
internal static class BadgeEndpoint
{
    internal const string Title = "Badge";

    internal const string Note = "The app draws each badge from the custom properties on that node. The first value is item.tag and featured is true. The second value is the literal Later.";

    internal const string Dsl = """
        ForgeDsl
            .Component("badge")
            .Value(ForgeDsl.Path("item.tag"))
            .Custom("featured", ForgeDsl.Lit(value: true))
            .Custom("count", ForgeDsl.Lit(2))
            .Custom("note", "Pinned")
            .Custom("caption", ForgeDsl.Path("item.caption"))
            .Margin(24, 16, 24, 8)
            .Custom(
                "shadow",
                ForgeDsl
                    .Object()
                    .Set("brush", "#000000")
                    .Set("offset", ForgeDsl.Object().Set("x", 0).Set("y", 6))
                    .Set("radius", 12)
                    .Set("opacity", 0.16))
            .With(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Child from the document"))
                    .FontSize(12)
                    .TextColor("#8E8E93"));

        ForgeDsl
            .Component("badge")
            .Value(ForgeDsl.Lit("Later"))
            .Custom("featured", ForgeDsl.Lit(value: false))
            .Custom("count", ForgeDsl.Lit(5))
            .Custom("note", "Queued")
            .Custom("caption", ForgeDsl.Lit("Afternoon"))
            .Margin(24, 8, 24, 24)
            .Custom(
                "shadow",
                ForgeDsl
                    .Object()
                    .Set("brush", "#000000")
                    .Set("offset", ForgeDsl.Object().Set("x", 0).Set("y", 6))
                    .Set("radius", 12)
                    .Set("opacity", 0.16));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/badge")
            .Data(data);
        """;

    internal const string Data = """
        {
          "item": { "tag": "New", "caption": "Hello" }
        }
        """;

    internal static void Map(IEndpointRouteBuilder routes)
        => routes
            .MapGet("/badge", () => ExamplePage.Serve(Title, Note, Dsl, App, Data, Body()))
            .WithName("GetBadge");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(
                Card(
                    ForgeDsl.Path("item.tag"),
                    ForgeDsl.Lit(value: true),
                    ForgeDsl.Lit(2),
                    "Pinned",
                    ForgeDsl.Path("item.caption"),
                    24,
                    16,
                    24,
                    8,
                    child: true),
                Card(
                    ForgeDsl.Lit("Later"),
                    ForgeDsl.Lit(value: false),
                    ForgeDsl.Lit(5),
                    "Queued",
                    ForgeDsl.Lit("Afternoon"),
                    24,
                    8,
                    24,
                    24,
                    child: false))
            .Spacing(0)
            .BackgroundColor(ExampleViews.Paper);
    }

    private static ComponentNode Card(
        Expr value,
        Expr featured,
        Expr count,
        string note,
        Expr caption,
        double left,
        double top,
        double right,
        double bottom,
        bool child)
    {
        var node = ForgeDsl
            .Component("badge")
            .Value(value)
            .Custom("featured", featured)
            .Custom("count", count)
            .Custom("note", note)
            .Custom("caption", caption)
            .Margin(left, top, right, bottom)
            .Custom(
                "shadow",
                ForgeDsl
                    .Object()
                    .Set("brush", "#000000")
                    .Set("offset", ForgeDsl.Object().Set("x", 0).Set("y", 6))
                    .Set("radius", 12)
                    .Set("opacity", 0.16));
        return child
            ? node.With(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Child from the document"))
                    .FontSize(12)
                    .TextColor(ExampleViews.Muted))
            : node;
    }
}
