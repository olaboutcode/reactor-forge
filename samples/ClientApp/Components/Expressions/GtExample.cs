namespace ClientApp.Components.Expressions;

/// <summary>
/// Compares the path count with the literal 2. count is the number 4.
/// </summary>
internal sealed class GtExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Gt")
            .Path("/expressions/gt")
            .Data(ExpressionData.Document);
    }
}
