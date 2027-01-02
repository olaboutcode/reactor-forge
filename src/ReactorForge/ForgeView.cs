using System.Text.Json;
using System.Text.Json.Nodes;
using MauiReactor;
using ReactorForge.Internals;

namespace ReactorForge;

/// <summary>
/// Loads a UI document and renders one page.
/// The view stores the phase, the lowered document it is showing, and the screen state for the current page.
/// A later render uses that bag. One update builds the tree once.
/// A load, a callback refresh, and a cache paint build that tree on the UI thread.
/// Changing the page builds a new bag. A new version of that page merges the bag and does not run triggers. A new url drops it. Disposing the view drops it.
/// A version change keeps the scroll offset, focus, and carousel index of a node that still has the same id.
/// A new <c>Data</c> value renders the structure already loaded and keeps that page's screen state.
/// A <c>Data</c> callback stays on <see cref="Loading"/> until it completes, then renders with that node.
/// A new <c>DataKey</c>, and a new <c>Url</c>, cancel the one still running.
/// A new delegate with the same key does not cancel and does not reload.
/// A missing key does not reload when the delegate changes.
/// A cancelled callback does not become <see cref="Failed"/>.
/// Any other exception from the callback becomes <see cref="Failed"/>.
/// A later <c>Data</c> node, a new <c>DataKey</c>, and <c>Refresh</c> leave that phase.
/// A callback that returns null renders against an empty object.
/// The view awaits the callback and passes that node to <c>Load</c>.
/// A new <c>Url</c> cancels the previous load.
/// <c>Cache</c> selects the policy for this view. The store and the scope stay on the builder.
/// A navigation calls <c>OnNavigation</c>. A popup and a named intent call <c>OnIntent</c>. The view does not open the popup and does not perform the call.
/// The view does not load the next document and does not keep a history.
/// </summary>
public partial class ForgeView : Component<ForgeViewState>
{
    [Inject]
    IForgeService _service = null!;

    [Prop]
    string? _url;

    ForgeCachePolicy? _cache;

    [Prop]
    JsonNode? _data;

    Func<CancellationToken, Task<JsonNode?>>? _dataLoad;

    JsonNode? _loadMarker;

    string? _dataKey;

    [Prop]
    string? _page;

    [Prop]
    Action<ForgeNavigation>? _onNavigation;

    [Prop]
    Action<ForgeIntent>? _onIntent;

    [Prop]
    Action<string?>? _onTitle;

    [Prop]
    Func<VisualNode>? _loading;

    [Prop]
    Func<VisualNode, VisualNode>? _rendered;

    [Prop]
    Func<string, VisualNode>? _failed;

    /// <summary>
    /// Uses <paramref name="cache"/> for this view. A null policy uses the one from <c>ConfigureCache</c> on <c>UseReactorForge</c>.
    /// The store and the scope stay on the builder.
    /// </summary>
    /// <param name="cache">The policy for this view, or null to use the builder policy.</param>
    public ForgeView Cache(ForgeCachePolicy? cache)
    {
        _cache = cache;
        return this;
    }

    /// <summary>
    /// Loads the data document when the view is shown.
    /// The view stays on <see cref="Loading"/> until the callback completes, then renders with that node.
    /// A new <c>DataKey</c> cancels the one still running.
    /// A new delegate with the same key does not. A missing key does not reload when the delegate changes.
    /// A cancelled callback does not become <see cref="Failed"/>.
    /// Any other exception becomes <see cref="Failed"/>. A later <c>Data</c> node, a new <c>DataKey</c>, and <c>Refresh</c> leave that phase.
    /// A null node renders against an empty object.
    /// A later <c>Data</c> node replaces this callback.
    /// </summary>
    /// <param name="data">Returns the data document.</param>
    public ForgeView Data(Func<CancellationToken, Task<JsonNode?>> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _loadMarker = new JsonObject();
        _data = _loadMarker;
        _dataLoad = data;
        return this;
    }

    /// <summary>
    /// Keys the data callback. The comparison is ordinal.
    /// A new delegate with the same key does not cancel and does not reload. A missing key does not reload when the delegate changes.
    /// A new key cancels the callback still running. On a page that already has a structure, that callback renders the structure already held and does not fetch.
    /// A failed page starts a load instead.
    /// </summary>
    /// <param name="key">The callback key, or null when the callback has no key.</param>
    public ForgeView DataKey(string? key)
    {
        _dataKey = key;
        return this;
    }

    /// <summary>
    /// Cancels the load still running and fetches again.
    /// The rendered tree stays until that load publishes. A failed message stays until that publish. A second failure replaces the message.
    /// </summary>
    public void Refresh() => Start(refresh: false);

    string? _propUrl;

    ForgeCachePolicy? _propCache;

    JsonNode? _propData;

    Func<CancellationToken, Task<JsonNode?>>? _propLoad;

    string? _propDataKey;

    string? _propPage;

    Action<ForgeNavigation>? _propNavigation;

    Action<ForgeIntent>? _propIntent;

    bool Due => State.Drawn != State.Epoch;

    /// <summary>
    /// The next render of this view is a local literal write of the keys that changed.
    /// </summary>
    internal void NoteLiterals(IReadOnlySet<string> keys)
    {
        if (keys.Count == 0)
        {
            return;
        }

        State.PendingReason = ForgeRenderReason.LocalLiteral;
        foreach (var key in keys)
        {
            State.LiteralKeys.Add(key);
        }

        Touch();
    }

    /// <summary>
    /// Shows the loading, rendered, or failed view for the current phase.
    /// One update builds the tree once. A later render with no new input returns that tree.
    /// </summary>
    public override VisualNode Render()
    {
        if (Due && State.Phase is Rendered && State.Structure is { } structure)
        {
            var phase = Show(structure);
            State.Phase = phase;
            _onTitle?.Invoke(phase is Rendered shown ? shown.Title : null);
        }

        var phaseShown = State.Phase;
        return phaseShown switch
        {
            ReactorForge.Loading => _loading?.Invoke() ?? Notice("Loading the document."),
            Rendered rendered => _rendered?.Invoke(rendered.Node) ?? rendered.Node,
            Failed failed => _failed?.Invoke(failed.Message) ?? Notice(failed.Message),
            ForgeLoaded => Notice("The render has no phase."),
            null => Notice("The render has no phase."),
        };
    }

    /// <summary>
    /// Loads <c>Url</c> the first time the view is shown.
    /// </summary>
    protected override void OnMounted()
    {
        Accept();
        Start(refresh: false);
    }

    /// <summary>
    /// Renders again when data, the page, or a host handler changes, and loads again when the URL, the cache policy, or the data key changes.
    /// A new <c>DataKey</c> loads that callback. The same key does not. A loaded page keeps its screen state.
    /// A failed phase does not return early. A corrected data node or a new data key leaves it.
    /// </summary>
    protected override void OnPropsChanged()
    {
        var callback = DataCallback();
        var urlChanged = !string.Equals(_propUrl, _url, StringComparison.Ordinal);
        var cacheChanged = !Equals(_propCache, _cache);
        var callbackChanged = ReloadCallback(callback);
        var dataChanged = callback is null && !ReferenceEquals(_propData, _data);
        var pageChanged = !string.Equals(_propPage, _page, StringComparison.Ordinal);
        var handlersChanged = !ReferenceEquals(_propNavigation, _onNavigation)
            || !ReferenceEquals(_propIntent, _onIntent);
        var failed = State.Phase is Failed;
        Remember(callback);
        if (urlChanged || cacheChanged)
        {
            ResetForLoad(urlChanged, cacheChanged, callback);
            return;
        }

        if (pageChanged)
        {
            State.Page = _page;
            NoteCleared(ForgeClearReason.Page);
        }

        if (callbackChanged)
        {
            if (failed)
            {
                Recover(callback);
                return;
            }

            Follow(callback);
            return;
        }

        if (dataChanged)
        {
            State.Data = _data;
            if (failed)
            {
                Recover(null);
                return;
            }
        }

        if (Busy() || State.Structure is null)
        {
            return;
        }

        if (dataChanged || pageChanged || handlersChanged)
        {
            State.LiteralKeys.Clear();
            State.PendingReason = Reasons(dataChanged, pageChanged, handlersChanged);
            Touch();
        }
    }

    /// <summary>
    /// Copies the previous props onto the view that is taking over.
    /// </summary>
    protected override void OnMigrating(VisualNode newNode)
    {
        base.OnMigrating(newNode);
        if (newNode is not ForgeView next)
        {
            return;
        }

        next._propUrl = _propUrl;
        next._propCache = _propCache;
        next._propData = _propData;
        next._propPage = _propPage;
        next._propNavigation = _propNavigation;
        next._propIntent = _propIntent;
        next._propLoad = _propLoad;
        next._propDataKey = _propDataKey;
    }

    /// <summary>
    /// Cancels a load that is still running.
    /// </summary>
    protected override void OnWillUnmount()
    {
        NoteCleared(ForgeClearReason.Dispose);
        var source = State.Load;
        State.Load = null;
        source?.Cancel();
    }

    private void Accept()
    {
        var callback = DataCallback();
        Remember(callback);
        State.Url = _url;
        State.Data = callback is null ? _data : null;
        State.Page = _page;
    }

    private void Remember(Func<CancellationToken, Task<JsonNode?>>? callback)
    {
        _propUrl = _url;
        _propCache = _cache;
        _propData = _data;
        _propPage = _page;
        _propNavigation = _onNavigation;
        _propIntent = _onIntent;
        _propLoad = callback;
        _propDataKey = _dataKey;
    }

    private void ResetForLoad(bool urlChanged, bool cacheChanged, Func<CancellationToken, Task<JsonNode?>>? callback)
    {
        if (urlChanged)
        {
            NoteCleared(ForgeClearReason.Url);
        }

        if (cacheChanged)
        {
            NoteCleared(ForgeClearReason.CachePolicy);
        }

        State.Url = _url;
        State.Data = callback is null ? _data : null;
        State.Page = _page;
        State.Structure = null;
        State.Document = null;
        State.Bag = null;
        State.BagPage = null;
        State.Places = null;
        State.PlacePage = null;
        Apply(state => state.Phase = new Loading());
        Start(refresh: false);
    }

    private void NoteCleared(ForgeClearReason reason)
    {
        if (State.Bag is null && State.Places is null)
        {
            return;
        }

        DebugHook.Report(ForgeDebugKind.LocalLiteralsCleared, cleared: reason);
    }

    private bool ReloadCallback(Func<CancellationToken, Task<JsonNode?>>? callback)
    {
        return (_propLoad is not null) != (callback is not null)
            || (callback is not null && !string.Equals(_propDataKey, _dataKey, StringComparison.Ordinal));
    }

    private void Recover(Func<CancellationToken, Task<JsonNode?>>? callback)
    {
        if (callback is null && State.Structure is { } loaded)
        {
            State.Data = _data;
            Stop();
            var phase = Show(loaded, ForgeRenderReason.DataChanged);
            Commit(phase, state => state.Phase = phase);
            return;
        }

        State.Data = callback is null ? _data : null;
        Apply(state => state.Phase = new Loading());
        Start(refresh: false);
    }

    private void Follow(Func<CancellationToken, Task<JsonNode?>>? callback)
    {
        if (callback is null)
        {
            State.Data = _data;
            if (State.Structure is { } loaded)
            {
                Stop();
                var phase = Show(loaded, ForgeRenderReason.DataChanged);
                Commit(phase, state => state.Phase = phase);
                return;
            }

            Apply(state => state.Phase = new Loading());
            Start(refresh: false);
            return;
        }

        State.Data = null;
        Apply(state => state.Phase = new Loading());
        Start(refresh: State.Structure is not null);
    }

    private ForgePhase Show(string structure, ForgeRenderReason reason = ForgeRenderReason.None, ForgeDocument? known = null)
    {
        if (reason == ForgeRenderReason.None)
        {
            reason = State.PendingReason == ForgeRenderReason.None
                ? ForgeRenderReason.Invalidated
                : State.PendingReason;
        }

        var keys = State.LiteralKeys.Count == 0
            ? null
            : new HashSet<string>(State.LiteralKeys, StringComparer.Ordinal);
        State.PendingReason = ForgeRenderReason.None;
        State.LiteralKeys.Clear();
        DebugHook.Report(ForgeDebugKind.RenderStarted, reason);
        try
        {
            var document = Resolve(structure, known);
            var name = Forge.PageName(document, State.Page);
            var bag = BagFor(document, name);
            PlaceKeep.Use(PlacesFor(name));
            var node = Forge.Render(
                document,
                name,
                State.Data ?? new JsonObject(),
                bag,
                State.Url,
                _onNavigation,
                _onIntent,
                reason,
                keys);
            return node is null
                ? FailedRender("The page is empty.")
                : new Rendered(node) { Structure = structure, Title = document.Pages[name].Title, Document = document };
        }
        catch (JsonException error)
        {
            return FailedRender(error);
        }
        catch (FormatException error)
        {
            return FailedRender(error);
        }
        catch (InvalidOperationException error)
        {
            return FailedRender(error);
        }
        finally
        {
            PlaceKeep.Clear();
            MarkDrawn();
        }
    }

    private ForgeDocument Resolve(string structure, ForgeDocument? known)
    {
        if (known is not null)
        {
            State.Document = known;
            return known;
        }

        if (State.Document is { } held && Held(structure, held))
        {
            return held;
        }

        if (Forge.Find(structure) is { } cached)
        {
            State.Document = cached;
            return cached;
        }

        var document = Forge.Parse(structure);
        State.Document = document;
        return document;
    }

    private bool Held(string structure, ForgeDocument held)
    {
        return ReferenceEquals(State.Structure, structure)
            || string.Equals(State.Structure, structure, StringComparison.Ordinal)
            || string.Equals(held.Version, Forge.VersionOf(structure), StringComparison.Ordinal);
    }

    private void Touch() => State.Epoch++;

    private void MarkDrawn() => State.Drawn = State.Epoch;

    private static ForgeRenderReason Reasons(bool dataChanged, bool pageChanged, bool handlersChanged)
    {
        var reason = ForgeRenderReason.None;
        if (dataChanged)
        {
            reason |= ForgeRenderReason.DataChanged;
        }

        if (pageChanged)
        {
            reason |= ForgeRenderReason.PageChanged;
        }

        if (handlersChanged)
        {
            reason |= ForgeRenderReason.HandlersChanged;
        }

        return reason;
    }

    private static ForgePhase FailedRender(string message)
    {
        DebugHook.Report(ForgeDebugKind.RenderFailed, message: message);
        return new Failed(message);
    }

    private static ForgePhase FailedRender(Exception error)
    {
        DebugHook.Report(ForgeDebugKind.RenderFailed, message: error.Message, error: error);
        return new Failed(error.Message);
    }

    private PlaceTable PlacesFor(string page)
    {
        if (State.Places is { } places && string.Equals(State.PlacePage, page, StringComparison.Ordinal))
        {
            return places;
        }

        var created = new PlaceTable();
        State.Places = created;
        State.PlacePage = page;
        return created;
    }

    private ScreenState BagFor(ForgeDocument document, string page)
    {
        if (State.Bag is { } bag && string.Equals(State.BagPage, page, StringComparison.Ordinal))
        {
            bag.Merge(document.Pages[page], document.Version);
            return bag;
        }

        var created = ScreenState.From(document, page);
        State.Bag = created;
        State.BagPage = page;
        return created;
    }

    private void Start(bool refresh)
    {
        var previous = State.Load;
        var url = State.Url;
        if (string.IsNullOrWhiteSpace(url))
        {
            State.Load = null;
            previous?.Cancel();
            const string message = "A document URL is required.";
            DebugHook.Report(ForgeDebugKind.RenderFailed, message: message);
            Apply(state => state.Phase = new Failed(message));
            return;
        }

        var source = new CancellationTokenSource();
        State.Load = source;
        previous?.Cancel();
        State.Work = refresh ? CompleteCallback(source) : Load(url, source);
    }

    private void Stop()
    {
        var previous = State.Load;
        State.Load = null;
        previous?.Cancel();
    }

    private async Task Load(string url, CancellationTokenSource source)
    {
        try
        {
            var data = await ReadData(source).ConfigureAwait(false);
            if (data is null || !Current(source))
            {
                return;
            }

            var showed = false;
            JsonNode? shownData = null;
            if (_service is ForgeService service)
            {
                var cached = await service.ReadCache(url, _cache, source.Token).ConfigureAwait(false);
                if (!Current(source))
                {
                    return;
                }

                if (cached is not null)
                {
                    await RunOnUi(source, () =>
                    {
                        shownData = State.Data;
                        showed = ShowCached(source, cached);
                    }).ConfigureAwait(false);
                }
            }

            if (!Current(source))
            {
                return;
            }

            var phase = await _service.Load(url, data, State.Page, _onNavigation, _onIntent, _cache, source.Token).ConfigureAwait(false);
            await RunOnUi(source, () => Finish(source, phase, showed, shownData)).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            await Fail(source, error).ConfigureAwait(false);
        }
        finally
        {
            Release(source);
        }
    }

    private void Finish(CancellationTokenSource source, ForgePhase phase, bool showed, JsonNode? shownData)
    {
        var moved = showed && !ReferenceEquals(State.Data, shownData);
        if (showed && phase is Failed)
        {
            if (moved)
            {
                DrawHeld(source);
            }

            return;
        }

        if (showed && phase is ForgeLoaded loaded && SameVersion(State.Structure, loaded.Structure))
        {
            if (moved)
            {
                DrawHeld(source);
                return;
            }

            DebugHook.Report(ForgeDebugKind.RenderStarted, ForgeRenderReason.VersionUnchanged);
            return;
        }

        ForgeRenderReason reason;
        if (!showed)
        {
            reason = ForgeRenderReason.FirstLoad;
        }
        else if (moved)
        {
            reason = ForgeRenderReason.DataChanged;
        }
        else
        {
            reason = ForgeRenderReason.VersionChanged;
        }

        Publish(source, phase, reason);
    }

    private void DrawHeld(CancellationTokenSource source)
    {
        if (State.Structure is not { } structure)
        {
            return;
        }

        var phase = Show(structure, ForgeRenderReason.DataChanged);
        Store(source, phase, state => state.Phase = phase);
    }

    private async Task CompleteCallback(CancellationTokenSource source)
    {
        try
        {
            var data = await ReadData(source).ConfigureAwait(false);
            if (data is null || State.Structure is not { } structure || !Current(source))
            {
                return;
            }

            await RunOnUi(source, () =>
            {
                var phase = Show(structure, ForgeRenderReason.CallbackCompleted);
                Store(source, phase, state => state.Phase = phase);
            }).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            await Fail(source, error).ConfigureAwait(false);
        }
        finally
        {
            Release(source);
        }
    }

    private async Task<JsonNode?> ReadData(CancellationTokenSource source)
    {
        if (DataCallback() is not { } load)
        {
            return State.Data ?? new JsonObject();
        }

        var node = await load(source.Token).ConfigureAwait(false);
        if (!Current(source))
        {
            return null;
        }

        node ??= new JsonObject();
        State.Data = node;
        return node;
    }

    private bool ShowCached(CancellationTokenSource source, string structure)
    {
        var phase = Show(structure, ForgeRenderReason.CacheShown);
        if (phase is not ReactorForge.Rendered)
        {
            return false;
        }

        Store(source, phase, state =>
        {
            state.Structure = structure;
            state.Phase = phase;
        });
        return Current(source);
    }

    private bool SameVersion(string? current, string? next)
    {
        if (current is null || next is null)
        {
            return false;
        }

        try
        {
            var first = State.Document is { } held && string.Equals(State.Structure, current, StringComparison.Ordinal)
                ? held.Version
                : Forge.VersionOf(current);
            return string.Equals(first, Forge.VersionOf(next), StringComparison.Ordinal);
        }
        catch (JsonException)
        {
            return false;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private void Publish(CancellationTokenSource source, ForgePhase phase, ForgeRenderReason reason)
    {
        string? structure = phase is ForgeLoaded loaded ? loaded.Structure : null;
        var known = phase is ForgeLoaded page ? page.Document : null;
        if (structure is not null)
        {
            phase = Show(structure, reason, known);
        }

        Store(source, phase, state =>
        {
            if (structure is not null)
            {
                state.Structure = structure;
            }

            state.Phase = phase;
        });
    }

    private Task Fail(CancellationTokenSource source, Exception error)
    {
        if (!Current(source))
        {
            return Task.CompletedTask;
        }

        DebugHook.Report(ForgeDebugKind.RenderFailed, message: error.Message, error: error);
        return Apply(source, state => state.Phase = new Failed(error.Message));
    }

    private void Release(CancellationTokenSource source)
    {
        if (!ReferenceEquals(State.Load, source))
        {
            source.Dispose();
        }
    }

    private bool Current(CancellationTokenSource source) => !source.IsCancellationRequested && ReferenceEquals(State.Load, source);

    private bool Busy() => State.Work is { IsCompleted: false };

    private Func<CancellationToken, Task<JsonNode?>>? DataCallback() => _dataLoad is not null && ReferenceEquals(_data, _loadMarker) ? _dataLoad : null;

    private void Commit(ForgePhase phase, Action<ForgeViewState> write)
    {
        var source = State.Load;
        Post(() =>
        {
            if (source is not null && !Current(source))
            {
                return;
            }

            SetState(write);
            _onTitle?.Invoke(phase is Rendered shown ? shown.Title : null);
        });
    }

    private void Apply(Action<ForgeViewState> action) => Post(() => SetState(action));

    private Task Apply(CancellationTokenSource source, Action<ForgeViewState> action) =>
        RunOnUi(source, () => SetState(action));

    private void Store(CancellationTokenSource source, ForgePhase phase, Action<ForgeViewState> write)
    {
        if (!Current(source))
        {
            return;
        }

        SetState(write);
        _onTitle?.Invoke(phase is Rendered shown ? shown.Title : null);
    }

    private Task RunOnUi(CancellationTokenSource source, System.Action action)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null)
        {
            Guard(source, action);
            return Task.CompletedTask;
        }

        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var accepted = dispatcher.Dispatch(() =>
        {
            try
            {
                Guard(source, action);
                done.TrySetResult();
            }
            catch (Exception error)
            {
                done.TrySetException(error);
            }
        });
        if (!accepted)
        {
            done.TrySetResult();
        }

        return done.Task;
    }

    private void Guard(CancellationTokenSource source, System.Action action)
    {
        if (!Current(source))
        {
            return;
        }

        action();
    }

    private static void Post(System.Action action)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is not null)
        {
            dispatcher.Dispatch(action);
            return;
        }

        action();
    }

    private static MauiReactor.Label Notice(string message) => Label(message);
}
