using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Loads a UI document and renders one screen.
/// The view stores the phase, so the page does not keep a document, a data node, and an error.
/// A new <c>Data</c> value renders the structure already loaded.
/// A new <c>Url</c> cancels the previous load.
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
    Func<VisualNode>? _loading;

    [Prop]
    Func<VisualNode, VisualNode>? _rendered;

    [Prop]
    Func<string, VisualNode>? _failed;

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
        Remember();
        Start();
    }

    /// <summary>Renders again when data or the screen changes, and loads again when the URL changes.</summary>
    protected override void OnPropsChanged()
    {
        var urlChanged = !string.Equals(State.Url, _url, StringComparison.Ordinal);
        var dataChanged = !ReferenceEquals(State.Data, _data);
        var screenChanged = !string.Equals(State.Screen, _screen, StringComparison.Ordinal);
        Remember();
        if (urlChanged)
        {
            State.Structure = null;
            Apply(state => state.Phase = new Loading());
            Start();
            return;
        }

        if ((dataChanged || screenChanged) && State.Structure is { } structure)
        {
            var phase = _service.Render(structure, State.Data ?? new JsonObject(), State.Screen);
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

    private void Remember()
    {
        State.Url = _url;
        State.Data = _data;
        State.Screen = _screen;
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
            var screen = State.Screen;
            var phase = await _service.Load(url, data, screen, source.Token).ConfigureAwait(false);
            if (source.IsCancellationRequested || !ReferenceEquals(State.Load, source))
            {
                return;
            }

            string? structure = phase is Rendered rendered ? rendered.Structure : null;
            if (structure is not null
                && (!ReferenceEquals(State.Data, data) || !string.Equals(State.Screen, screen, StringComparison.Ordinal)))
            {
                phase = _service.Render(structure, State.Data ?? new JsonObject(), State.Screen);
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
