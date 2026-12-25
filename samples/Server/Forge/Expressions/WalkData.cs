namespace Server.Forge.Expressions;

/// <summary>
/// The rows and amounts the walk examples read. Two rows are articles. amounts is 1, 2, and 3.
/// </summary>
internal static class WalkData
{
    internal const string Document = """
        {
          "rows": [
            { "kind": "article", "title": "One" },
            { "kind": "audio", "title": "Two" },
            { "kind": "article", "title": "Three" }
          ],
          "amounts": [ 1, 2, 3 ]
        }
        """;
}
