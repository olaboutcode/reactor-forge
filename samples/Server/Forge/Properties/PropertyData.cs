namespace Server.Forge.Properties;

/// <summary>
/// The slices the property examples read. Each page shows the keys that page uses.
/// </summary>
internal static class PropertyData
{
    internal const string Size = """
        {
          "size": 28
        }
        """;

    internal const string Ink = """
        {
          "ink": "#512BD4"
        }
        """;

    internal const string Cities = """
        {
          "cities": [ "Kigali", "Paris", "Nairobi" ]
        }
        """;

    internal const string Rows = """
        {
          "rows": [
            { "title": "One" },
            { "title": "Two" },
            { "title": "Three" }
          ]
        }
        """;

    internal const string None = """
        {
          "none": []
        }
        """;

    internal const string Hint = """
        {
          "hint": "Closes this page"
        }
        """;
}
