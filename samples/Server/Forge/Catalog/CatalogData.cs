namespace Server.Forge.Catalog;

/// <summary>
/// The slices the catalog examples read. Collection and carousel share the four rows.
/// </summary>
internal static class CatalogData
{
    internal const string Rows = """
        {
          "rows": [
            { "title": "One" },
            { "title": "Two" },
            { "title": "Three" },
            { "title": "Four" }
          ]
        }
        """;

    internal const string Choices = """
        {
          "choices": [ "One", "Two", "Three", "Four" ]
        }
        """;
}
