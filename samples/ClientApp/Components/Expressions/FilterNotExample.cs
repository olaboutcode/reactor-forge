namespace ClientApp.Components.Expressions;

/// <summary>
/// Keeps a row when posted is false. That is Two. count reads 1. min and max of that score are 10.
/// </summary>
internal sealed class FilterNotExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Filter not")
            .Path("/expressions/filter-not")
            .Data(PredicateData.Document);
    }
}
