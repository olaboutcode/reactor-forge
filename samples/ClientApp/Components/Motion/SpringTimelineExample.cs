namespace ClientApp.Components.Motion;

/// <summary>
/// The timeline spring is snappy, and springVelocity is 2. The beat moves 120 points on X. The document defines the player and the buttons.
/// </summary>
internal sealed class SpringTimelineExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Snappy spring", "/motion/spring-timeline");
}
