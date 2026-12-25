namespace Server.Forge.Expressions;

/// <summary>
/// Rows for a predicate walk. One and Three are posted articles. Two is audio and is not posted.
/// </summary>
internal static class PredicateData
{
    internal const string Document = """
        {
          "rows": [
            { "kind": "article", "title": "One", "score": 40, "posted": true },
            { "kind": "audio", "title": "Two", "score": 10, "posted": false },
            { "kind": "article", "title": "Three", "score": 25, "posted": true }
          ]
        }
        """;
}
