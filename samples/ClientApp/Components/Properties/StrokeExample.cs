namespace ClientApp.Components.Properties;

/// <summary>
/// StrokeShape is a round rectangle. CornerRadius is 16, 0, 16, 0, so the left corners are round and the right corners are square. StrokeDashArray is 8, 4, so the stroke is a dash of 8 and a gap of 4.
/// </summary>
internal sealed class StrokeExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Stroke")
            .Path("/properties/stroke")
            .Data(PropertyData.Document);
    }
}
