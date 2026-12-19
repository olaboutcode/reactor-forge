namespace ClientApp.Components.Motion;

/// <summary>
/// The radius stops are square, then 8, then a wide top-left and bottom-left. The document defines the player and the buttons.
/// </summary>
internal sealed class RadiusStopsExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Radius stops", "/motion/radius-stops");
}
