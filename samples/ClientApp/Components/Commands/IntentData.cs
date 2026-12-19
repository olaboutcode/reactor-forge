using System.Text.Json.Nodes;

namespace ClientApp.Components.Commands;

/// <summary>
/// url is the address Share sends.
/// </summary>
internal static class IntentData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "url": "https://example.com/one"
        }
        """);
}
