using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Color is the primary color. The box is 120 by 80. CornerRadius is 28, 0, 0, 28.
/// </summary>
internal static class BoxView
{
    internal const string Version = "catalog-box-view";

    internal const string Title = "Box view";

    internal const string Note = "Color is the primary color. The box is 120 by 80. CornerRadius is 28, 0, 0, 28.";

    internal const string Dsl = """
        ForgeDsl
            .BoxView()
            .Color("#512BD4")
            .HeightRequest(80)
            .WidthRequest(120)
            .CornerRadius(28, 0, 0, 28)
            .Visual(VisualMarker.Default)
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/box-view");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/box-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogBoxView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .BoxView()
            .Color(ExampleViews.Primary)
            .HeightRequest(80)
            .WidthRequest(120)
            .CornerRadius(28, 0, 0, 28)
            .Visual(VisualMarker.Default)
            .Margin(24)
            .HStart()
            .VStart();
    }
}
