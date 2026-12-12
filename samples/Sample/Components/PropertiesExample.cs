using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for the property document.
/// FontSize and TextColor read paths in this data. IsVisible reads the screen state ForgeView keeps.
/// Cities, rows, and none feed the picker, the collections, and the empty collection.
/// </summary>
internal sealed class PropertiesExample : Component
{
    const string Address = ApiAddress.Origin + "/properties";

    // size is 28. ink is #512BD4. shown starts on the page state, not in this document.
    // cities are Kigali, Paris, and Nairobi. rows are One, Two, and Three. none is empty.
    static readonly JsonNode Data = JsonNode.Parse("""
        {
          "size": 28,
          "ink": "#512BD4",
          "cities": [ "Kigali", "Paris", "Nairobi" ],
          "rows": [ { "title": "One" }, { "title": "Two" }, { "title": "Three" } ],
          "none": []
        }
        """)
        ?? throw new InvalidOperationException("The data document is empty.");

    string? _title;

    public override VisualNode Render()
    {
        var heading = string.IsNullOrEmpty(_title) ? "Properties" : _title;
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
