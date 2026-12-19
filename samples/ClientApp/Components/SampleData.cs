using System.Text.Json.Nodes;

namespace ClientApp.Components;

/// <summary>
/// Parses a sample data document.
/// </summary>
internal static class SampleData
{
    internal static JsonNode Parse(string json) => JsonNode.Parse(json) ?? throw new InvalidOperationException("The data document is empty.");
}
