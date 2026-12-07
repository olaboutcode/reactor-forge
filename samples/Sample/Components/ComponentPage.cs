using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for one primitive.
/// The host page owns the frame. A <c>page</c> document supplies the title and the other page properties.
/// </summary>
sealed class ComponentPage : ComponentWithProps<ComponentPageProps>
{
    const string DataJson = """
        { "rows": [ { "title": "One" }, { "title": "Two" }, { "title": "Three" }, { "title": "Four" } ] }
        """;

    static readonly JsonNode Data = JsonNode.Parse(DataJson) ?? throw new InvalidOperationException("The data document is empty.");

    ReactorForge.Style? _page;

    public override VisualNode Render()
    {
        var name = Props.Name;
        var page = ContentPage(
                Grid(
                    "auto,*",
                    "*",
                    NavigationBar.BackNavigation(name).GridRow(0),
                    Document().GridRow(1)))
            .HideNavigationBar();
        return _page is { IsEmpty: false } style ? page.Apply(style) : page;
    }

    private ForgeView Document()
    {
        return new ForgeView()
            .Url("http://localhost:5257/components/" + Props.Name)
            .Data(Data)
            .OnPage(Accept)
            .Loading(() => Waiting("Loading the document."))
            .Rendered(node => node)
            .Failed(message => Waiting(message));
    }

    private void Accept(ReactorForge.Style? style)
    {
        if (ReferenceEquals(_page, style))
        {
            return;
        }

        _page = style;
        Invalidate();
    }

    private static MauiReactor.Label Waiting(string message) => Label(message).Margin(Spacing.Large);
}
