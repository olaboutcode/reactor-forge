using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// delta is -2.5. abs reads 2.5. round reads -3. score is 7. clamp from 0 to 5 reads 5.
/// </summary>
internal static class Bounds
{
    internal const string Title = "Bounds";

    internal const string Note = "delta is -2.5. abs reads 2.5. round reads -3. score is 7. clamp from 0 to 5 reads 5.";

    internal const string Document = """
        { "delta": -2.5, "score": 7 }
        """;

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Lit("abs")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Abs(ForgeDsl.Path("delta"))).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("round")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Round(ForgeDsl.Path("delta"))).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("clamp")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Clamp(ForgeDsl.Path("score"), ForgeDsl.Lit(0), ForgeDsl.Lit(5))).FontSize(22));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/bounds")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/bounds", () => ExamplePage.Serve(Title, Note, Dsl, App, Document, Body())).WithName("GetExpressionsBounds");

    private static ComponentNode Body() => ForgeDsl
        .VStack(
            ExpressionView.Line("abs", ForgeDsl.Abs(ForgeDsl.Path("delta"))),
            ExpressionView.Line("round", ForgeDsl.Round(ForgeDsl.Path("delta"))),
            ExpressionView.Line("clamp", ForgeDsl.Clamp(ForgeDsl.Path("score"), ForgeDsl.Lit(0), ForgeDsl.Lit(5))))
        .Spacing(8);
}
