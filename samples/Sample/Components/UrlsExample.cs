using System.Text.Json.Nodes;
using ReactorForge;
using ReactorForge.DSL;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for the url document.
/// A path is read from the tapped row. A relative url is resolved against this document.
/// Sheet names the presentation. The host reports the address and does not load it.
/// </summary>
sealed class UrlsExample : Component
{
    const string Address = "http://localhost:5257/urls";

    // One and Two carry href. The relative literal next is resolved against Address.
    static readonly JsonNode Data = JsonNode.Parse("""
        {
          "rows": [
            { "title": "One", "href": "https://example.com/one" },
            { "title": "Two", "href": "https://example.com/two" }
          ]
        }
        """)
        ?? throw new InvalidOperationException("The data document is empty.");

    string? _title;

    string? _notice;

    public override VisualNode Render()
    {
        var heading = string.IsNullOrEmpty(_title) ? "Urls" : _title;
        var page = ContentPage(
                Grid(
                    "auto,*",
                    "*",
                    NavigationBar.BackNavigation(heading).GridRow(0),
                    Body().GridRow(1)))
            .HideNavigationBar();
        return string.IsNullOrEmpty(_title) ? page : page.Title(_title);
    }

    private VisualNode Body()
    {
        var document = Document();
        return string.IsNullOrEmpty(_notice) ? document : Notice(document);
    }

    private ForgeView Document()
    {
        return new ForgeView()
            .Url(Address)
            .Data(Data)
            .OnNavigation(OnCommand)
            .OnTitle(Accept)
            .Loading(() => Waiting("Loading the document."))
            .Rendered(node => node)
            .Failed(message => Waiting(message));
    }

    private void OnCommand(ForgeNavigation navigation)
    {
        if (navigation is OpenUrl url)
        {
            OpenAddress(url);
        }
    }

    private void OpenAddress(OpenUrl command)
    {
        var presentation = command.Presentation switch
        {
            Presentation.Push => " with push",
            Presentation.Sheet => " as a sheet",
            _ => "",
        };
        Show("Opened " + command.Url + presentation + ".");
    }

    private MauiReactor.VStack Notice(VisualNode document)
    {
        return VStack(
                Label(_notice)
                    .FontSize(16)
                    .TextColor(Theme.IsDarkTheme ? Colors.White : Colors.Black)
                    .Margin(
                        24,
                        24,
                        24,
                        0),
                document)
            .Spacing(8)
            .VStart();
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

    private void Show(string notice)
    {
        _notice = notice;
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
