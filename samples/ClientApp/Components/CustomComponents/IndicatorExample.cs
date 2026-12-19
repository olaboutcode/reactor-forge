namespace ClientApp.Components.CustomComponents;

/// <summary>
/// The app registers indicator. The value is models, and the data document supplies the four slides. A dot or a swipe selects that slide.
/// </summary>
internal sealed class IndicatorExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Indicator")
            .Path("/indicator")
            .Data(IndicatorData.Document);
    }
}
