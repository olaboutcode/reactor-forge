namespace ClientApp.Components.Properties;

/// <summary>
/// ContentLayout puts the image above the text. ImagePosition is Top and the spacing is 8.
/// </summary>
internal sealed class ContentLayoutExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Content layout")
            .Path("/properties/content-layout")
            .Data(PropertyData.Document);
    }
}
