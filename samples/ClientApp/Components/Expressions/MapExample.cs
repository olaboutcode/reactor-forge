namespace ClientApp.Components.Expressions;

/// <summary>
/// Reads title on each row. The result is the strings One, Two, and Three. lines draws each string.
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
