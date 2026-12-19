namespace ClientApp.Components.Catalog;

/// <summary>
/// Stroke is the primary color, 1 thick, with a round rectangle of radius 16 and a dash of 8, 4.
/// </summary>
internal sealed class BorderExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Border")
            .Path("/catalog/border");
    }
}
