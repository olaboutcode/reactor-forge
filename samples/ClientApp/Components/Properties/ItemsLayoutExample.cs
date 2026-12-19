namespace ClientApp.Components.Properties;

/// <summary>
/// ItemsLayout is a vertical grid with span 2. The items path is rows. One and Two share the first line. Three is alone on the next line.
/// </summary>
internal sealed class ItemsLayoutExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Items layout")
            .Path("/properties/items-layout")
            .Data(PropertyData.Document);
    }
}
