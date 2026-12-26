namespace ClientApp.Components.Helpers;

/// <summary>
/// Tabs writes a button for each value and a state switch on state.section.
/// </summary>
internal sealed class TabsExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Tabs")
            .Path("/helpers/tabs")
            .Section(true);
    }
}
