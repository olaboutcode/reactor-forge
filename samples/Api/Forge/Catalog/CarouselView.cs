using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Items are rows. The carousel is 88 tall. The data document sets rows to One through Four.
/// </summary>
internal static class CarouselView
{
    internal const string Version = "catalog-carousel-view";

    internal const string Title = "Carousel view";

    internal const string Note = "Items are rows. The carousel is 88 tall. The data document sets rows to One through Four.";

    internal const string Dsl = """
        ForgeDsl
            .CarouselView(
                "rows",
                ForgeDsl
                    .HStack(
                        ForgeDsl
                            .BoxView()
                            .Color("#512BD4")
                            .HeightRequest(40)
                            .WidthRequest(40)
                            .CornerRadius(8),
                        ForgeDsl
                            .Label("title")
                            .TextColor("#1C1C1E")
                            .FontSize(16)
                            .VerticalOptions(LayoutOptions.Center))
                    .Spacing(12)
                    .Padding(16)
                    .BackgroundColor("#F7F5F2"))
            .HeightRequest(88)
            .BackgroundColor("#F7F5F2")
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/carousel-view")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/carousel-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogCarouselView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .CarouselView("rows", CatalogViews.Row())
            .HeightRequest(88)
            .BackgroundColor(ExampleViews.Paper)
            .VStart();
    }
}
