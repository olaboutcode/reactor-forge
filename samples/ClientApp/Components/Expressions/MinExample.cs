namespace ClientApp.Components.Expressions;

/// <summary>
/// The smallest amount. The array is 1, 2, and 3, so the label reads 1.
/// </summary>
internal sealed class MinExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Min")
            .Path("/expressions/min")
            .Data(WalkData.Document);
    }
}
