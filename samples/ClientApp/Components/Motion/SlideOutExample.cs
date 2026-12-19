namespace ClientApp.Components.Motion;

/// <summary>
/// SlideOut leaves toward the right after 600 milliseconds. The document defines the player and the buttons.
/// </summary>
internal sealed class SlideOutExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Slide out", "/motion/slide-out");
}
