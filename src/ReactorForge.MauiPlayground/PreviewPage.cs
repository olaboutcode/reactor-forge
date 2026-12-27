using System.Text.Json;
using System.Text.Json.Nodes;
using MauiReactor;
using ReactorForge;

namespace ReactorForge.MauiPlayground;

/// <summary>
/// Opens a share URL, draws it, and replaces the view when the host says it changed.
/// </summary>
internal sealed class PreviewPage : Component<PreviewPage.PreviewState>
{
    private bool alive = true;

    private CancellationTokenSource? loadSource;

    private CancellationTokenSource? events;

    private string? watching;

    private string? loading;

    public override VisualNode Render()
    {
        return ContentPage(
                "Reactor.Forge playground",
                Grid(
                    "Auto,Auto,Auto,*",
                    "*",
                    Address().GridRow(0),
                    Actions().GridRow(1),
                    Message().GridRow(2),
                    Body().GridRow(3)))
            .Padding(16);
    }

    protected override void OnMounted()
    {
        PlaygroundLinks.Received += OnLink;
        if (PlaygroundLinks.TryTake(out var uri))
        {
            _ = OpenLink(uri);
        }
    }

    protected override void OnWillUnmount()
    {
        alive = false;
        PlaygroundLinks.Received -= OnLink;
        loadSource?.Cancel();
        events?.Cancel();
    }

    private MauiReactor.Entry Address()
    {
        return Entry()
            .Text(State.Address)
            .Placeholder("http://192.168.1.10:5090/playground/…")
            .OnTextChanged(text => SetState(state => state.Address = text));
    }

    private HStack Actions()
    {
        return HStack(
                Button().Text("Open").OnClicked(() => _ = Load()),
                Button().Text("Scan").OnClicked(() => _ = Scan()),
                Button().Text("Reload").OnClicked(() => _ = Reload()))
            .Spacing(8);
    }

    private MauiReactor.Label Message()
    {
        return Label(State.Error ?? string.Empty)
            .TextColor(Colors.Firebrick);
    }

    private VisualNode Body()
    {
        if (State.LoadedUrl is null)
        {
            return Label("Open a share URL.");
        }

        var view = new ForgeView()
            .Url(State.LoadedUrl)
            .Cache(ForgeCachePolicy.CacheOnly())
            .OnNavigation(IgnoreNavigation)
            .OnIntent(IgnoreIntent);
        if (State.Data is { } data)
        {
            view.Data(data);
        }

        return view.WithKey(State.Generation);
    }

    private void OnLink(object? sender, EventArgs args)
    {
        _ = sender;
        _ = args;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (PlaygroundLinks.TryTake(out var taken))
            {
                _ = OpenLink(taken);
            }
        });
    }

    private async Task OpenLink(Uri uri)
    {
        if (!alive)
        {
            return;
        }

        SetState(state => state.Address = uri.AbsoluteUri);
        await Load().ConfigureAwait(true);
    }

    private async Task Reload() => await Open(State.LoadedUrl ?? State.Address.Trim()).ConfigureAwait(true);

    private async Task Refresh()
    {
        if (State.LoadedUrl is not { } url)
        {
            return;
        }

        if (loading is not null && !string.Equals(loading, url, StringComparison.Ordinal))
        {
            return;
        }

        await Open(url).ConfigureAwait(true);
    }

    private async Task Scan()
    {
        var scan = await PlaygroundScan.ReadAsync().ConfigureAwait(true);
        if (!alive || (scan.Text is null && scan.Error is null))
        {
            return;
        }

        if (scan.Text is not { } text)
        {
            SetState(state => state.Error = scan.Error);
            return;
        }

        SetState(state => state.Address = text);
        await Load().ConfigureAwait(true);
    }

    private async Task Load() => await Open(State.Address.Trim()).ConfigureAwait(true);

    private async Task Open(string address)
    {
        if (!alive)
        {
            return;
        }

        var source = new CancellationTokenSource();
        var previous = loadSource;
        loadSource = source;
        loading = address;
        previous?.Cancel();
        SetState(state => state.Error = null);
        try
        {
            var read = await PlaygroundFetch.ReadAsync(address, source.Token).ConfigureAwait(true);
            if (Current(source))
            {
                await Apply(address, read, source).ConfigureAwait(true);
            }
        }
        catch (OperationCanceledException) when (source.IsCancellationRequested)
        {
        }
        finally
        {
            if (ReferenceEquals(loadSource, source))
            {
                loading = null;
            }
        }
    }

    private async Task Apply(string address, PlaygroundFetch.Result read, CancellationTokenSource source)
    {
        if (read.Document is null)
        {
            SetState(state => state.Error = read.Error);
            return;
        }

        if (!TryParse(read.Document, out var error))
        {
            SetState(state => state.Error = error);
            return;
        }

        await PlaygroundDocuments.Shared.WriteAsync(
            PlaygroundDocuments.Scope,
            address,
            read.Document,
            DateTimeOffset.UtcNow,
            source.Token).ConfigureAwait(true);
        if (!Current(source))
        {
            return;
        }

        SetState(state =>
        {
            state.LoadedUrl = address;
            state.Data = read.Data;
            state.Error = null;
            state.Generation++;
        });
        Watch(address);
    }

    private void Watch(string address)
    {
        var url = PlaygroundFetch.EventsUrl(address);
        if (string.Equals(watching, url, StringComparison.Ordinal))
        {
            return;
        }

        events?.Cancel();
        var source = new CancellationTokenSource();
        events = source;
        watching = url;
        _ = Follow(url, source);
    }

    private async Task Follow(string url, CancellationTokenSource source)
    {
        try
        {
            await PlaygroundEvents.Listen(
                url,
                () => MainThread.InvokeOnMainThreadAsync(Refresh),
                source.Token).ConfigureAwait(true);
        }
        catch (OperationCanceledException) when (source.IsCancellationRequested)
        {
        }
        catch (Exception error)
        {
            if (alive && !source.IsCancellationRequested)
            {
                SetState(state => state.Error = error.Message);
            }
        }
        finally
        {
            if (ReferenceEquals(events, source))
            {
                watching = null;
            }
        }
    }

    private bool Current(CancellationTokenSource source) => alive && ReferenceEquals(loadSource, source);

    private static bool TryParse(string document, out string? error)
    {
        try
        {
            Forge.Parse(document);
            error = null;
            return true;
        }
        catch (Exception failure) when (failure is JsonException or FormatException)
        {
            error = failure.Message;
            return false;
        }
    }

    private static void IgnoreNavigation(ForgeNavigation navigation) => _ = navigation;

    private static void IgnoreIntent(ForgeIntent intent) => _ = intent;

    /// <summary>
    /// The address, the open document, and the last error.
    /// </summary>
    internal sealed class PreviewState
    {
        public string Address { get; set; } = string.Empty;

        public string? Error { get; set; }

        public string? LoadedUrl { get; set; }

        public JsonNode? Data { get; set; }

        public int Generation { get; set; }
    }
}
