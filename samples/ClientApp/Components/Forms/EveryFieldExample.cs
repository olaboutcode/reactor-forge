using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components.Forms;

/// <summary>
/// Submit with only the form name sends every entry id. A label id is left out.
/// </summary>
internal sealed class EveryFieldExample : Component
{
    private readonly Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState> _submitted;

    private string? _notice;

    public EveryFieldExample() => _submitted = Submitted;

    public override VisualNode Render()
    {
        FormRelay.Listen(_submitted);
        return new ExampleChrome()
            .Title("Every field")
            .Path("/forms/every-field")
            .Data(FormData.Document)
            .Notice(_notice)
            .Section(true);
    }

    protected override void OnWillUnmount() => FormRelay.Ignore(_submitted);

    private void Submitted(
        string form,
        IReadOnlyDictionary<string, JsonNode?> fields,
        JsonNode? row,
        ScreenState state)
    {
        if (!string.Equals(form, "profile", StringComparison.Ordinal))
        {
            return;
        }

        _ = row;
        _ = state;
        _notice = "Form " + form + ": " + FormText.Describe(fields) + ".";
        Invalidate();
    }
}
