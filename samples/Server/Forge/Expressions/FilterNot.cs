using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Keeps a row when posted is false. That is Two. count reads 1. min and max of that score are 10.
/// </summary>
internal static class FilterNot
{
    internal const string Title = "Filter not";

    internal const string Note = "not keeps a row when posted is false. That is Two. count reads 1. min and max of that score are 10.";

    internal const string Dsl = """
        ForgeDsl.CollectionView(
            ForgeDsl.Filter(
                ForgeDsl.Path("rows"),
                ForgeDsl.Not(ForgeDsl.Path("posted"))),
            ForgeDsl.Label(ForgeDsl.Path("title")));
        ForgeDsl.Min(
            ForgeDsl.Map(
                ForgeDsl.Filter(
                    ForgeDsl.Path("rows"),
                    ForgeDsl.Not(ForgeDsl.Path("posted"))),
                ForgeDsl.Path("score")));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/filter-not")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/filter-not", () => ExamplePage.Serve(Title, Note, Dsl, App, PredicateData.Document, Body())).WithName("GetExpressionsFilterNot");

    private static ComponentNode Body() => WalkViews.Group("not posted", ForgeDsl.Not(ForgeDsl.Path("posted")));
}
