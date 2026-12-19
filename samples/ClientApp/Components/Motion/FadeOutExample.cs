namespace ClientApp.Components.Motion;

/// <summary>
/// FadeOut waits 600 milliseconds, then runs opacity to 0. The document defines the player and the buttons.
/// </summary>
internal sealed class FadeOutExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Fade out", "/motion/fade-out");
}
