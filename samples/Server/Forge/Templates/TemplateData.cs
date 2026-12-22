namespace Server.Forge.Templates;

/// <summary>
/// The page title is One. Each row has its own title and note.
/// </summary>
internal static class TemplateData
{
    internal const string Document = """
        {
          "title": "One",
          "rows": [
            { "title": "Alpha", "note": "From the row template" },
            { "title": "Beta", "note": "Same template" }
          ]
        }
        """;
}
