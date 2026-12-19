using ReactorForge;

namespace ClientApp.Components.Urls;

/// <summary>
/// Navigate takes the literal next. That url is relative. The host receives the absolute url.
/// </summary>
internal sealed class RelativeExample : Component
{
    private string? _notice;

    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Relative")
            .Path("/urls/relative")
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
