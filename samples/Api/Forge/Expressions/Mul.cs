using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Multiplies the path count by the literal 2. count is the number 4.
/// </summary>
internal static class Mul
{
    internal const string Version = "expressions-mul";

    internal const string Title = "Mul";

    internal const string Note = "Multiplies the path count by the literal 2. count is the number 4.";

    internal const string Dsl = """
        ForgeDsl.Mul(
            ForgeDsl.Path("count"),
            ForgeDsl.Lit(2));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/mul")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/mul", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetExpressionsMul");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Mul(ForgeDsl.Path("count"), ForgeDsl.Lit(2)),
            ("path count", ForgeDsl.Path("count")), ("literal 2", ForgeDsl.Lit(2)));
    }
}
