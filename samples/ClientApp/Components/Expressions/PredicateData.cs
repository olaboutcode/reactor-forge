using System.Text.Json.Nodes;

namespace ClientApp.Components.Expressions;

/// <summary>
/// Rows for a predicate walk. One and Three are posted articles. Two is audio and is not posted.
/// </summary>
internal static class PredicateData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "rows": [
            { "kind": "article", "title": "One", "score": 40, "posted": true },
            { "kind": "audio", "title": "Two", "score": 10, "posted": false },
            { "kind": "article", "title": "Three", "score": 25, "posted": true }
          ]
        }
        """);
}
