namespace ClientApp.Components.Layout;

/// <summary>
/// The first child spans both rows. The other two sit in the second column.
/// </summary>
internal sealed class RowSpanExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Row span")
            .Path("/layout/row-span");
    }
}
