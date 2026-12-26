using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Keeps audio, or a score above 30. That is One and Two. count reads 2. min of those scores is 10. max is 40.
/// </summary>
internal static class FilterOr
{
    internal const string Title = "Filter or";

    internal const string Note = "or keeps a row when kind is audio or score is above 30. That is One and Two. count reads 2. min of those scores is 10. max is 40.";

    internal const string Dsl = """
        ForgeDsl.CollectionView(
            ForgeDsl.Filter(
                ForgeDsl.Path("rows"),
                ForgeDsl.Or(
                    ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio")),
                    ForgeDsl.Gt(ForgeDsl.Path("score"), ForgeDsl.Lit(30)))),
            ForgeDsl.Label(ForgeDsl.Path("title")));
        ForgeDsl.Count(
            ForgeDsl.Path("rows"),
            ForgeDsl.Or(
                ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio")),
                ForgeDsl.Gt(ForgeDsl.Path("score"), ForgeDsl.Lit(30))));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/filter-or")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/filter-or", () => ExamplePage.Serve(Title, Note, Dsl, App, PredicateData.Document, Body())).WithName("GetExpressionsFilterOr");

    private static ComponentNode Body() => WalkViews.Group(
        "audio or score above 30",
        ForgeDsl.Or(
            ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio")),
            ForgeDsl.Gt(ForgeDsl.Path("score"), ForgeDsl.Lit(30))));
}
