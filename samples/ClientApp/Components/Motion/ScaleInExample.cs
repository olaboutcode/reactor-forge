namespace ClientApp.Components.Motion;

/// <summary>
/// ScaleIn starts at 0.6. The document defines the player and the buttons.
/// </summary>
internal sealed class ScaleInExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Scale in", "/motion/scale-in");
}
