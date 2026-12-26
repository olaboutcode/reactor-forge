namespace ClientApp.Components.When;

/// <summary>
/// State switches on state.mode. The page starts at one.
/// </summary>
internal sealed class PageSwitchExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Page switch")
            .Path("/when/page-switch");
    }
}
