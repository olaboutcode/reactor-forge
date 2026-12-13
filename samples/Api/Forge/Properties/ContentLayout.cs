using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// ContentLayout puts the image above the text.
/// </summary>
internal static class ContentLayout
{
    internal const string Version = "properties-content-layout";

    internal const string Title = "Content layout";

    internal const string Note = "ContentLayout puts the image above the text. ImagePosition is Top and the spacing is 8. ImageSource is gallery_mark.jpg.";

    internal const string Dsl = """
        ForgeDsl
            .Button(ForgeDsl.Lit("Save"))
            .ImageSource("http://localhost:5257/images/gallery_mark.jpg")
            .ContentLayout(new ButtonContentLayout(
                ButtonContentLayout.ImagePosition.Top,
                8));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/content-layout");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/content-layout", Handle).WithName("GetPropertiesContentLayout");

    private static IResult Handle(HttpRequest request) => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body(Origin(request)));

    private static string Origin(HttpRequest request) => $"{request.Scheme}://{request.Host}";

    private static ComponentNode Body(string origin)
    {
        return ForgeDsl
            .Button(ForgeDsl.Lit("Save"))
            .ImageSource(origin + "/images/gallery_mark.jpg")
            .ContentLayout(new ButtonContentLayout(ButtonContentLayout.ImagePosition.Top, 8))
            .TextColor(ExampleViews.White)
            .BackgroundColor(ExampleViews.Primary)
            .MinimumHeightRequest(88)
            .CornerRadius(12)
            .HStart();
    }
}
