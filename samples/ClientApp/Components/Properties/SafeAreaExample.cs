namespace ClientApp.Components.Properties;

/// <summary>
/// SafeAreaEdges sets each edge. Left is None. Top is Container. Right is SoftInput combined with Container. Bottom is All.
/// </summary>
internal sealed class SafeAreaExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Safe area")
            .Path("/properties/safe-area")
            .Data(PropertyData.Document);
    }
}
