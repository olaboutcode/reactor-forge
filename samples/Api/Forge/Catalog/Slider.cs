using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The slider value is 0.4. MinimumTrackColor is the primary color.
/// </summary>
internal static class Slider
{
    internal const string Version = "catalog-slider";

    internal const string Title = "Slider";

    internal const string Note = "The slider value is 0.4. MinimumTrackColor is the primary color.";

    internal const string Dsl = """
        ForgeDsl
            .Slider(ForgeDsl.Lit(0.4))
            .MinimumTrackColor("#512BD4")
            .Margin(24)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/slider");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/slider", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogSlider");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Slider(ForgeDsl.Lit(0.4))
            .MinimumTrackColor(ExampleViews.Primary)
            .Margin(24)
            .VStart();
    }
}
