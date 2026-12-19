using System.Text.Json.Nodes;

namespace ClientApp.Components.Urls;

/// <summary>
/// One and Two carry href. The host reports the address and does not load it.
/// </summary>
internal static class UrlData
{
    internal static readonly JsonNode Rows = SampleData.Parse(
        """
        {
          "rows": [
            { "title": "One", "href": "https://example.com/one" },
            { "title": "Two", "href": "https://example.com/two" }
          ]
        }
        """);
}
