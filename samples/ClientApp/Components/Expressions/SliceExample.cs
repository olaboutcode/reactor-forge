namespace ClientApp.Components.Expressions;

/// <summary>
/// first of amounts is 1. last is 3. indexOf 2 is 1. slice of rows from 1 draws Two and Three.
/// </summary>
internal sealed class SliceExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Slice")
            .Path("/expressions/slice")
            .Data(WalkData.Document);
    }
}
