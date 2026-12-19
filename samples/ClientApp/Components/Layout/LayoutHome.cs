namespace ClientApp.Components.Layout;

/// <summary>
/// Cells, span, and absolute flags. Each row opens that example.
/// </summary>
internal sealed class LayoutHome : Component
{
    public override VisualNode Render()
    {
        var ink = GroupList.Text();
        return GroupList.Page(
            "Layout",
            GroupList.List(
                GroupList.Row("No cells", () => PageNavigation.Push<NoCellsExample>(), ink),
                GroupList.Row("Column and span", () => PageNavigation.Push<ColumnSpanExample>(), ink),
                GroupList.Row("Row span", () => PageNavigation.Push<RowSpanExample>(), ink),
                GroupList.Row("Absolute flags", () => PageNavigation.Push<FlagsExample>(), ink)));
    }
}
