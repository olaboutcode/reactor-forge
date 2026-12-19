namespace ClientApp.Components.Catalog;

/// <summary>
/// The refresh view is 280 tall. A pull does not call an action.
/// </summary>
internal sealed class RefreshViewExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Refresh view")
            .Path("/catalog/refresh-view");
    }
}
