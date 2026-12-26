namespace ClientApp.Components.Helpers;

/// <summary>
/// Tabs, a disclosure, and a form. The three examples are on this page.
/// </summary>
internal sealed class HelpersHome : Component
{
    public override VisualNode Render()
    {
        return GroupList.Examples(
            "Helpers",
            new TabsExample(),
            new ExpandableExample(),
            new FormExample());
    }
}
