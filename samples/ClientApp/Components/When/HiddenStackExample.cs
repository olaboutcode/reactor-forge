namespace ClientApp.Components.When;

/// <summary>
/// This stack compares the path kind with the literal audio. kind is article, so the stack is hidden. The child has no when, and it is hidden with the stack.
/// </summary>
internal sealed class HiddenStackExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Hidden stack")
            .Path("/when/hidden-stack")
            .Data(WhenData.Document);
    }
}
