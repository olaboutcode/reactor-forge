namespace ClientApp.Components.Properties;

/// <summary>
/// TextColor on the colored label is the path ink, not a literal. The data document sets ink to the text #512BD4. The line under this sentence is that path.
/// </summary>
internal sealed class TextColorExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Text color")
            .Path("/properties/text-color")
            .Data(PropertyData.Document);
    }
}
