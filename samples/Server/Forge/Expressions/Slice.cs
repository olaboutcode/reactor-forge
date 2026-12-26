using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// first of amounts is 1. last is 3. indexOf 2 is 1. slice of rows from 1 draws Two and Three.
/// </summary>
internal static class Slice
{
    internal const string Title = "Slice";

    internal const string Note = "first of amounts is 1. last is 3. indexOf 2 is 1. slice of rows from 1 draws Two and Three.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Lit("first")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.First(ForgeDsl.Path("amounts"))).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("last")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Last(ForgeDsl.Path("amounts"))).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("index")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.IndexOf(ForgeDsl.Path("amounts"), ForgeDsl.Lit(2))).FontSize(22),
            ForgeDsl.CollectionView(
                ForgeDsl.Slice(ForgeDsl.Path("rows"), ForgeDsl.Lit(1)),
                ForgeDsl.Label(ForgeDsl.Path("title"))));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/slice")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/slice", () => ExamplePage.Serve(Title, Note, Dsl, App, WalkData.Document, Body())).WithName("GetExpressionsSlice");

    private static ComponentNode Body() => ForgeDsl
        .VStack(
            ExpressionView.Line("first", ForgeDsl.First(ForgeDsl.Path("amounts"))),
            ExpressionView.Line("last", ForgeDsl.Last(ForgeDsl.Path("amounts"))),
            ExpressionView.Line("index", ForgeDsl.IndexOf(ForgeDsl.Path("amounts"), ForgeDsl.Lit(2))),
            ExpressionView.Titles(ForgeDsl.Slice(ForgeDsl.Path("rows"), ForgeDsl.Lit(1))))
        .Spacing(8);
}
