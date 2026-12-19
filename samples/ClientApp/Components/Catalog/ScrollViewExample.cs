namespace ClientApp.Components.Catalog;

/// <summary>
/// The scroll view is 240 tall. The column inside is taller, so the column scrolls.
/// </summary>
internal sealed class ScrollViewExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Scroll view")
            .Path("/catalog/scroll-view");
    }
}
