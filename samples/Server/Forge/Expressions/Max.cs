using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// The largest amount. The array is 1, 2, and 3, so the label reads 3.
/// </summary>
internal static class Max
{
    internal const string Title = "Max";

    internal const string Note = "amounts is 1, 2, and 3. max reads the largest number, so the label reads 3.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Lit("amounts")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Max(ForgeDsl.Path("amounts"))).FontSize(22));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/max")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/max", () => ExamplePage.Serve(Title, Note, Dsl, App, WalkData.Document, Body())).WithName("GetExpressionsMax");

    private static ComponentNode Body() => ExpressionView.Line("amounts", ForgeDsl.Max(ForgeDsl.Path("amounts")));
}
