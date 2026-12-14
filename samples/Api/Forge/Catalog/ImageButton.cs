using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// ImageSource is gallery_disc.jpg. Aspect is AspectFill. CornerRadius is 44. The button is 88 by 88. A tap writes Clicked. The label reads state.pressed.
/// </summary>
internal static class ImageButton
{
    internal const string Version = "catalog-image-button";

    internal const string Title = "Image button";

    internal const string Note = "ImageSource is gallery_disc.jpg. Aspect is AspectFill. CornerRadius is 44. The button is 88 by 88. A tap writes Clicked. The label reads state.pressed.";

    internal const string Dsl = """
        ForgeDsl
            .HStack(
                ForgeDsl
                    .ImageButton(ForgeDsl.Lit("http://localhost:5257/images/gallery_disc.jpg"))
                    .Aspect(Aspect.AspectFill)
                    .CornerRadius(44)
                    .HeightRequest(88)
                    .WidthRequest(88)
                    .Margin(24)
                    .HStart()
                    .VStart()
                    .On("tap", ForgeDsl.Set("pressed", ForgeDsl.Lit("Clicked"))),
                ForgeDsl
                    .Label(ForgeDsl.Path("state.pressed"))
                    .FontSize(22)
                    .VCenter())
            .Spacing(12)
            .State("pressed", "Waiting");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/image-button");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/image-button", Handle).WithName("GetCatalogImageButton");

    private static IResult Handle(HttpRequest request)
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
                ForgeDsl.HStack(
                    Control(Origin(request)),
                    ExampleViews.Value("state.pressed").VCenter()
                )
                .Spacing(12)
            )
            .State("pressed", "Waiting");
        return ExamplePage.Show(Version, Title, page);
    }

    private static string Origin(HttpRequest request) => $"{request.Scheme}://{request.Host}";

    private static ComponentNode Control(string origin)
    {
        return ForgeDsl
            .ImageButton(ForgeDsl.Lit(origin + "/images/gallery_disc.jpg"))
            .Aspect(Aspect.AspectFill)
            .CornerRadius(44)
            .HeightRequest(88)
            .WidthRequest(88)
            .Margin(24)
            .HStart()
            .VStart()
            .On("tap", ForgeDsl.Set("pressed", ForgeDsl.Lit("Clicked")));
    }
}
