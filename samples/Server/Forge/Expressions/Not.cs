using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Flips the path ready. ready is the boolean true.
/// </summary>
internal static class Not
{
    internal const string Title = "Not";

    internal const string Note = "Flips the path ready. ready is the boolean true.";

    internal const string Dsl = """
        ForgeDsl.Not(
            ForgeDsl.Path("ready"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/not")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/not", () => ExamplePage.Serve(Title, Note, Dsl, App, ExpressionData.Document, Body())).WithName("GetExpressionsNot");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Not(ForgeDsl.Path("ready")),
            ("path ready", ForgeDsl.Path("ready")));
    }
}
