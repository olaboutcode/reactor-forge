namespace ClientApp.Components.Expressions;

/// <summary>
/// True when title contains n. title is One, so the label reads true.
/// </summary>
internal sealed class ContainsExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Contains")
            .Path("/expressions/contains")
            .Data(ExpressionData.Document);
    }
}
