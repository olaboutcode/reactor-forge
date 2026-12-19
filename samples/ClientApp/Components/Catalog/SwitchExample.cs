namespace ClientApp.Components.Catalog;

/// <summary>
/// The switch is on. ThumbColor is white.
/// </summary>
internal sealed class SwitchExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Switch")
            .Path("/catalog/switch");
    }
}
