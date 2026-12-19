using ReactorForge;

namespace ClientApp.Components.Urls;

/// <summary>
/// Navigate takes a literal url and Presentation.Sheet. The host reports that address and that the action said sheet.
/// </summary>
internal sealed class SheetExample : Component
{
    private string? _notice;

    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Sheet")
            .Path("/urls/sheet")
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
