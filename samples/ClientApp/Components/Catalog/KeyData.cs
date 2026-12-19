using System.Text.Json.Nodes;

namespace ClientApp.Components.Catalog;

/// <summary>
/// Open is ada, grace, and lin. Later is noor and ada.
/// </summary>
internal static class KeyData
{
    internal static readonly JsonNode Open = SampleData.Parse(
        """
        {
          "rows": [
            { "id": "ada", "title": "Ada" },
            { "id": "grace", "title": "Grace" },
            { "id": "lin", "title": "Lin" }
          ]
        }
        """);

    internal static readonly JsonNode Later = SampleData.Parse(
        """
        {
          "rows": [
            { "id": "noor", "title": "Noor" },
            { "id": "ada", "title": "Ada later" }
          ]
        }
        """);
}
