namespace ClientApp.Components.Expressions;

/// <summary>
/// The largest amount. The array is 1, 2, and 3, so the label reads 3.
/// </summary>
internal sealed class MaxExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Max")
            .Path("/expressions/max")
            .Data(WalkData.Document);
    }
}
