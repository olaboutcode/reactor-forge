namespace ClientApp.Components.Expressions;

/// <summary>
/// Adds the literal 1 to the path count. count is the number 4.
/// </summary>
internal sealed class AddExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Add")
            .Path("/expressions/add")
            .Data(ExpressionData.Document);
    }
}
