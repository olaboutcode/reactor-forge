namespace ClientApp.Components.CustomComponents;

/// <summary>
/// The app draws each badge from the custom properties on that node. The first value is item.tag and featured is true. The second value is the literal Later.
/// </summary>
internal sealed class BadgeExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Badge")
            .Path("/badge")
            .Data(Catalog.CatalogData.Document);
    }
}
