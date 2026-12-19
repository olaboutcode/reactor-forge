namespace ClientApp.Components.Commands;

/// <summary>
/// Set writes ready. The label reads state.ready.
/// </summary>
internal sealed class SetExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Set")
            .Path("/commands/set");
    }
}
