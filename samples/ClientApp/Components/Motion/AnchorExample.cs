namespace ClientApp.Components.Motion;

/// <summary>
/// AnchorX 0 and AnchorY 1 keep the bottom-left corner still while Scale runs from 1 to 1.6. The document defines the player and the buttons.
/// </summary>
internal sealed class AnchorExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Anchor", "/motion/anchor");
}
