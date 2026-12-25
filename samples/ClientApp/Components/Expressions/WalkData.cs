using System.Text.Json.Nodes;

namespace ClientApp.Components.Expressions;

/// <summary>
/// The rows and amounts the walk examples read. Two rows are articles. amounts is 1, 2, and 3.
/// </summary>
internal static class WalkData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "rows": [
            { "kind": "article", "title": "One" },
            { "kind": "audio", "title": "Two" },
            { "kind": "article", "title": "Three" }
          ],
          "amounts": [ 1, 2, 3 ]
        }
        """);
}
