namespace ClientApp.Components.Motion;

/// <summary>
/// SlideIn starts 96 points off the left edge. The document defines the player and the buttons.
/// </summary>
internal sealed class SlideInExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Slide in", "/motion/slide-in");
}
