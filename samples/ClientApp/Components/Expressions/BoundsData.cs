using System.Text.Json.Nodes;

namespace ClientApp.Components.Expressions;

/// <summary>
/// delta is -2.5. score is 7.
/// </summary>
internal static class BoundsData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        { "delta": -2.5, "score": 7 }
        """);
}
