using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// ImageSource is phosphor_plus_circle. The text is Add. ContentLayout puts the image on top with spacing 8.
/// </summary>
internal static class Button
{
    internal const string Version = "catalog-button";

    internal const string Title = "Button";

    internal const string Note = "ImageSource is phosphor_plus_circle. The text is Add. ContentLayout puts the image on top with spacing 8.";

    internal const string Dsl = """
        ForgeDsl
            .Button(ForgeDsl.Lit("Add"))
            .ImageSource("phosphor_plus_circle")
            .ContentLayout(new ButtonContentLayout(ButtonContentLayout.ImagePosition.Top, 8))
            .TextColor("#FFFFFF")
            .BackgroundColor("#512BD4")
            .Margin(8)
            .HeightRequest(44)
            .CornerRadius(12)
            .HStart()
            .VCenter();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/button");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/button", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogButton");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Button(ForgeDsl.Lit("Add"))
            .ImageSource("phosphor_plus_circle")
            .ContentLayout(new ButtonContentLayout(ButtonContentLayout.ImagePosition.Top, 8))
            .TextColor(ExampleViews.White)
            .BackgroundColor(ExampleViews.Primary)
            .Margin(8)
            .HeightRequest(44)
            .CornerRadius(12)
            .HStart()
            .VCenter();
    }
}
