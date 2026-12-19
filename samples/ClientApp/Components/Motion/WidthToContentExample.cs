namespace ClientApp.Components.Motion;

/// <summary>
/// WidthToContent starts at 20 and measures the label. The document defines the player and the buttons.
/// </summary>
internal sealed class WidthToContentExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Width to content", "/motion/width-to-content");
}
