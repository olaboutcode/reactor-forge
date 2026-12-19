namespace ClientApp.Components.Expressions;

/// <summary>
/// Joins the path left, a literal space, and the path right. left is the text Good. right is the text morning. The space line looks empty.
/// </summary>
internal sealed class ConcatExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Concat")
            .Path("/expressions/concat")
            .Data(ExpressionData.Document);
    }
}
