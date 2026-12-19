using System.Text.Json.Nodes;

namespace ClientApp.Components.KeepPosition;

/// <summary>
/// rows are sixteen titles, Ada through Faye.
/// </summary>
internal static class KeepPositionData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "rows": [
            { "title": "Ada" },
            { "title": "Grace" },
            { "title": "Lin" },
            { "title": "Ida" },
            { "title": "Noor" },
            { "title": "Ruth" },
            { "title": "Joan" },
            { "title": "Cora" },
            { "title": "Mae" },
            { "title": "June" },
            { "title": "Rose" },
            { "title": "Nell" },
            { "title": "Vera" },
            { "title": "Lois" },
            { "title": "Enid" },
            { "title": "Faye" }
          ]
        }
        """);
}
