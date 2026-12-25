namespace ClientApp.Components.Expressions;

/// <summary>
/// Keeps audio, or a score above 30. That is One and Two. count reads 2. min of those scores is 10. max is 40.
/// </summary>
internal sealed class FilterOrExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Filter or")
            .Path("/expressions/filter-or")
            .Data(PredicateData.Document);
    }
}
