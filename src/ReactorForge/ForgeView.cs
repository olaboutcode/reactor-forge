using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Loads a UI document and renders one screen.
/// The view stores the phase, so the page does not keep a document, a data node, and an error.
/// A new <c>Data</c> value renders the structure already loaded.
/// A new <c>Url</c> cancels the previous load.
/// A url tap loads that document when <c>OnNavigate</c> is omitted, and the row becomes its data.
/// <c>OnNavigate</c> receives the resolved url and the row. <c>Back</c> follows the same owner.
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
    string? _screen;

    [Prop]
    System.Action<string, JsonNode?>? _onNavigate;

    [Prop]
    Func<VisualNode>? _loading;

    [Prop]
    Func<VisualNode, VisualNode>? _rendered;

    [Prop]
    Func<string, VisualNode>? _failed;

    string? _propUrl;

    JsonNode? _propData;

    string? _propScreen;

    System.Action<string, JsonNode?>? _propNavigate;

    /// <summary>Shows the loading, rendered, or failed view for the current phase.</summary>
    public override VisualNode Render()
    {
        return State.Phase switch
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

    /// <summary>Renders again when data or the screen changes, and loads again when the URL changes.</summary>
    protected override void OnPropsChanged()
    {
        var urlChanged = !string.Equals(_propUrl, _url, StringComparison.Ordinal);
        var dataChanged = !ReferenceEquals(_propData, _data);
        var screenChanged = !string.Equals(_propScreen, _screen, StringComparison.Ordinal);
        var navigateChanged = !ReferenceEquals(_propNavigate, _onNavigate);
        _propUrl = _url;
        _propData = _data;
        _propScreen = _screen;
        _propNavigate = _onNavigate;
        if (urlChanged)
        {
            State.History.Clear();
            State.Url = _url;
            State.Data = _data;
            State.Screen = _screen;
            State.Structure = null;
            Apply(state => state.Phase = new Loading());
            Start();
            return;
        }

        if (State.History.Count == 0)
        {
            if (dataChanged)
            {
                State.Data = _data;
            }

            if (screenChanged)
            {
                State.Screen = _screen;
            }
        }

        var onParentPage = State.History.Count == 0;
        if (State.Structure is { } structure && ((onParentPage && (dataChanged || screenChanged)) || navigateChanged))
        {
            var phase = Show(structure);
            Apply(state => state.Phase = phase);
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
        _propScreen = _screen;
        _propNavigate = _onNavigate;
        State.Url = _url;
        State.Data = _data;
        State.Screen = _screen;
    }

    private System.Action<JsonNode?, ScreenState>? OwnedBack() => _onNavigate is null ? Pop : null;

    private void Open(string url, JsonNode? row)
    {
        if (_onNavigate is { } navigate)
        {
            navigate(url, row);
            return;
        }

        if (!string.IsNullOrWhiteSpace(State.Url))
        {
            State.History.Push(new ForgeViewState.Visit(State.Url, State.Data, State.Screen));
        }

        State.Url = url;
        State.Data = row;
        State.Screen = null;
        State.Structure = null;
        Apply(state => state.Phase = new Loading());
        Start();
    }

    private void Pop(JsonNode? row, ScreenState state)
    {
        _ = row;
        _ = state;
        if (!State.History.TryPop(out var visit))
        {
            throw new InvalidOperationException("No back handler is registered.");
        }

        State.Url = visit.Url;
        State.Data = visit.Data;
        State.Screen = visit.Screen;
        State.Structure = null;
        Apply(state => state.Phase = new Loading());
        Start();
    }

    private ForgePhase Show(string structure) => _service.Render(structure, State.Data ?? new JsonObject(), State.Screen, State.Url, Open, OwnedBack());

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
            var screen = State.Screen;
            var navigate = _onNavigate;
            var phase = await _service.Load(url, data, screen, Open, navigate is null ? Pop : null, source.Token).ConfigureAwait(false);
            if (source.IsCancellationRequested || !ReferenceEquals(State.Load, source))
            {
                return;
            }

            string? structure = phase is Rendered rendered ? rendered.Structure : null;
            var stale = !ReferenceEquals(State.Data, data)
                || !string.Equals(State.Screen, screen, StringComparison.Ordinal)
                || !ReferenceEquals(_onNavigate, navigate);
            if (structure is not null && stale)
            {
                phase = Show(structure);
            }

            Apply(state =>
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

    private static MauiReactor.ContentPage Notice(string message) => ContentPage("Reactor.Forge", Label(message));
}
