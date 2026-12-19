using ReactorForge;

namespace ClientApp.Components.Expressions;

/// <summary>
/// Names a color, a size, and a radius. Light and Dark replace the app map and render the same document.
/// </summary>
internal sealed class TokenExample : Component
{
    private bool _dark;

    public override VisualNode Render()
    {
        TokenMap.Apply(_dark);
        return new ExampleChrome()
            .Title("Token")
            .Path("/expressions/token")
            .Data(ExpressionData.Document)
            .OnIntent(Switch);
    }

    private void Switch(ForgeIntent intent)
    {
        if (intent is ShowPopup popup
            && (string.Equals(popup.Name, "light", StringComparison.Ordinal)
                || string.Equals(popup.Name, "dark", StringComparison.Ordinal)))
        {
            _dark = string.Equals(popup.Name, "dark", StringComparison.Ordinal);
            Invalidate();
        }
    }
}
