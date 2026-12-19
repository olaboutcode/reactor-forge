using ReactorForge;

namespace ClientApp.Components.Navigation;

/// <summary>
/// A tap that names a page pushes it. Back pops that page.
/// </summary>
internal sealed class PushExample : ComponentWithProps<PushExample.PushExampleProps>
{
    internal sealed class PushExampleProps
    {
        public string Page { get; set; } = "show";
    }

    public override VisualNode Render()
    {
        var chrome = new ExampleChrome()
            .Title("Push")
            .Path("/navigation/push")
            .Page(Props.Page)
            .OnNavigation(Follow);
        return Showing ? chrome.Section(true) : chrome;
    }

    private bool Showing => string.Equals(Props.Page, "show", StringComparison.Ordinal);

    private void Follow(ForgeNavigation navigation)
    {
        if (navigation is ShowPage shown)
        {
            PageNavigation.Push<PushExample, PushExampleProps>(props => props.Page = shown.Page);
            return;
        }

        if (navigation is GoBack)
        {
            PageNavigation.Pop();
        }
    }
}
