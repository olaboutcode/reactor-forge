using ReactorForge;

namespace ClientApp.Components.Commands;

/// <summary>
/// Popup names confirm. The host is told, and this build does not open it.
/// </summary>
internal sealed class PopupExample : Component
{
    private string? _notice;

    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Popup")
            .Path("/commands/popup")
            .Notice(_notice)
            .OnIntent(OnPopup);
    }

    private void OnPopup(ForgeIntent intent)
    {
        if (intent is ShowPopup popup)
        {
            _notice = "Popup " + popup.Name + ".";
            Invalidate();
        }
    }
}
