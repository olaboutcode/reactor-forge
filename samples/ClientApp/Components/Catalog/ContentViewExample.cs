namespace ClientApp.Components.Catalog;

/// <summary>
/// ContentView hosts one child.
/// </summary>
internal sealed class ContentViewExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Content view")
            .Path("/catalog/content-view");
    }
}
