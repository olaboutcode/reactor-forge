namespace ClientApp.Components.Expressions;

/// <summary>
/// An entry writes state.query. filter keeps the rows whose title contains that text.
/// </summary>
internal sealed class SearchExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Search")
            .Path("/expressions/search")
            .Data(WalkData.Document);
    }
}
