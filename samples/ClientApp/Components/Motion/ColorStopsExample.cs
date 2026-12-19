namespace ClientApp.Components.Motion;

/// <summary>
/// The color stops are purple, magenta, then the darker purple. The document defines the player and the buttons.
/// </summary>
internal sealed class ColorStopsExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Color stops", "/motion/color-stops");
}
