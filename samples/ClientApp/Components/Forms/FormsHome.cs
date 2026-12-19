namespace ClientApp.Components.Forms;

/// <summary>
/// Submit with only the form name, and submit from a completed entry. Both examples are on this page.
/// </summary>
internal sealed class FormsHome : Component
{
    public override VisualNode Render()
    {
        return GroupList.Examples(
            "Forms",
            new EveryFieldExample(),
            new CompletedExample());
    }
}
