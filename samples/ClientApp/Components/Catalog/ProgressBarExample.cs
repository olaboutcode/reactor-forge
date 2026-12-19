namespace ClientApp.Components.Catalog;

/// <summary>
/// Progress is 0.6. ProgressColor is the primary color.
/// </summary>
internal sealed class ProgressBarExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Progress bar")
            .Path("/catalog/progress-bar");
    }
}
