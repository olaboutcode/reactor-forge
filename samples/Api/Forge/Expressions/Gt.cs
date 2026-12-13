using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Compares the path count with the literal 2. count is the number 4.
/// </summary>
internal static class Gt
{
    internal const string Version = "expressions-gt";

    internal const string Title = "Gt";

    internal const string Note = "Compares the path count with the literal 2. count is the number 4.";

    internal const string Dsl = """
        ForgeDsl.Gt(
            ForgeDsl.Path("count"),
            ForgeDsl.Lit(2));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/gt")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/gt", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetExpressionsGt");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Gt(ForgeDsl.Path("count"), ForgeDsl.Lit(2)),
            ("path count", ForgeDsl.Path("count")), ("literal 2", ForgeDsl.Lit(2)));
    }
}
