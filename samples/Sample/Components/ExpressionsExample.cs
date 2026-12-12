using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for the expression document.
/// Each label is one opcode. The data document holds the paths those opcodes read.
/// </summary>
internal sealed class ExpressionsExample : Component
{
    const string Address = ApiAddress.Origin + "/expressions";

    // title One, other Two, count 4, limit 10, ready true, left Good, right morning. note is absent.
    static readonly JsonNode Data = JsonNode.Parse("""
        {
          "title": "One",
          "other": "Two",
          "count": 4,
          "limit": 10,
          "ready": true,
          "left": "Good",
          "right": "morning"
        }
        """)
        ?? throw new InvalidOperationException("The data document is empty.");

    string? _title;

    public override VisualNode Render()
    {
        var heading = string.IsNullOrEmpty(_title) ? "Expressions" : _title;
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
