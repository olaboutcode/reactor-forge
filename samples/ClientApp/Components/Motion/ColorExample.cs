namespace ClientApp.Components.Motion;

/// <summary>
/// BackgroundColor runs from the purple to the magenta in RGB. The document defines the player and the buttons.
/// </summary>
internal sealed class ColorExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Color", "/motion/color");
}
