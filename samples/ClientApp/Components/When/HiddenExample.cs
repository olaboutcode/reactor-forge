namespace ClientApp.Components.When;

/// <summary>
/// This label compares the path kind with the literal audio. kind is article, so the when is false and the label is not rendered.
/// </summary>
internal sealed class HiddenExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Hidden")
            .Path("/when/hidden")
            .Data(WhenData.Document);
    }
}
