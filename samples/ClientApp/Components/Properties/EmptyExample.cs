namespace ClientApp.Components.Properties;

/// <summary>
/// The items path is none. The data document sets none to an empty array. EmptyView is the label None, so that label is what the collection shows.
/// </summary>
internal sealed class EmptyExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Empty")
            .Path("/properties/empty")
            .Data(PropertyData.Document);
    }
}
