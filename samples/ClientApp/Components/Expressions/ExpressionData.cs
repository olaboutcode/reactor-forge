using System.Text.Json.Nodes;

namespace ClientApp.Components.Expressions;

/// <summary>
/// The paths the opcode examples read. note is absent, so coalesce uses its fallback. when, clock, price, ratio, days, and visits are the format values.
/// </summary>
internal static class ExpressionData
{
    // title One, other Two, count 4, limit 10, ready true, left Good, right morning.
    // when 2024-03-15, clock 13:45:00, price 12.5, ratio 0.5, days 1, visits 5.
    internal static readonly JsonNode Document = SampleData.Parse(
        """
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
        """);
}
