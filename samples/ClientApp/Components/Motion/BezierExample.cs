namespace ClientApp.Components.Motion;

/// <summary>
/// SlideIn uses a cubic bezier and travels 80 points from the left. The document defines the player and the buttons.
/// </summary>
internal sealed class BezierExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Bezier", "/motion/bezier");
}
