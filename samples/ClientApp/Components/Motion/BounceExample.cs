namespace ClientApp.Components.Motion;

/// <summary>
/// SlideIn uses bounceOut and travels 80 points from the left. The document defines the player and the buttons.
/// </summary>
internal sealed class BounceExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Bounce", "/motion/bounce");
}
