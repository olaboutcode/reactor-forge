using System.Text.Json.Nodes;
using ClientApp.Components.Forms;
using ReactorForge;

namespace ClientApp.Components.Helpers;

/// <summary>
/// Field writes an entry. Form stacks the entries and a submit button.
/// </summary>
internal sealed class FormExample : Component
{
    private readonly Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState> _submitted;

    private string? _notice;

    public FormExample() => _submitted = Submitted;

    public override VisualNode Render()
    {
        FormRelay.Listen(_submitted);
        return new ExampleChrome()
            .Title("Form")
            .Path("/helpers/form")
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
