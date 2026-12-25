using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// True when title starts with On. title is One, so the label reads true.
/// </summary>
internal static class StartsWith
{
    internal const string Title = "Starts with";

    internal const string Note = "True when title starts with On. title is One, so the label reads true. The check is ordinal.";

    internal const string Dsl = """
        ForgeDsl.StartsWith(
            ForgeDsl.Path("title"),
            ForgeDsl.Lit("On"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/starts-with")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/starts-with", () => ExamplePage.Serve(Title, Note, Dsl, App, ExpressionData.Document, Body())).WithName("GetExpressionsStartsWith");

    private static ComponentNode Body() => ExpressionView.Show(
        ForgeDsl.StartsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("On")),
        ("path title", ForgeDsl.Path("title")),
        ("literal On", ForgeDsl.Lit("On")));
}
