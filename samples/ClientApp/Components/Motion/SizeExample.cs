namespace ClientApp.Components.Motion;

/// <summary>
/// Width runs from 48 to 180. Height runs from 48 to 96. The document defines the player and the buttons.
/// </summary>
internal sealed class SizeExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Size", "/motion/size");
}
