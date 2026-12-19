namespace ClientApp.Components.Expressions;

/// <summary>
/// True only when both sides are true. The path ready is the boolean true. The other side compares the path title with the literal One. title is the text One.
/// </summary>
internal sealed class AndExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("And")
            .Path("/expressions/and")
            .Data(ExpressionData.Document);
    }
}
