using System.Text.Json.Nodes;

namespace Sample.Components.Expressions;

/// <summary>
/// The paths the opcode examples read. note is absent, so coalesce uses its fallback.
/// </summary>
internal static class ExpressionData
{
    // title One, other Two, count 4, limit 10, ready true, left Good, right morning.
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "title": "One",
          "other": "Two",
          "count": 4,
          "limit": 10,
          "ready": true,
          "left": "Good",
          "right": "morning"
        }
        """);
}
