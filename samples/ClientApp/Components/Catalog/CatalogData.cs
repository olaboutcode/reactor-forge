using System.Text.Json.Nodes;

namespace ClientApp.Components.Catalog;

/// <summary>
/// rows are One through Four. choices are One through Four. item.tag is New and item.caption is Hello.
/// </summary>
internal static class CatalogData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "item": { "tag": "New", "caption": "Hello" },
          "choices": [ "One", "Two", "Three", "Four" ],
          "rows": [ { "title": "One" }, { "title": "Two" }, { "title": "Three" }, { "title": "Four" } ]
        }
        """);
}
