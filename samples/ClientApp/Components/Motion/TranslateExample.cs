namespace ClientApp.Components.Motion;

/// <summary>
/// Translate moves 48 points right and 24 points down. The document defines the player and the buttons.
/// </summary>
internal sealed class TranslateExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Translate", "/motion/translate");
}
