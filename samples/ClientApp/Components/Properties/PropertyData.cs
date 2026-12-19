using System.Text.Json.Nodes;

namespace ClientApp.Components.Properties;

/// <summary>
/// size is 28. ink is #512BD4. cities are Kigali, Paris, and Nairobi. rows are One, Two, and Three. none is empty.
/// </summary>
internal static class PropertyData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "size": 28,
          "ink": "#512BD4",
          "cities": [ "Kigali", "Paris", "Nairobi" ],
          "rows": [ { "title": "One" }, { "title": "Two" }, { "title": "Three" } ],
          "none": []
        }
        """);
}
