namespace ClientApp.Components.Layout;

/// <summary>
/// A grid with several children and no cell places them in two columns.
/// </summary>
internal sealed class NoCellsExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("No cells")
            .Path("/layout/no-cells");
    }
}
