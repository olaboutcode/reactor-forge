namespace ClientApp.Components.Motion;

/// <summary>
/// FadeIn runs opacity from 0 to 1 over 900 milliseconds, on cubicOut. The document defines the player and the buttons.
/// </summary>
internal sealed class FadeInExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Fade in", "/motion/fade-in");
}
