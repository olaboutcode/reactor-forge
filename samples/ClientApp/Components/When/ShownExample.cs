namespace ClientApp.Components.When;

/// <summary>
/// This label compares the path kind with the literal article. kind is article, so the when is true.
/// </summary>
internal sealed class ShownExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Shown")
            .Path("/when/shown")
            .Data(WhenData.Document);
    }
}
