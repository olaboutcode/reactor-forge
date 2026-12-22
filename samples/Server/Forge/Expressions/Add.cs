using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Adds the literal 1 to the path count. count is the number 4.
/// </summary>
internal static class Add
{
    internal const string Title = "Add";

    internal const string Note = "Adds the literal 1 to the path count. count is the number 4.";

    internal const string Dsl = """
        ForgeDsl.Add(
            ForgeDsl.Path("count"),
            ForgeDsl.Lit(1));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/add")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/add", () => ExamplePage.Serve(Title, Note, Dsl, App, ExpressionData.Document, Body())).WithName("GetExpressionsAdd");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Add(ForgeDsl.Path("count"), ForgeDsl.Lit(1)),
            ("path count", ForgeDsl.Path("count")), ("literal 1", ForgeDsl.Lit(1)));
    }
}
