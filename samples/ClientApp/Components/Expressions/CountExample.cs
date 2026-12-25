namespace ClientApp.Components.Expressions;

/// <summary>
/// Counts every row, the article rows, and the rows whose kind matches state.query.
/// </summary>
internal sealed class CountExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Count")
            .Path("/expressions/count")
            .Data(WalkData.Document);
    }
}
