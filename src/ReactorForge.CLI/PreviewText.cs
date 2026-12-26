using System.Text;
using System.Text.Json;
using ForgeDocument = ReactorForge.Document.ForgeDocument;

namespace ReactorForge.CLI;

/// <summary>
/// The indented document JSON.
/// </summary>
internal static class PreviewText
{
    internal static string Json(ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        using var parsed = JsonDocument.Parse(document.ToJson());
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
        {
            parsed.WriteTo(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray()) + Environment.NewLine;
    }
}
