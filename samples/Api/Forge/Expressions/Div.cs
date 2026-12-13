using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Divides the path limit by the path count. limit is the number 10. count is the number 4.
/// </summary>
internal static class Div
{
    internal const string Version = "expressions-div";

    internal const string Title = "Div";

    internal const string Note = "Divides the path limit by the path count. limit is the number 10. count is the number 4.";

    internal const string Dsl = """
        ForgeDsl.Div(
            ForgeDsl.Path("limit"),
            ForgeDsl.Path("count"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/div")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/div", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetExpressionsDiv");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Div(ForgeDsl.Path("limit"), ForgeDsl.Path("count")),
            ("path limit", ForgeDsl.Path("limit")), ("path count", ForgeDsl.Path("count")));
    }
}
