namespace ClientApp.Components.Commands;

/// <summary>
/// Back pops the page, and dismisses the modal when one is open.
/// </summary>
internal sealed class BackExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Back")
            .Path("/commands/back");
    }
}
