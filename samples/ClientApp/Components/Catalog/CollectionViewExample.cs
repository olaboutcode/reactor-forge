namespace ClientApp.Components.Catalog;

/// <summary>
/// Items are rows. Header is Rows and footer is End. ItemsLayout is a vertical grid with span 2. The data document sets rows to One through Four.
/// </summary>
internal sealed class CollectionViewExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Collection view")
            .Path("/catalog/collection-view")
            .Data(CatalogData.Document);
    }
}
