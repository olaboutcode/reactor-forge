using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for the form document.
/// Submit with only the form name sends every entry id. Completing an entry sends the named field.
/// </summary>
internal sealed class FormsExample : Component
{
    const string Address = ApiAddress.Origin + "/forms";

    // name Ada, city Kigali, note Hello. Each entry id is that key.
    static readonly JsonNode Data = JsonNode.Parse("""
        {
          "name": "Ada",
          "city": "Kigali",
          "note": "Hello"
        }
        """)
        ?? throw new InvalidOperationException("The data document is empty.");

    string? _title;

    string? _notice;

    public override VisualNode Render()
    {
        Forge.Submit(Submitted);
        var heading = string.IsNullOrEmpty(_title) ? "Forms" : _title;
        var page = ContentPage(
                Grid(
                    "auto,*",
                    "*",
                    NavigationBar.BackNavigation(heading).GridRow(0),
                    Body().GridRow(1)))
            .HideNavigationBar();
        return string.IsNullOrEmpty(_title) ? page : page.Title(_title);
    }

    protected override void OnWillUnmount() => Forge.Submit(static (_, _, _, _) => { });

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
            .OnTitle(Accept)
            .Loading(() => Waiting("Loading the document."))
            .Rendered(node => node)
            .Failed(message => Waiting(message));
    }

    private void Submitted(
        string form,
        IReadOnlyDictionary<string, JsonNode?> fields,
        JsonNode? row,
        ScreenState state)
    {
        _ = row;
        _ = state;
        Show("Form " + form + ": " + Describe(fields) + ".");
    }

    private static string Describe(IReadOnlyDictionary<string, JsonNode?> fields)
    {
        if (fields.Count == 0)
        {
            return "no fields";
        }

        var parts = new string[fields.Count];
        var index = 0;
        foreach (var field in fields)
        {
            parts[index] = field.Key + " " + Text(field.Value);
            index++;
        }

        return string.Join(", ", parts);
    }

    private static string Text(JsonNode? value) =>
        value is JsonValue json && json.TryGetValue<string>(out var text) ? text : "";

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
