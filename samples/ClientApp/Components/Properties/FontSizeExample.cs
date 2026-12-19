namespace ClientApp.Components.Properties;

/// <summary>
/// FontSize on the large label is the path size, not a literal. The data document sets size to the number 28. The line under this sentence is that path.
/// </summary>
internal sealed class FontSizeExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Font size")
            .Path("/properties/font-size")
            .Data(PropertyData.Document);
    }
}
