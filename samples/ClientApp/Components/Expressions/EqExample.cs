namespace ClientApp.Components.Expressions;

/// <summary>
/// Compares the path title with the literal One. The data document sets title to the text One, so both sides are One.
/// </summary>
internal sealed class EqExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Eq")
            .Path("/expressions/eq")
            .Data(ExpressionData.Document);
    }
}
