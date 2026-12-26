using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Keeps the rows whose kind is article. The collection walks that filter. kind reads the element.
/// </summary>
internal static class Filter
{
    internal const string Title = "Filter";

    internal const string Note = "rows has three elements. One and Three have kind article. filter keeps those elements. kind reads the element. The collection draws each title.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Lit("articles")).FontSize(13),
            ForgeDsl.CollectionView(
                ForgeDsl.Filter(
                    ForgeDsl.Path("rows"),
                    ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article"))),
                ForgeDsl.Label(ForgeDsl.Path("title"))));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/filter")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/filter", () => ExamplePage.Serve(Title, Note, Dsl, App, WalkData.Document, Body())).WithName("GetExpressionsFilter");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(
                ForgeDsl.Label(ForgeDsl.Lit("articles")).FontSize(13).TextColor(ExampleViews.Muted),
                ExpressionView.Titles(ForgeDsl.Filter(
                    ForgeDsl.Path("rows"),
                    ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article")))))
            .Spacing(2);
    }
}
