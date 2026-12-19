namespace ClientApp.Components.Catalog;

/// <summary>
/// The horizontal scroll view is 120 tall. Scroll across the tiles.
/// </summary>
internal sealed class HScrollViewExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Horizontal scroll")
            .Path("/catalog/h-scroll-view");
    }
}
