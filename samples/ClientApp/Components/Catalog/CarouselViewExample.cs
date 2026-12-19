namespace ClientApp.Components.Catalog;

/// <summary>
/// Items are rows. The carousel is 88 tall. The data document sets rows to One through Four.
/// </summary>
internal sealed class CarouselViewExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Carousel view")
            .Path("/catalog/carousel-view")
            .Data(CatalogData.Document);
    }
}
