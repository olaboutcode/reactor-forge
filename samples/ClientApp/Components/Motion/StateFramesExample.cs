namespace ClientApp.Components.Motion;

/// <summary>
/// Each whole-state keyframe sets the properties named in that step. Omitted properties hold the last value. The document defines the player and the buttons.
/// </summary>
internal sealed class StateFramesExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("State frames", "/motion/state-frames");
}
