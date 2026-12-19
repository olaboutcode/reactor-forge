using System.Text.Json.Nodes;

namespace Sample.Components.Properties;

/// <summary>
/// hint is Closes this page.
/// </summary>
internal static class HeadingData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "hint": "Closes this page"
        }
        """);
}
