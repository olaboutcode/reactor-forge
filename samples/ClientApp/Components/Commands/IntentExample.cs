using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components.Commands;

/// <summary>
/// Intent names a call. Share reads url. Copy has no value. The host is told, and this build does not perform the call.
/// </summary>
internal sealed class IntentExample : Component
{
    private string? _notice;

    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Intent")
            .Path("/commands/intent")
            .Data(IntentData.Document)
            .Notice(_notice)
            .OnIntent(Receive);
    }

    private void Receive(ForgeIntent intent)
    {
        if (intent is not NamedIntent named)
        {
            return;
        }

        _notice = named.Value is JsonValue value && value.TryGetValue<string>(out var url)
            ? named.Name + " " + url + "."
            : named.Name + ".";
        Invalidate();
    }
}
