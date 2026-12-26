namespace ClientApp.Components.Expressions;

/// <summary>
/// Keeps the rows whose kind is article. The collection walks that filter. kind reads the element.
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
