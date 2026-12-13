using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Compares the path count with the path limit. count is the number 4. limit is the number 10.
/// </summary>
internal static class Lt
{
    internal const string Version = "expressions-lt";

    internal const string Title = "Lt";

    internal const string Note = "Compares the path count with the path limit. count is the number 4. limit is the number 10.";

    internal const string Dsl = """
        ForgeDsl.Lt(
            ForgeDsl.Path("count"),
            ForgeDsl.Path("limit"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/lt")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/lt", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetExpressionsLt");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Lt(ForgeDsl.Path("count"), ForgeDsl.Path("limit")),
            ("path count", ForgeDsl.Path("count")), ("path limit", ForgeDsl.Path("limit")));
    }
}
