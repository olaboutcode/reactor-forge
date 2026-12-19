namespace ClientApp.Components.Expressions;

/// <summary>
/// Reads the path note and uses the literal Fallback when that path is missing. note is not in the data document, so its line is empty.
/// </summary>
internal sealed class CoalesceExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Coalesce")
            .Path("/expressions/coalesce")
            .Data(ExpressionData.Document);
    }
}
