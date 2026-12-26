namespace ClientApp.Components.Expressions;

/// <summary>
/// delta is -2.5. abs reads 2.5. round reads -3. score is 7. clamp from 0 to 5 reads 5.
/// </summary>
internal sealed class BoundsExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Bounds")
            .Path("/expressions/bounds")
            .Data(BoundsData.Document);
    }
}
