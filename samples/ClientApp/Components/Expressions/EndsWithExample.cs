namespace ClientApp.Components.Expressions;

/// <summary>
/// True when title ends with ne. title is One, so the label reads true.
/// </summary>
internal sealed class EndsWithExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Ends with")
            .Path("/expressions/ends-with")
            .Data(ExpressionData.Document);
    }
}
