namespace ClientApp.Components.Expressions;

/// <summary>
/// Totals amounts. The array is 1, 2, and 3, so the label reads 6.
/// </summary>
internal sealed class SumExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Sum")
            .Path("/expressions/sum")
            .Data(WalkData.Document);
    }
}
