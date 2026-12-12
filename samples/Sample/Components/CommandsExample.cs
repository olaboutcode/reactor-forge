using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for the command document.
/// A page <c>Navigate</c> is pushed. A url <c>Navigate</c> is reported here.
/// <c>Back</c> pops. <c>Submit</c> is <see cref="Forge.Submit"/>.
/// <c>Set</c> writes the screen state <see cref="ForgeView"/> keeps, and that view renders again.
/// <c>Popup</c> reports the name. The view does not open it.
/// </summary>
internal sealed class CommandsExample : ComponentWithProps<CommandsExample.CommandsExampleProps>
{
    internal sealed class CommandsExampleProps
    {
        public string Page { get; set; } = "show";
    }

    const string Address = ApiAddress.Origin + "/commands";

    // The submit entry reads this key. Its id is the same key, and Submit names it.
    static readonly JsonNode Data = JsonNode.Parse("""{ "greeting": "" }""")
        ?? throw new InvalidOperationException("The data document is empty.");

    string? _title;

    string? _notice;

    public override VisualNode Render()
    {
        RegisterSubmit();
        var heading = string.IsNullOrEmpty(_title) ? "Commands" : _title;
        var page = ContentPage(
                Grid(
                    "auto,*",
                    "*",
                    NavigationBar.BackNavigation(heading).GridRow(0),
                    Body().GridRow(1)))
            .HideNavigationBar();
        return string.IsNullOrEmpty(_title) ? page : page.Title(_title);
    }

    protected override void OnWillUnmount() => ClearSubmit();

    /// <summary>
    /// <c>Navigate(page)</c> pushes that page. Sheet presents a modal.
    /// </summary>
    private static void OpenPage(ShowPage command)
    {
        if (command.Presentation is Presentation.Sheet)
        {
            PageNavigation.PushModal<CommandsExample, CommandsExampleProps>(props => props.Page = command.Page);
            return;
        }

        PageNavigation.Push<CommandsExample, CommandsExampleProps>(props => props.Page = command.Page);
    }

    /// <summary>
    /// <c>Navigate(url)</c> reports the address. The host does not load it.
    /// </summary>
    private void OpenAddress(OpenUrl command) => Show("Opened " + command.Url);

    /// <summary>
    /// <c>Back</c> pops the page, or the modal when one is open.
    /// </summary>
    private static void Back() => PageNavigation.Pop();

    /// <summary>
    /// <c>Submit</c> receives the form name, the named fields, the row, and the screen state.
    /// </summary>
    private void Submitted(
        string form,
        IReadOnlyDictionary<string, JsonNode?> fields,
        JsonNode? row,
        ScreenState state)
    {
        _ = row;
        _ = state;
        var text = Field(fields, "greeting");
        Show(string.IsNullOrEmpty(text) ? $"Form {form} submitted." : $"Submitted {text}.");
    }

    /// <summary>
    /// <c>Navigate</c> and <c>Back</c> arrive here. <c>Set</c> writes screen state during render.
    /// </summary>
    private void OnCommand(ForgeNavigation navigation)
    {
        switch (navigation)
        {
            case ShowPage page:
                OpenPage(page);
                return;
            case OpenUrl url:
                OpenAddress(url);
                return;
            case GoBack:
                Back();
                return;
        }
    }

    /// <summary>
    /// <c>Popup</c> reports the name. The view does not open it.
    /// </summary>
    private void OnPopup(ForgeIntent intent)
    {
        if (intent is ShowPopup popup)
        {
            Show("Popup " + popup.Name + ".");
        }
    }

    private void RegisterSubmit()
    {
        if (IsSubmitPage())
        {
            Forge.Submit(Submitted);
        }
    }

    private void ClearSubmit()
    {
        if (IsSubmitPage())
        {
            Forge.Submit(static (_, _, _, _) => { });
        }
    }

    private bool IsSubmitPage() => string.Equals(Props.Page, "submit", StringComparison.Ordinal);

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
            .Page(Props.Page)
            .OnNavigation(OnCommand)
            .OnIntent(OnPopup)
            .OnTitle(Accept)
            .Loading(() => Waiting("Loading the document."))
            .Rendered(node => node)
            .Failed(message => Waiting(message));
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

    private static string Field(IReadOnlyDictionary<string, JsonNode?> fields, string name)
    {
        return fields.TryGetValue(name, out var value)
            && value is JsonValue json
            && json.TryGetValue<string>(out var text)
            ? text
            : "";
    }

    private static MauiReactor.Label Waiting(string message)
    {
        return Label(message)
            .TextColor(Theme.IsDarkTheme ? Colors.White : Colors.Black)
            .FontSize(14)
            .Margin(24);
    }
}
