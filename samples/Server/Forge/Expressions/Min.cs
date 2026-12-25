using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// The smallest amount. The array is 1, 2, and 3, so the label reads 1.
/// </summary>
internal static class Min
{
    internal const string Title = "Min";

    internal const string Note = "amounts is 1, 2, and 3. min reads the smallest number, so the label reads 1.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Lit("amounts")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Min(ForgeDsl.Path("amounts"))).FontSize(22));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/min")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/min", () => ExamplePage.Serve(Title, Note, Dsl, App, WalkData.Document, Body())).WithName("GetExpressionsMin");

    private static ComponentNode Body() => ExpressionView.Line("amounts", ForgeDsl.Min(ForgeDsl.Path("amounts")));
}
