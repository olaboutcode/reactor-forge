using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components;

/// <summary>
/// The shell around one example document. The back bar shows the document title.
/// A notice, when the example sets one, sits above the document.
/// <c>Section</c> drops the back bar so several examples can share one page.
/// </summary>
internal sealed partial class ExampleChrome : Component
{
    [Prop]
    private string _title = "";

    [Prop]
    private string _path = "";

    [Prop]
    private JsonNode? _data;

    [Prop]
    private string? _page;

    [Prop]
    private Action<ForgeNavigation>? _onNavigation;

    [Prop]
    private Action<ForgeIntent>? _onIntent;

    [Prop]
    private string? _notice;

    [Prop]
    private string _loading = "Loading the document.";

    [Prop]
    private bool _section;

    private Func<CancellationToken, Task<JsonNode?>>? _load;

    private string? _applied;

    /// <summary>
    /// Loads the data document when the view is shown. The view stays on Loading until the callback returns.
    /// </summary>
    public ExampleChrome Load(Func<CancellationToken, Task<JsonNode?>> load)
    {
        ArgumentNullException.ThrowIfNull(load);
        _load = load;
        return this;
    }

    public override VisualNode Render() => _section ? Section() : Chrome();

    private MauiReactor.ContentPage Chrome()
    {
        var applied = _applied;
        var heading = string.IsNullOrEmpty(applied) ? _title : applied;
        var page = ContentPage(
                Grid(
                    "auto,*",
                    "*",
                    NavigationBar.BackNavigation(heading).GridRow(0),
                    ScrollView(Body())
                        .VerticalScrollBarVisibility(ScrollBarVisibility.Never)
                        .VFill()
                        .GridRow(1)))
            .HideNavigationBar();
        return string.IsNullOrEmpty(applied) ? page : page.Title(applied);
    }

    private MauiReactor.VStack Section()
    {
        return VStack(
                Label(_title)
                    .FontSize(22)
                    .TextColor(Theme.IsDarkTheme ? Colors.White : Colors.Black)
                    .Margin(24, 28, 24, 0),
                Body())
            .Spacing(4)
            .VStart();
    }

    private VisualNode Body()
    {
        var document = Document();
        return string.IsNullOrEmpty(_notice) ? document : Notice(document);
    }

    private ForgeView Document()
    {
        var view = new ForgeView()
            .Url(ApiAddress.Origin + _path)
            .OnNavigation(Follow)
            .Loading(() => Waiting(_loading))
            .Rendered(node => node)
            .Failed(message => Waiting(message));
        if (!_section)
        {
            view = view.OnTitle(Accept);
        }
        if (_onIntent is not null)
        {
            view = view.OnIntent(_onIntent);
        }

        if (!string.IsNullOrEmpty(_page))
        {
            view = view.Page(_page);
        }

        return _load is not null ? view.Data(_load) : _data is null ? view : view.Data(_data);
    }

    private void Follow(ForgeNavigation navigation)
    {
        if (_onNavigation is not null)
        {
            _onNavigation(navigation);
            return;
        }

        if (navigation is GoBack)
        {
            PageNavigation.Pop();
        }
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
            _applied,
            title,
            StringComparison.Ordinal))
        {
            return;
        }

        _applied = title;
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
