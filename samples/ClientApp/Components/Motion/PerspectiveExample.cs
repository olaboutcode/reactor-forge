namespace ClientApp.Components.Motion;

/// <summary>
/// Perspective is 0.004. RotateY runs from 0 to 70 degrees. The document defines the player and the buttons.
/// </summary>
internal sealed class PerspectiveExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Perspective", "/motion/perspective");
}
