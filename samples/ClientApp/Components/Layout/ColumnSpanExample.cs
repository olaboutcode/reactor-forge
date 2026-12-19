namespace ClientApp.Components.Layout;

/// <summary>
/// gridColumn, gridRow, and gridColumnSpan are literals. One child spans both columns.
/// </summary>
internal sealed class ColumnSpanExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Column and span")
            .Path("/layout/column-span");
    }
}
