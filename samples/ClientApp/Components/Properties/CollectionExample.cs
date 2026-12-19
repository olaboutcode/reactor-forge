namespace ClientApp.Components.Properties;

/// <summary>
/// Header is the label Rows. Footer is the label End. The items path is rows. The data document sets rows to One, Two, and Three. Each row shows that title.
/// </summary>
internal sealed class CollectionExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Collection")
            .Path("/properties/collection")
            .Data(PropertyData.Document);
    }
}
