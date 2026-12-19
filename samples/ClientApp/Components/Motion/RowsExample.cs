using System.Text.Json.Nodes;

namespace ClientApp.Components.Motion;

/// <summary>
/// One fades in. Two slides in from the left. Three scales up from 0.4. Each row binds its own recipe. The document defines the player and the buttons.
/// </summary>
internal sealed class RowsExample : Component
{
    static readonly JsonNode Data = JsonNode.Parse("""
        {
          "rows": [
            { "title": "One" },
            { "title": "Two" },
            { "title": "Three" }
          ]
        }
        """)
        ?? throw new InvalidOperationException("The data document is empty.");

    public override VisualNode Render() =>
        MotionChrome.Page("Rows", "/motion/rows", Data);
}
