namespace ClientApp.Components.Catalog;

/// <summary>
/// The slider value is 0.4. MinimumTrackColor is the primary color.
/// </summary>
internal sealed class SliderExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Slider")
            .Path("/catalog/slider");
    }
}
