namespace ClientApp.Components.Catalog;

/// <summary>
/// IndicatorTemplate is a box. Count is 4, so the view draws four boxes. CornerRadius on each box is 8, 0, 8, 0, so the left corners are round and the right corners are square. On iOS the view does not show. That is a MAUI issue. Open indicator under Custom.
/// </summary>
internal sealed class IndicatorViewExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Indicator view")
            .Path("/catalog/indicator-view");
    }
}
