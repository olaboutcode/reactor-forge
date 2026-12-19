using System.Text.Json.Nodes;

namespace ClientApp.Components.When;

/// <summary>
/// kind is article. The rows are One article, Two audio, and Three other.
/// </summary>
internal static class WhenData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "kind": "article",
          "rows": [
            { "kind": "article", "title": "One" },
            { "kind": "audio", "title": "Two" },
            { "kind": "other", "title": "Three" }
          ]
        }
        """);
}
