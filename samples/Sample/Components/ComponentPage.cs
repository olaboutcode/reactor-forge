using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for one primitive.
/// The host page owns the frame. A document page supplies the title.
/// </summary>
internal sealed class ComponentPage : ComponentWithProps<ComponentPage.ComponentPageProps>
{
    internal sealed class ComponentPageProps
    {
        public string Name { get; set; } = "";
    }

    const string DataJson = """
        {
          "item": { "tag": "New", "caption": "Hello" },
          "choices": [ "One", "Two", "Three", "Four" ],
          "rows": [ { "title": "One" }, { "title": "Two" }, { "title": "Three" }, { "title": "Four" } ]
        }
        """;

    static readonly JsonNode Data = JsonNode.Parse(DataJson)
        ?? throw new InvalidOperationException("The data document is empty.");

    string? _title;

    public override VisualNode Render()
    {
        var name = Props.Name;
        var page = ContentPage(
                Grid(
                    "auto,*",
                    "*",
                    NavigationBar.BackNavigation(name).GridRow(0),
                    ScrollView(Document())
                        .VerticalScrollBarVisibility(ScrollBarVisibility.Never)
                        .VFill()
                        .GridRow(1)))
            .HideNavigationBar();
        return string.IsNullOrEmpty(_title) ? page : page.Title(_title);
    }

    private ForgeView Document()
    {
        return new ForgeView()
            .Url(ApiAddress.Origin + "/components/" + Props.Name)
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
