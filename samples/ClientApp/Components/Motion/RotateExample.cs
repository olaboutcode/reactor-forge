namespace ClientApp.Components.Motion;

/// <summary>
/// Rotate runs from 0 to 180 degrees. The document defines the player and the buttons.
/// </summary>
internal sealed class RotateExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Rotate", "/motion/rotate");
}
