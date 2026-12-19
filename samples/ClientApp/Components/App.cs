namespace ClientApp.Components;

/// <summary>
/// Hosts the gallery in a MauiReactor navigation page. The page callback keeps
/// <see cref="PageNavigation.SampleNavigation.Current"/> so list rows can push a demo.
/// </summary>
internal sealed class App : Component
{
    public override VisualNode Render()
    {
        return NavigationPage(
            page => PageNavigation.SampleNavigation.Current = page?.Navigation,
            [new HomePage()]);
    }
}
