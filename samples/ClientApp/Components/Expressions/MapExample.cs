namespace ClientApp.Components.Expressions;

/// <summary>
/// Reads title on each row. lines draws One, Two, and Three.
/// </summary>
internal sealed class MapExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Map")
            .Path("/expressions/map")
            .Data(WalkData.Document);
    }
}
