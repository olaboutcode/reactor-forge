using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// TextColor on the colored label is the path ink, not a literal. The data document sets ink to the text #512BD4. The line under this sentence is that path.
/// </summary>
internal static class TextColor
{
    internal const string Version = "properties-text-color";

    internal const string Title = "Text color";

    internal const string Note = "TextColor on the colored label is the path ink, not a literal. The data document sets ink to the text #512BD4. The line under this sentence is that path.";

    internal const string Dsl = """
        ForgeDsl
            .Label(ForgeDsl.Lit("Drawn in the path color."))
            .FontSize(22)
            .TextColor(ForgeDsl.Path("ink"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/text-color")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/text-color", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetPropertiesTextColor");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            ExampleViews.Value("ink"),
            ForgeDsl
                .Label(ForgeDsl.Lit("Drawn in the path color."))
                .FontSize(22)
                .TextColor(ForgeDsl.Path("ink")))
        .Spacing(16);
    }
}
