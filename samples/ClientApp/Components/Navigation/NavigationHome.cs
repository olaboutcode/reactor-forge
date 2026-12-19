namespace ClientApp.Components.Navigation;

/// <summary>
/// Push and sheet. Both examples are on this page. A tap still opens the arrived page.
/// </summary>
internal sealed class NavigationHome : Component
{
    public override VisualNode Render()
    {
        return GroupList.Examples(
            "Navigation",
            new PushExample(),
            new SheetExample());
    }
}
