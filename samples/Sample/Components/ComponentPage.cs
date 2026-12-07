using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for one primitive.
/// A <c>page</c> document is already a content page, so that name is not wrapped again.
/// </summary>
sealed class ComponentPage : ComponentWithProps<ComponentPageProps>
{
    const string DataJson = """
        { "rows": [ { "title": "One" }, { "title": "Two" }, { "title": "Three" }, { "title": "Four" } ] }
        """;

    static readonly JsonNode Data = JsonNode.Parse(DataJson) ?? throw new InvalidOperationException("The data document is empty.");

    public override VisualNode Render()
    {
        var name = Props.Name;
        var view = Document(name);
        return IsPage(name)
            ? view
            : ContentPage(
                    Grid(
                        "auto,*",
                        "*",
                        NavigationBar.BackNavigation(name).GridRow(0),
                        view.GridRow(1)))
                .HideNavigationBar();
    }

    private static ForgeView Document(string name)
    {
        return new ForgeView()
            .Url("http://localhost:5257/components/" + name)
            .Data(Data)
            .Loading(() => Waiting(name, "Loading the document."))
            .Rendered(node => node)
            .Failed(message => Waiting(name, message));
    }

    private static VisualNode Waiting(string name, string message)
    {
        var label = Label(message).Margin(Spacing.Large);
        return IsPage(name)
            ? ContentPage(name, label)
            : label;
    }

    private static bool IsPage(string name) => string.Equals(name, "page", StringComparison.Ordinal);
}
