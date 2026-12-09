using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for the template document.
/// Define stores line and row. Use places row for each item. A template named label is not used.
/// </summary>
internal sealed class TemplatesExample : Component
{
    const string Address = ApiAddress.Origin + "/templates";

    // title on the page is One. Each row has its own title and note.
    static readonly JsonNode Data = JsonNode.Parse("""
        {
          "title": "One",
          "rows": [
            { "title": "Alpha", "note": "From the row template" },
            { "title": "Beta", "note": "Same template" }
          ]
        }
        """)
        ?? throw new InvalidOperationException("The data document is empty.");

    string? _title;

    public override VisualNode Render()
    {
        var heading = string.IsNullOrEmpty(_title) ? "Templates" : _title;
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
            .Data(Data)
            .OnTitle(Accept)
            .Loading(() => Waiting("Loading the document."))
            .Rendered(node => node)
            .Failed(message => Waiting(message));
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
