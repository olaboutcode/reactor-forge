namespace ClientApp.Components.Motion;

/// <summary>
/// TranslateX runs 64 points, then reverses. Repeat is 4, so the square travels forward and back four times. The document defines the player and the buttons.
/// </summary>
internal sealed class RepeatExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Repeat", "/motion/repeat");
}
