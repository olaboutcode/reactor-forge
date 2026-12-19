namespace ClientApp.Components.State;

/// <summary>
/// State stores count as the number 1. Set adds the literal 1.
/// </summary>
internal sealed class NumberExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Number")
            .Path("/state/number")
            .Section(true);
    }
}
