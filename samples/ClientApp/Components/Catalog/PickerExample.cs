namespace ClientApp.Components.Catalog;

/// <summary>
/// Items are choices. ItemDisplayBinding is a dot, so each item is text. The value is One. The data document sets choices to One through Four.
/// </summary>
internal sealed class PickerExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Picker")
            .Path("/catalog/picker")
            .Data(CatalogData.Document);
    }
}
