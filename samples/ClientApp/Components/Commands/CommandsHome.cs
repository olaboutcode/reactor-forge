namespace ClientApp.Components.Commands;

/// <summary>
/// Navigate, Set, Submit, Popup, Intent, and Back. Each row opens that command.
/// </summary>
internal sealed class CommandsHome : Component
{
    public override VisualNode Render()
    {
        var ink = GroupList.Text();
        return GroupList.Page(
            "Commands",
            GroupList.List(
                GroupList.Row(
                    "Navigate",
                    () => PageNavigation.Push<NavigateExample, NavigateExample.NavigateExampleProps>(props => props.Page = "show"),
                    ink),
                GroupList.Row("Set", () => PageNavigation.Push<SetExample>(), ink),
                GroupList.Row("Submit", () => PageNavigation.Push<SubmitExample>(), ink),
                GroupList.Row("Popup", () => PageNavigation.Push<PopupExample>(), ink),
                GroupList.Row("Intent", () => PageNavigation.Push<IntentExample>(), ink),
                GroupList.Row("Back", () => PageNavigation.Push<BackExample>(), ink)));
    }
}
