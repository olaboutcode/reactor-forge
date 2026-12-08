using ReactorForge;
using ReactorForge.DSL;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for the navigation document.
/// A tap that names a page pushes it, or presents it when the action says sheet.
/// </summary>
sealed class NavigationExample : ComponentWithProps<NavigationExample.NavigationExampleProps>
{
    internal sealed class NavigationExampleProps
    {
        public string Page { get; set; } = "show";
    }

    const string Address = "http://localhost:5257/navigation";

    string? _title;

    public override VisualNode Render()
    {
        var heading = string.IsNullOrEmpty(_title) ? "Navigation" : _title;
        var page = ContentPage(
                Grid(
                    "auto,*",
                    "*",
                    NavigationBar.BackNavigation(heading).GridRow(0),
                    Document().GridRow(1)))
            .HideNavigationBar();
        return string.IsNullOrEmpty(_title) ? page : page.Title(_title);
    }

    private ForgeView Document()
    {
        return new ForgeView()
            .Url(Address)
            .Page(Props.Page)
            .OnNavigation(Follow)
            .OnTitle(Accept)
            .Loading(() => Waiting("Loading the document."))
            .Rendered(node => node)
            .Failed(message => Waiting(message));
    }

    private void Follow(ForgeNavigation navigation)
    {
        if (navigation is ShowPage shown)
        {
            Present(shown.Page, shown.Presentation);
            return;
        }

        if (navigation is GoBack)
        {
            PageNavigation.Pop();
        }
    }

    private static void Present(string page, Presentation? presentation)
    {
        if (presentation is Presentation.Sheet)
        {
            PageNavigation.PushModal<NavigationExample, NavigationExampleProps>(props => props.Page = page);
            return;
        }

        PageNavigation.Push<NavigationExample, NavigationExampleProps>(props => props.Page = page);
    }

    private void Accept(string? title)
    {
        if (string.Equals(
            _title,
            title,
            StringComparison.Ordinal))
        {
            return;
        }

        _title = title;
        Invalidate();
    }

    private static MauiReactor.Label Waiting(string message)
    {
        return Label(message)
            .TextColor(Theme.IsDarkTheme ? Colors.White : Colors.Black)
            .FontSize(14)
            .Margin(24);
    }
}
