namespace ClientApp.Components.Properties;

/// <summary>
/// Each box is 88 by 64. The first clip is an ellipse. Center is 44, 32. RadiusX is 44 and RadiusY is 32. The second clip is a round rectangle. Rect is 0, 0, 88, 64 and CornerRadius is 28, 0, 28, 0. The third clip is a rectangle. Rect is 16, 12, 56, 40, so the painted area sits inside the box.
/// </summary>
internal sealed class ClipExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Clip")
            .Path("/properties/clip")
            .Data(PropertyData.Document);
    }
}
