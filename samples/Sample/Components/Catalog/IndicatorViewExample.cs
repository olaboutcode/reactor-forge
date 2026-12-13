namespace Sample.Components.Catalog;

/// <summary>
/// ItemsSource is One, Two, Three, and Four. Each indicator is a box. IndicatorColor is muted and SelectedIndicatorColor is the primary color. A tap selects that box.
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
