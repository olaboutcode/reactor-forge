namespace ClientApp.Components.State;

/// <summary>
/// State stores count as a number and open as a bool. Toggle flips open, and that change adds 1 to count.
/// </summary>
internal sealed class CounterExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Counter")
            .Path("/state/counter")
            .Section(true);
    }
}
