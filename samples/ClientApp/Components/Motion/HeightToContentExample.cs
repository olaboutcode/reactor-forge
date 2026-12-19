namespace ClientApp.Components.Motion;

/// <summary>
/// HeightToContent starts at 20. The wrapped label has a width of 140. The document defines the player and the buttons.
/// </summary>
internal sealed class HeightToContentExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Height to content", "/motion/height-to-content");
}
