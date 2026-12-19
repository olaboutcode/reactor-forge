namespace ClientApp.Components.Catalog;

/// <summary>
/// IsRunning is true. Color is the primary color.
/// </summary>
internal sealed class ActivityIndicatorExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Activity indicator")
            .Path("/catalog/activity-indicator");
    }
}
