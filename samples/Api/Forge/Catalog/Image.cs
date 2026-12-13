using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// ImageSource is gallery_flower.jpg. Aspect is AspectFit. The image is 160 by 160.
/// </summary>
internal static class Image
{
    internal const string Version = "catalog-image";

    internal const string Title = "Image";

    internal const string Note = "ImageSource is gallery_flower.jpg. Aspect is AspectFit. The image is 160 by 160.";

    internal const string Dsl = """
        ForgeDsl
            .Image(ForgeDsl.Lit("http://localhost:5257/images/gallery_flower.jpg"))
            .Aspect(Aspect.AspectFit)
            .HeightRequest(160)
            .WidthRequest(160)
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/image");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/image", Handle).WithName("GetCatalogImage");

    private static IResult Handle(HttpRequest request) => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body(Origin(request)));

    private static string Origin(HttpRequest request) => $"{request.Scheme}://{request.Host}";

    private static ComponentNode Body(string origin)
    {
        return ForgeDsl
            .Image(ForgeDsl.Lit(origin + "/images/gallery_flower.jpg"))
            .Aspect(Aspect.AspectFit)
            .HeightRequest(160)
            .WidthRequest(160)
            .Margin(24)
            .HStart()
            .VStart();
    }
}
