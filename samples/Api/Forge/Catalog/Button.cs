using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// ImageSource is gallery_mark.jpg. ContentLayout puts the image on top with spacing 8.
/// </summary>
internal static class Button
{
    internal const string Version = "catalog-button";

    internal const string Title = "Button";

    internal const string Note = "ImageSource is gallery_mark.jpg. ContentLayout puts the image on top with spacing 8.";

    internal const string Dsl = """
        ForgeDsl
            .Button(ForgeDsl.Lit("button"))
            .ImageSource("http://localhost:5257/images/gallery_mark.jpg")
            .ContentLayout(new ButtonContentLayout(ButtonContentLayout.ImagePosition.Top, 8))
            .TextColor("#FFFFFF")
            .BackgroundColor("#512BD4")
            .Margin(24, 8)
            .MinimumHeightRequest(88)
            .CornerRadius(12)
            .HStart()
            .VCenter();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/button");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/button", Handle).WithName("GetCatalogButton");

    private static IResult Handle(HttpRequest request) => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body(Origin(request)));

    private static string Origin(HttpRequest request) => $"{request.Scheme}://{request.Host}";

    private static ComponentNode Body(string origin)
    {
        return ForgeDsl
            .Button(ForgeDsl.Lit("button"))
            .ImageSource(origin + "/images/gallery_mark.jpg")
            .ContentLayout(new ButtonContentLayout(ButtonContentLayout.ImagePosition.Top, 8))
            .TextColor(ExampleViews.White)
            .BackgroundColor(ExampleViews.Primary)
            .Margin(24, 8)
            .MinimumHeightRequest(88)
            .CornerRadius(12)
            .HStart()
            .VCenter();
    }
}
