namespace ClientApp.Components.Expressions;

/// <summary>
/// Multiplies the path count by the literal 2. count is the number 4.
/// </summary>
internal sealed class MulExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Mul")
            .Path("/expressions/mul")
            .Data(ExpressionData.Document);
    }
}
