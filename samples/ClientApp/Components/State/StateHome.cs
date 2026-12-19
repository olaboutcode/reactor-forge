namespace ClientApp.Components.State;

/// <summary>
/// Screen state stores a boolean, a number, and a text value. The three examples are on this page.
/// </summary>
internal sealed class StateHome : Component
{
    public override VisualNode Render()
    {
        return GroupList.Examples(
            "State",
            new BooleanExample(),
            new NumberExample(),
            new PathExample());
    }
}
