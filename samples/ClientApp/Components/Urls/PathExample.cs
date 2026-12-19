using ReactorForge;

namespace ClientApp.Components.Urls;

/// <summary>
/// Each button calls Navigate with the path href from that row. The host reports the address and does not load it.
/// </summary>
internal sealed class PathExample : Component
{
    private string? _notice;

    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Path")
            .Path("/urls/path")
            .Data(UrlData.Rows)
            .Notice(_notice)
            .OnNavigation(Follow)
            .Section(true);
    }

    private void Follow(ForgeNavigation navigation)
    {
        if (navigation is OpenUrl url)
        {
            _notice = UrlText.Opened(url);
            Invalidate();
        }
    }
}
