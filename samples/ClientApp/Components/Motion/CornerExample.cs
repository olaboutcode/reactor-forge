namespace ClientApp.Components.Motion;

/// <summary>
/// CornerRadius runs from 0 to 36. The document defines the player and the buttons.
/// </summary>
internal sealed class CornerExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Corner", "/motion/corner");
}
