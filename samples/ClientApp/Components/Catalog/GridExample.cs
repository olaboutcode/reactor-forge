namespace ClientApp.Components.Catalog;

/// <summary>
/// ColumnSpacing and RowSpacing separate the tiles. The children set no cell.
/// </summary>
internal sealed class GridExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Grid")
            .Path("/catalog/grid");
    }
}
