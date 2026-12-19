namespace ClientApp.Components.Expressions;

/// <summary>
/// Flips the path ready. ready is the boolean true.
/// </summary>
internal sealed class NotExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Not")
            .Path("/expressions/not")
            .Data(ExpressionData.Document);
    }
}
