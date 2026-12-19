namespace ClientApp.Components.Expressions;

/// <summary>
/// True when either side is true. The path ready is the boolean true. The other side compares the path title with the literal Two. title is the text One, so that comparison is false.
/// </summary>
internal sealed class OrExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Or")
            .Path("/expressions/or")
            .Data(ExpressionData.Document);
    }
}
