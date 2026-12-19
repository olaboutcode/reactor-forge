namespace ClientApp.Components.Motion;

/// <summary>
/// Opacity runs from 1 to 0.25. The document defines the player and the buttons.
/// </summary>
internal sealed class OpacityExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Opacity", "/motion/opacity");
}
