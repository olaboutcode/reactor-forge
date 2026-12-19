namespace ClientApp.Components.Properties;

/// <summary>
/// CornerRadius on the box is 28, 0, 0, 28. Those numbers are top left, top right, bottom left, and bottom right. The top left corner and the bottom right corner are round. The other two corners are square. Visual is Default.
/// </summary>
internal sealed class CornerRadiusExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Corner radius")
            .Path("/properties/corner-radius")
            .Data(PropertyData.Document);
    }
}
