namespace ClientApp.Components.Expressions;

/// <summary>
/// Keeps posted articles. count reads 2. The scores are 40 and 25, so min reads 25 and max reads 40.
/// </summary>
internal sealed class FilterAndExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Filter and")
            .Path("/expressions/filter-and")
            .Data(PredicateData.Document);
    }
}
