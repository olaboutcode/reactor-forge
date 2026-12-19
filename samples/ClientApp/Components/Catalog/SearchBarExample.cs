namespace ClientApp.Components.Catalog;

/// <summary>
/// The search text is search. Placeholder is searchBar.
/// </summary>
internal sealed class SearchBarExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Search bar")
            .Path("/catalog/search-bar");
    }
}
