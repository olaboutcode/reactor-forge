namespace ClientApp.Components.When;

/// <summary>
/// When hides a node. Cases and a default pick the row. State switches on a value. Each row opens that example.
/// </summary>
internal sealed class WhenHome : Component
{
    public override VisualNode Render()
    {
        var ink = GroupList.Text();
        return GroupList.Page(
            "When",
            GroupList.List(
                GroupList.Section("Hide"),
                GroupList.Row("Shown", () => PageNavigation.Push<ShownExample>(), ink),
                GroupList.Row("Hidden", () => PageNavigation.Push<HiddenExample>(), ink),
                GroupList.Row("Hidden stack", () => PageNavigation.Push<HiddenStackExample>(), ink),
                GroupList.Section("Rows"),
                GroupList.Row("Matched", () => PageNavigation.Push<MatchedExample>(), ink),
                GroupList.Row("Default", () => PageNavigation.Push<DefaultExample>(), ink),
                GroupList.Section("Switch"),
                GroupList.Row("Page switch", () => PageNavigation.Push<PageSwitchExample>(), ink),
                GroupList.Row("Row switch", () => PageNavigation.Push<RowSwitchExample>(), ink)));
    }
}
