using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Totals amounts. The array is 1, 2, and 3, so the label reads 6.
/// </summary>
internal static class Sum
{
    internal const string Title = "Sum";

    internal const string Note = "amounts is 1, 2, and 3. sum totals those numbers, so the label reads 6.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Lit("amounts")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Sum(ForgeDsl.Path("amounts"))).FontSize(22));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/sum")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/sum", () => ExamplePage.Serve(Title, Note, Dsl, App, WalkData.Document, Body())).WithName("GetExpressionsSum");

    private static ComponentNode Body() => ExpressionView.Line("amounts", ForgeDsl.Sum(ForgeDsl.Path("amounts")));
}
