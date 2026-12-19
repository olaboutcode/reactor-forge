namespace ClientApp.Components.Expressions;

/// <summary>
/// Compares the path title with the path other. title is the text One. other is the text Two.
/// </summary>
internal sealed class NeExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Ne")
            .Path("/expressions/ne")
            .Data(ExpressionData.Document);
    }
}
