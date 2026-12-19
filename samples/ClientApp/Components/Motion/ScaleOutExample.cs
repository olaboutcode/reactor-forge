namespace ClientApp.Components.Motion;

/// <summary>
/// ScaleOut ends at 0.6 after 600 milliseconds. The document defines the player and the buttons.
/// </summary>
internal sealed class ScaleOutExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Scale out", "/motion/scale-out");
}
