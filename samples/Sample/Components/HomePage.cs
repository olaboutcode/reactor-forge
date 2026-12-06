using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

sealed class HomePage : Component<HomePageState>
{
    const string DataJson = "{}";

    static readonly JsonNode Data = JsonNode.Parse(DataJson) ?? throw new InvalidOperationException("The data document is empty.");

    Action<string, JsonNode?>? _open;

    public override VisualNode Render()
    {
        if (State.Pages.Count > 0)
        {
            var page = State.Pages[^1];
            return View(page.Url, page.Data, null).WithKey(State.Pages.Count);
        }

        return View(State.Url, State.Row ?? Data, State.Screen).WithKey(0);
    }

    protected override void OnMounted()
    {
        Forge.Navigate((screen, row, _) =>
        {
            SetState(s =>
            {
                s.Screen = screen;
                s.Row = row;
            });
        });

        Forge.Back((_, _) =>
        {
            if (State.Pages.Count > 0)
            {
                SetState(s => s.Pages.RemoveAt(s.Pages.Count - 1));
                return;
            }

            SetState(s =>
            {
                s.Screen = "home";
                s.Row = null;
            });
        });
    }

    private ForgeView View(string? url, JsonNode? data, string? screen)
    {
        return new ForgeView()
            .Url(url)
            .Data(data)
            .Screen(screen)
            .OnNavigate(OpenOnce())
            .Loading(() => ContentPage("Reactor.Forge", [Label("Loading the document.").TextColor(Colors.Black).Margin(24)]).BackgroundColor(Colors.White))
            .Rendered(page => page)
            .Failed(message => ContentPage("Reactor.Forge", [Label(message).TextColor(Colors.Black).Margin(24)]).BackgroundColor(Colors.White));
    }

    private Action<string, JsonNode?> OpenOnce()
    {
        _open ??= Open;
        return _open;
    }

    private void Open(string url, JsonNode? row)
    {
        if (SameDocument(url))
        {
            SetState(s =>
            {
                s.Url = url;
                s.Screen = "home";
                s.Row = null;
            });
            return;
        }

        SetState(s => s.Pages.Add(new HomePageState.Visit(url, row)));
    }

    private static bool SameDocument(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && string.Equals(uri.AbsolutePath, "/forge", StringComparison.Ordinal);
    }
}
