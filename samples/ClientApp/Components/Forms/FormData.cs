using System.Text.Json.Nodes;

namespace ClientApp.Components.Forms;

/// <summary>
/// name starts as Ada, city as Kigali, and note as Hello. Each entry id is that key.
/// </summary>
internal static class FormData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "name": "Ada",
          "city": "Kigali",
          "note": "Hello"
        }
        """);
}
