using System.Text.Json.Nodes;

namespace ClientApp.Components.Expressions;

/// <summary>
/// title is two spaces, Hello, and two spaces.
/// </summary>
internal static class TextData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        { "title": "  Hello  " }
        """);
}
