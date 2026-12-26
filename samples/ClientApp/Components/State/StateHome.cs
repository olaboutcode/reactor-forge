namespace ClientApp.Components.State;

/// <summary>
/// Screen state stores a boolean, a number, a text value, and a typed counter. The four examples are on this page.
/// </summary>
internal sealed class StateHome : Component
{
    public override VisualNode Render()
    {
        return GroupList.Examples(
            "State",
            new BooleanExample(),
            new NumberExample(),
            new PathExample(),
            new CounterExample());
    }
}
