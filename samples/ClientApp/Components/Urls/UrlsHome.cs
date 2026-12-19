namespace ClientApp.Components.Urls;

/// <summary>
/// A path, a relative literal, and a sheet. The three examples are on this page. The host reports the address and does not load it.
/// </summary>
internal sealed class UrlsHome : Component
{
    public override VisualNode Render()
    {
        return GroupList.Examples(
            "Urls",
            new PathExample(),
            new RelativeExample(),
            new SheetExample());
    }
}
