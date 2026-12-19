namespace ClientApp.Components.Motion;

/// <summary>
/// The recipe is on the stack. target is the child id title, so the child fades and slides. The document defines the player and the buttons.
/// </summary>
internal sealed class TargetExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Target", "/motion/target");
}
