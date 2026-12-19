namespace ClientApp.Components.Expressions;

/// <summary>
/// Compares the path count with the path limit. count is the number 4. limit is the number 10.
/// </summary>
internal sealed class LtExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Lt")
            .Path("/expressions/lt")
            .Data(ExpressionData.Document);
    }
}
