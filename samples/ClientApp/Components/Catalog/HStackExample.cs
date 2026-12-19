namespace ClientApp.Components.Catalog;

/// <summary>
/// Spacing puts each tile in one row.
/// </summary>
internal sealed class HStackExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Horizontal stack")
            .Path("/catalog/h-stack");
    }
}
