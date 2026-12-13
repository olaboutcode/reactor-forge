namespace Sample.Components.Properties;

/// <summary>
/// ItemsSource is One, Two, Three, and Four. Each indicator is a box. IndicatorColor is muted and SelectedIndicatorColor is the primary color. A tap selects that box.
/// </summary>
internal sealed class IndicatorExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Indicator")
            .Path("/properties/indicator")
            .Data(PropertyData.Document);
    }
}
