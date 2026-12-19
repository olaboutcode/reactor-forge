using ReactorForge;

namespace ClientApp.Components.Navigation;

/// <summary>
/// A tap that names a page presents it as a sheet. Back dismisses the sheet.
/// </summary>
internal sealed class SheetExample : ComponentWithProps<SheetExample.SheetExampleProps>
{
    internal sealed class SheetExampleProps
    {
        public string Page { get; set; } = "show";
    }

    public override VisualNode Render()
    {
        var chrome = new ExampleChrome()
            .Title("Sheet")
            .Path("/navigation/sheet")
            .Page(Props.Page)
            .OnNavigation(Follow);
        return Showing ? chrome.Section(true) : chrome;
    }

    private bool Showing => string.Equals(Props.Page, "show", StringComparison.Ordinal);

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
            PageNavigation.PushModal<SheetExample, SheetExampleProps>(props => props.Page = page);
            return;
        }

        PageNavigation.Push<SheetExample, SheetExampleProps>(props => props.Page = page);
    }
}
