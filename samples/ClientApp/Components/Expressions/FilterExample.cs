namespace ClientApp.Components.Expressions;

/// <summary>
/// Keeps the rows whose kind is article. The element is the scope, so kind reads that row.
/// </summary>
internal sealed class FilterExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Filter")
            .Path("/expressions/filter")
            .Data(WalkData.Document);
    }
}
