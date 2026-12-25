namespace ClientApp.Components.Expressions;

/// <summary>
/// True when title starts with On. title is One, so the label reads true.
/// </summary>
internal sealed class StartsWithExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Starts with")
            .Path("/expressions/starts-with")
            .Data(ExpressionData.Document);
    }
}
