namespace Sample.Components;

/// <summary>
/// Hosts the gallery in a MauiReactor navigation page. The page callback keeps
/// <see cref="SampleNavigation.Current"/> so list rows can push a demo.
/// </summary>
sealed class App : Component
{
    public override VisualNode Render()
    {
        return NavigationPage(
            page => SampleNavigation.Current = page?.Navigation,
            [new HomePage()]);
    }
}
