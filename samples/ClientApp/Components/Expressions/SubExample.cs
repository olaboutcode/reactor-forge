namespace ClientApp.Components.Expressions;

/// <summary>
/// Subtracts the path count from the path limit. limit is the number 10. count is the number 4.
/// </summary>
internal sealed class SubExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Sub")
            .Path("/expressions/sub")
            .Data(ExpressionData.Document);
    }
}
