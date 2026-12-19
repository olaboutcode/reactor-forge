namespace ClientApp.Components.Properties;

/// <summary>
/// IsVisible reads state.shown. Set writes Not of that path.
/// </summary>
internal sealed class IsVisibleExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Is visible")
            .Path("/properties/is-visible")
            .Data(PropertyData.Document);
    }
}
