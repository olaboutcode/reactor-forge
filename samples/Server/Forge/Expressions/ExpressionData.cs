namespace Server.Forge.Expressions;

/// <summary>
/// The data document the opcode examples read. note is absent, so coalesce uses its fallback.
/// </summary>
internal static class ExpressionData
{
    internal const string Document = """
        {
          "title": "One",
          "other": "Two",
          "count": 4,
          "limit": 10,
          "ready": true,
          "left": "Good",
          "right": "morning",
          "when": "2024-03-15",
          "clock": "13:45:00",
          "price": 12.5,
          "ratio": 0.5,
          "days": 1,
          "visits": 5
        }
        """;
}
