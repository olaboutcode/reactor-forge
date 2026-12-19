using ReactorForge;

namespace ClientApp.Components.Commands;

/// <summary>
/// Navigate opens a page in this document, or reports a url. Back pops.
/// </summary>
internal sealed class NavigateExample : ComponentWithProps<NavigateExample.NavigateExampleProps>
{
    internal sealed class NavigateExampleProps
    {
        public string Page { get; set; } = "show";
    }

    private string? _notice;

    public override VisualNode Render()
    {
        var title = string.Equals(Props.Page, "arrived", StringComparison.Ordinal) ? "Arrived" : "Navigate";
        return new ExampleChrome()
            .Title(title)
            .Path("/commands/navigate")
            .Page(Props.Page)
            .Notice(_notice)
            .OnNavigation(Follow);
    }

    private void Follow(ForgeNavigation navigation)
    {
        switch (navigation)
        {
            case ShowPage page:
                PageNavigation.Push<NavigateExample, NavigateExampleProps>(props => props.Page = page.Page);
                return;
            case OpenUrl url:
                _notice = "Opened " + url.Url;
                Invalidate();
                return;
            case GoBack:
                PageNavigation.Pop();
                return;
        }
    }
}
