using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Counts every row, the article rows, and the rows whose kind matches state.query.
/// </summary>
internal static class Count
{
    internal const string Title = "Count";

    internal const string Note = "The first count is every row, so it reads 3. The second count keeps kind article, so it reads 2. State stores query as article. The entry writes that key, and the third count reads state.query.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl.Label(ForgeDsl.Lit("rows")).FontSize(13),
                ForgeDsl.Label(ForgeDsl.Count(ForgeDsl.Path("rows"))).FontSize(22),
                ForgeDsl.Label(ForgeDsl.Lit("articles")).FontSize(13),
                ForgeDsl.Label(ForgeDsl.Count(
                    ForgeDsl.Path("rows"),
                    ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article")))).FontSize(22),
                ForgeDsl.Entry(ForgeDsl.Path("state.query")).Id("query").Placeholder("kind"),
                ForgeDsl.Label(ForgeDsl.Lit("query")).FontSize(13),
                ForgeDsl.Label(ForgeDsl.Count(
                    ForgeDsl.Path("rows"),
                    ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Path("state.query")))).FontSize(22))
            .State("query", "article");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/count")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes)
        => routes
            .MapGet("/expressions/count", Handle)
            .WithName("GetExpressionsCount");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App, WalkData.Document),
                ExpressionView.Line("rows", ForgeDsl.Count(ForgeDsl.Path("rows"))),
                ExpressionView.Line(
                    "articles",
                    ForgeDsl.Count(
                        ForgeDsl.Path("rows"),
                        ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article")))),
                ExampleViews.Field(ForgeDsl.Entry(ForgeDsl.Path("state.query")).Id("query").Placeholder("kind")),
                ExpressionView.Line(
                    "query",
                    ForgeDsl.Count(
                        ForgeDsl.Path("rows"),
                        ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Path("state.query")))))
            .State("query", "article");
        return ExamplePage.Show(Title, page);
    }
}
