namespace ClientApp.Components.Properties;

/// <summary>
/// Prayers is a level 1 heading. Close is a button. Its screen-reader description is the path hint. The data document sets hint to Closes this page.
/// </summary>
internal sealed class HeadingExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Heading")
            .Path("/properties/heading")
            .Data(HeadingData.Document);
    }
}
