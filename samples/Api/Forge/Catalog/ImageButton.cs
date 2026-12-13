using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// ImageSource is gallery_disc.jpg. Aspect is AspectFit. The button is 88 by 88.
/// </summary>
internal static class ImageButton
{
    internal const string Version = "catalog-image-button";

    internal const string Title = "Image button";

    internal const string Note = "ImageSource is gallery_disc.jpg. Aspect is AspectFit. The button is 88 by 88.";

    internal const string Dsl = """
        ForgeDsl
            .ImageButton(ForgeDsl.Lit("http://localhost:5257/images/gallery_disc.jpg"))
            .Aspect(Aspect.AspectFit)
            .HeightRequest(88)
            .WidthRequest(88)
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/image-button");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/image-button", Handle).WithName("GetCatalogImageButton");

    private static IResult Handle(HttpRequest request) => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body(Origin(request)));

    private static string Origin(HttpRequest request) => $"{request.Scheme}://{request.Host}";

    private static ComponentNode Body(string origin)
    {
        return ForgeDsl
            .ImageButton(ForgeDsl.Lit(origin + "/images/gallery_disc.jpg"))
            .Aspect(Aspect.AspectFit)
            .HeightRequest(88)
            .WidthRequest(88)
            .Margin(24)
            .HStart()
            .VStart();
    }
}
