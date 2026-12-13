using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Subtracts the path count from the path limit. limit is the number 10. count is the number 4.
/// </summary>
internal static class Sub
{
    internal const string Version = "expressions-sub";

    internal const string Title = "Sub";

    internal const string Note = "Subtracts the path count from the path limit. limit is the number 10. count is the number 4.";

    internal const string Dsl = """
        ForgeDsl.Sub(
            ForgeDsl.Path("limit"),
            ForgeDsl.Path("count"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/sub")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/sub", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetExpressionsSub");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Sub(ForgeDsl.Path("limit"), ForgeDsl.Path("count")),
            ("path limit", ForgeDsl.Path("limit")), ("path count", ForgeDsl.Path("count")));
    }
}
