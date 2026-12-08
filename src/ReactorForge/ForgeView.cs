using System.Text.Json;
using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Loads a UI document and renders one page.
/// The view stores the phase, so the page does not keep a document, a data node, and an error.
/// It keeps the screen state for the current page, and a later render uses that bag.
/// A new <c>Data</c> value renders the structure already loaded.
/// A new <c>Url</c> cancels the previous load.
/// A navigation calls <c>OnNavigation</c>. A popup calls <c>OnIntent</c>, and the view does not open it.
/// The view does not load the next document and does not keep a history.
/// </summary>
public partial class ForgeView : Component<ForgeViewState>
{
    [Inject]
    IForgeService _service = null!;

    [Prop]
    string? _url;

    [Prop]
    JsonNode? _data;

    [Prop]
    string? _page;

    [Prop]
    System.Action<ForgeNavigation>? _onNavigation;

    [Prop]
    System.Action<ForgeIntent>? _onIntent;

    [Prop]
    System.Action<string?>? _onTitle;

    [Prop]
    Func<VisualNode>? _loading;

    [Prop]
    Func<VisualNode, VisualNode>? _rendered;

    [Prop]
    Func<string, VisualNode>? _failed;

    string? _propUrl;

    JsonNode? _propData;

    string? _propPage;

    System.Action<ForgeNavigation>? _propNavigation;

    System.Action<ForgeIntent>? _propIntent;

    /// <summary>Shows the loading, rendered, or failed view for the current phase.</summary>
    public override VisualNode Render()
    {
        var phase = State.Phase is Rendered && State.Structure is { } structure
            ? Show(structure)
            : State.Phase;
        return phase switch
        {
            ReactorForge.Loading => _loading?.Invoke() ?? Notice("Loading the document."),
            ReactorForge.Rendered rendered => _rendered?.Invoke(rendered.Node) ?? rendered.Node,
            ReactorForge.Failed failed => _failed?.Invoke(failed.Message) ?? Notice(failed.Message),
            null => Notice("The render has no phase."),
        };
    }

    /// <summary>Loads <c>Url</c> the first time the view is shown.</summary>
    protected override void OnMounted()
    {
        Accept();
        Start();
    }

    /// <summary>Renders again when data, the page, or a host handler changes, and loads again when the URL changes.</summary>
    protected override void OnPropsChanged()
    {
        var urlChanged = !string.Equals(_propUrl, _url, StringComparison.Ordinal);
        var dataChanged = !ReferenceEquals(_propData, _data);
        var pageChanged = !string.Equals(_propPage, _page, StringComparison.Ordinal);
        var navigationChanged = !ReferenceEquals(_propNavigation, _onNavigation);
        var intentChanged = !ReferenceEquals(_propIntent, _onIntent);
        _propUrl = _url;
        _propData = _data;
        _propPage = _page;
        _propNavigation = _onNavigation;
        _propIntent = _onIntent;
        if (urlChanged)
        {
            State.Url = _url;
            State.Data = _data;
            State.Page = _page;
            State.Structure = null;
            State.Bag = null;
            State.BagPage = null;
            Apply(state => state.Phase = new Loading());
            Start();
            return;
        }

        if (dataChanged)
        {
            State.Data = _data;
        }

        if (pageChanged)
        {
            State.Page = _page;
        }

        if (State.Structure is { } structure && (dataChanged || pageChanged || navigationChanged || intentChanged))
        {
            var phase = Show(structure);
            Commit(phase, state => state.Phase = phase);
        }
    }

    /// <summary>Cancels a load that is still running.</summary>
    protected override void OnWillUnmount()
    {
        var source = State.Load;
        State.Load = null;
        source?.Cancel();
    }

    private void Accept()
    {
        _propUrl = _url;
        _propData = _data;
        _propPage = _page;
        _propNavigation = _onNavigation;
        _propIntent = _onIntent;
        State.Url = _url;
        State.Data = _data;
        State.Page = _page;
    }

    private ForgePhase Show(string structure)
    {
        try
        {
            var document = Forge.Parse(structure);
            var name = Forge.PageName(document, State.Page);
            var bag = BagFor(document, name);
            var node = Forge.Render(
                document,
                name,
                State.Data ?? new JsonObject(),
                bag,
                State.Url,
                _onNavigation,
                _onIntent);
            return node is null
                ? new Failed("The page is empty.")
                : new Rendered(node) { Structure = structure, Title = document.Pages[name].Title };
        }
        catch (JsonException error)
        {
            return new Failed(error.Message);
        }
        catch (FormatException error)
        {
            return new Failed(error.Message);
        }
        catch (InvalidOperationException error)
        {
            return new Failed(error.Message);
        }
    }

    private ScreenState BagFor(ForgeDocument document, string page)
    {
        if (State.Bag is { } bag && string.Equals(State.BagPage, page, StringComparison.Ordinal))
        {
            return bag;
        }

        var created = ScreenState.From(document, page);
        State.Bag = created;
        State.BagPage = page;
        return created;
    }

    private void Start()
    {
        var previous = State.Load;
        var url = State.Url;
        if (string.IsNullOrWhiteSpace(url))
        {
            State.Load = null;
            previous?.Cancel();
            Apply(state => state.Phase = new Failed("A document URL is required."));
            return;
        }

        var source = new CancellationTokenSource();
        State.Load = source;
        previous?.Cancel();
        State.Work = Load(url, source);
    }

    private async Task Load(string url, CancellationTokenSource source)
    {
        try
        {
            var data = State.Data;
            var page = State.Page;
            var navigation = _onNavigation;
            var intent = _onIntent;
            var phase = await _service.Load(url, data, page, navigation, intent, source.Token).ConfigureAwait(false);
            if (source.IsCancellationRequested || !ReferenceEquals(State.Load, source))
            {
                return;
            }

            string? structure = phase is Rendered rendered ? rendered.Structure : null;
            if (structure is not null)
            {
                phase = Show(structure);
            }

            Commit(phase, state =>
            {
                if (structure is not null)
                {
                    state.Structure = structure;
                }

                state.Phase = phase;
            });
        }
        catch (OperationCanceledException) when (source.IsCancellationRequested || !ReferenceEquals(State.Load, source))
        {
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            if (source.IsCancellationRequested || !ReferenceEquals(State.Load, source))
            {
                return;
            }

            Apply(state => state.Phase = new Failed(error.Message));
        }
        finally
        {
            if (!ReferenceEquals(State.Load, source))
            {
                source.Dispose();
            }
        }
    }

    private void Commit(ForgePhase phase, Action<ForgeViewState> write)
    {
        void Finish()
        {
            SetState(write);
            _onTitle?.Invoke(phase is Rendered shown ? shown.Title : null);
        }

        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher != null)
        {
            dispatcher.Dispatch(Finish);
            return;
        }

        Finish();
    }

    private void Apply(Action<ForgeViewState> action)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher != null)
        {
            dispatcher.Dispatch(() => SetState(action));
            return;
        }

        SetState(action);
    }

    private static MauiReactor.Label Notice(string message) => Label(message);
}
