using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Keeps titles with and, or, and not. A collection walks each filter. The check is ordinal.
/// </summary>
internal static class Match
{
    internal const string Title = "Match";

    internal const string Note = "and keeps a title that starts with T and contains h. That is Three. or keeps a title that ends with o or starts with O. That is One and Two. not contains e keeps Two.";

    internal const string Dsl = """
        var starts = ForgeDsl.And(
            ForgeDsl.StartsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("T")),
            ForgeDsl.Contains(ForgeDsl.Path("title"), ForgeDsl.Lit("h")));
        ForgeDsl.CollectionView(
            ForgeDsl.Filter(ForgeDsl.Path("rows"), starts),
            ForgeDsl.Label(ForgeDsl.Path("title")));
        ForgeDsl.Label(ForgeDsl.Count(ForgeDsl.Path("rows"), starts)).FontSize(22);

        var ends = ForgeDsl.Or(
            ForgeDsl.EndsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("o")),
            ForgeDsl.StartsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("O")));
        ForgeDsl.CollectionView(
            ForgeDsl.Filter(ForgeDsl.Path("rows"), ends),
            ForgeDsl.Label(ForgeDsl.Path("title")));
        ForgeDsl.Label(ForgeDsl.Count(ForgeDsl.Path("rows"), ends)).FontSize(22);

        var misses = ForgeDsl.Not(ForgeDsl.Contains(ForgeDsl.Path("title"), ForgeDsl.Lit("e")));
        ForgeDsl.CollectionView(
            ForgeDsl.Filter(ForgeDsl.Path("rows"), misses),
            ForgeDsl.Label(ForgeDsl.Path("title")));
        ForgeDsl.Label(ForgeDsl.Count(ForgeDsl.Path("rows"), misses)).FontSize(22);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/match")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/match", () => ExamplePage.Serve(Title, Note, Dsl, App, WalkData.Document, Body())).WithName("GetExpressionsMatch");

    private static ComponentNode Body() => ForgeDsl
        .VStack(
            Group(
                "starts with T and contains h",
                ForgeDsl.And(
                    ForgeDsl.StartsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("T")),
                    ForgeDsl.Contains(ForgeDsl.Path("title"), ForgeDsl.Lit("h")))),
            Group(
                "ends with o or starts with O",
                ForgeDsl.Or(
                    ForgeDsl.EndsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("o")),
                    ForgeDsl.StartsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("O")))),
            Group(
                "does not contain e",
                ForgeDsl.Not(ForgeDsl.Contains(ForgeDsl.Path("title"), ForgeDsl.Lit("e")))))
        .Spacing(16);

    private static ComponentNode Group(string caption, Expr predicate) => ForgeDsl
        .VStack(
            ForgeDsl.Label(ForgeDsl.Lit(caption)).FontSize(13).TextColor(ExampleViews.Muted),
            ExpressionView.Titles(ForgeDsl.Filter(ForgeDsl.Path("rows"), predicate)),
            ExpressionView.Line("count", ForgeDsl.Count(ForgeDsl.Path("rows"), predicate)))
        .Spacing(8);
}
