using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// An entry writes state.query. The collection walks the filter of titles that contain that text.
/// </summary>
internal static class Search
{
    internal const string Title = "Search";

    internal const string Note = "The entry writes state.query. The collection walks the filter of titles that contain that text. The check is ordinal. An empty query matches every title, so the list starts as One, Two, and Three. h keeps Three. T keeps Two and Three.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl.Entry(ForgeDsl.Path("state.query")).Id("query").Placeholder("title"),
                ForgeDsl.CollectionView(
                    ForgeDsl.Filter(
                        ForgeDsl.Path("rows"),
                        ForgeDsl.Contains(ForgeDsl.Path("title"), ForgeDsl.Path("state.query"))),
                    ForgeDsl.Label(ForgeDsl.Path("title"))),
                ForgeDsl.Label(ForgeDsl.Count(
                    ForgeDsl.Path("rows"),
                    ForgeDsl.Contains(ForgeDsl.Path("title"), ForgeDsl.Path("state.query")))).FontSize(22))
            .State("query", "");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/search")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/search", Handle).WithName("GetExpressionsSearch");

    private static IResult Handle()
    {
        var query = ForgeDsl.Contains(ForgeDsl.Path("title"), ForgeDsl.Path("state.query"));
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App, WalkData.Document),
                ExampleViews.Field(ForgeDsl.Entry(ForgeDsl.Path("state.query")).Id("query").Placeholder("title")),
                ForgeDsl
                    .CollectionView(
                        ForgeDsl.Filter(ForgeDsl.Path("rows"), query),
                        ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22).TextColor(ExampleViews.Ink))
                    .HeightRequest(160),
                ExpressionView.Line("count", ForgeDsl.Count(ForgeDsl.Path("rows"), query)))
            .State("query", "");
        return ExamplePage.Show(Title, page);
    }
}
