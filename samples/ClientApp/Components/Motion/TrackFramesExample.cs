namespace ClientApp.Components.Motion;

/// <summary>
/// Opacity stops at 0, 1, and 1. Scale stops at 0.8, 1.08 on cubicOut, and 1. The document defines the player and the buttons.
/// </summary>
internal sealed class TrackFramesExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Track frames", "/motion/track-frames");
}
