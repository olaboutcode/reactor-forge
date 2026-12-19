using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components.Commands;

/// <summary>
/// Submit sends greeting. The entry id is that key, and the label reads it.
/// </summary>
internal sealed class SubmitExample : Component
{
    // The submit entry reads this key. Its id is the same key, and Submit names it.
    static readonly JsonNode Data = SampleData.Parse("""{ "greeting": "" }""");

    private string? _notice;

    public override VisualNode Render()
    {
        Forge.Submit(Submitted);
        return new ExampleChrome()
            .Title("Submit")
            .Path("/commands/submit")
            .Data(Data)
            .Notice(_notice);
    }

    protected override void OnWillUnmount() => Forge.Submit(static (_, _, _, _) => { });

    private void Submitted(
        string form,
        IReadOnlyDictionary<string, JsonNode?> fields,
        JsonNode? row,
        ScreenState state)
    {
        _ = row;
        _ = state;
        var text = Field(fields, "greeting");
        _notice = string.IsNullOrEmpty(text) ? $"Form {form} submitted." : $"Submitted {text}.";
        Invalidate();
    }

    private static string Field(IReadOnlyDictionary<string, JsonNode?> fields, string name)
    {
        return fields.TryGetValue(name, out var value)
            && value is JsonValue json
            && json.TryGetValue<string>(out var text)
            ? text
            : "";
    }
}
