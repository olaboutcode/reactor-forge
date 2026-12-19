namespace ClientApp.Components.Catalog;

/// <summary>
/// Color is the primary color. The box is 120 by 80. CornerRadius is 28, 0, 0, 28.
/// </summary>
internal sealed class BoxViewExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Box view")
            .Path("/catalog/box-view");
    }
}
