using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// FontSize on the large label is the path size, not a literal. The data document sets size to the number 28. The line under this sentence is that path.
/// </summary>
internal static class FontSize
{
    internal const string Version = "properties-font-size";

    internal const string Title = "Font size";

    internal const string Note = "FontSize on the large label is the path size, not a literal. The data document sets size to the number 28. The line under this sentence is that path.";

    internal const string Dsl = """
        ForgeDsl
            .Label(ForgeDsl.Lit("Drawn at the path size."))
            .FontSize(ForgeDsl.Path("size"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/font-size")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/font-size", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetPropertiesFontSize");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            ExampleViews.Value("size"),
            ForgeDsl
                .Label(ForgeDsl.Lit("Drawn at the path size."))
                .TextColor(ExampleViews.Ink)
                .FontSize(ForgeDsl.Path("size")))
        .Spacing(16);
    }
}
