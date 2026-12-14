namespace Sample.Components;

/// <summary>
/// The app registers indicator. It draws the four slides and one image dot per slide. A dot or a swipe selects that slide.
/// </summary>
internal sealed class IndicatorExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Indicator")
            .Path("/indicator");
    }
}
