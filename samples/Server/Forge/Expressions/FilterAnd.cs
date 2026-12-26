using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Keeps posted articles. count reads 2. The scores are 40 and 25, so min reads 25 and max reads 40.
/// </summary>
internal static class FilterAnd
{
    internal const string Title = "Filter and";

    internal const string Note = "and keeps a row when kind is article and posted is true. That is One and Three. count reads 2. min of those scores is 25. max is 40.";

    internal const string Dsl = """
        var postedArticles = ForgeDsl.And(
            ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article")),
            ForgeDsl.Path("posted"));
        var rows = ForgeDsl.Filter(ForgeDsl.Path("rows"), postedArticles);
        var scores = ForgeDsl.Map(rows, ForgeDsl.Path("score"));
        ForgeDsl.CollectionView(rows, ForgeDsl.Label(ForgeDsl.Path("title")));
        ForgeDsl.Label(ForgeDsl.Count(ForgeDsl.Path("rows"), postedArticles)).FontSize(22);
        ForgeDsl.Label(ForgeDsl.Min(scores)).FontSize(22);
        ForgeDsl.Label(ForgeDsl.Max(scores)).FontSize(22);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/filter-and")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/filter-and", () => ExamplePage.Serve(Title, Note, Dsl, App, PredicateData.Document, Body())).WithName("GetExpressionsFilterAnd");

    private static ComponentNode Body() => WalkViews.Group(
        "articles and posted",
        ForgeDsl.And(
            ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article")),
            ForgeDsl.Path("posted")));
}
