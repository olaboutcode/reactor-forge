using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components.Forms;

/// <summary>
/// Completing the entry sends the named field.
/// </summary>
internal sealed class CompletedExample : Component
{
    private readonly Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState> _submitted;

    private string? _notice;

    public CompletedExample() => _submitted = Submitted;

    public override VisualNode Render()
    {
        FormRelay.Listen(_submitted);
        return new ExampleChrome()
            .Title("Completed")
            .Path("/forms/completed")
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
        if (!string.Equals(form, "note", StringComparison.Ordinal))
        {
            return;
        }

        _ = row;
        _ = state;
        _notice = "Form " + form + ": " + FormText.Describe(fields) + ".";
        Invalidate();
    }
}
