using System.Text.Json.Nodes;

namespace ClientApp.Components.Templates;

/// <summary>
/// The page title is One. Each row has its own title and note.
/// </summary>
internal static class TemplateData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "title": "One",
          "rows": [
            { "title": "Alpha", "note": "From the row template" },
            { "title": "Beta", "note": "Same template" }
          ]
        }
        """);
}
