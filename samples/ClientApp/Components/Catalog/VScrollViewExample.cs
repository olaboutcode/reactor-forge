namespace ClientApp.Components.Catalog;

/// <summary>
/// The vertical scroll view is 220 tall. Scroll down through the tiles.
/// </summary>
internal sealed class VScrollViewExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Vertical scroll")
            .Path("/catalog/v-scroll-view");
    }
}
