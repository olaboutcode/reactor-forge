namespace ClientApp.Components.Motion;

/// <summary>
/// The dot rises along the curve and returns to the same height on the right. orient is true. The document defines the player and the buttons.
/// </summary>
internal sealed class PathExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Path", "/motion/path");
}
