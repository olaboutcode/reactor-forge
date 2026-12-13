using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Compares the path title with the path other. title is the text One. other is the text Two.
/// </summary>
internal static class Ne
{
    internal const string Version = "expressions-ne";

    internal const string Title = "Ne";

    internal const string Note = "Compares the path title with the path other. title is the text One. other is the text Two.";

    internal const string Dsl = """
        ForgeDsl.Ne(
            ForgeDsl.Path("title"),
            ForgeDsl.Path("other"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/ne")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/ne", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetExpressionsNe");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Ne(ForgeDsl.Path("title"), ForgeDsl.Path("other")),
            ("path title", ForgeDsl.Path("title")), ("path other", ForgeDsl.Path("other")));
    }
}
