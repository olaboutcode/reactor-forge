namespace ClientApp.Components.Catalog;

/// <summary>
/// The entry text is entry. Placeholder is entry.
/// </summary>
internal sealed class EntryExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Entry")
            .Path("/catalog/entry");
    }
}
