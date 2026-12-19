namespace ClientApp.Components.Expressions;

/// <summary>
/// Divides the path limit by the path count. limit is the number 10. count is the number 4.
/// </summary>
internal sealed class DivExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Div")
            .Path("/expressions/div")
            .Data(ExpressionData.Document);
    }
}
