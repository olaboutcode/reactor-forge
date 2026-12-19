using System.Text.Json;
using System.Text.Json.Serialization;

namespace ReactorForge.Document.Internals;

/// <summary>
/// Reads and writes a document. Empty component and page maps are omitted.
/// </summary>
internal sealed class ForgeDocumentJsonConverter : JsonConverter<ForgeDocument>
{
    public override ForgeDocument? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        return document.RootElement.ValueKind is JsonValueKind.Object
            ? ReadObject(document.RootElement, options)
            : throw new JsonException("A Reactor.Forge document must be a JSON object.");
    }

    public override void Write(Utf8JsonWriter writer, ForgeDocument value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(options);
        writer.WriteRawValue(value.ToJson(), skipInputValidation: true);
    }

    private static ForgeDocument ReadObject(JsonElement element, JsonSerializerOptions options)
    {
        var version = "";
        Dictionary<string, ComponentNode>? components = null;
        Dictionary<string, ComponentNode>? pages = null;
        foreach (var property in element.EnumerateObject())
        {
            switch (property.Name)
            {
                case "version":
                    version = DocumentPath.Read("version", () => ReadVersion(property.Value));
                    break;
                case "components":
                    components = DocumentPath.Read("components", () => ReadMap(property.Value, options));
                    break;
                case "pages":
                    pages = DocumentPath.Read("pages", () => ReadMap(property.Value, options));
                    break;
            }
        }

        return new ForgeDocument(
            components ?? [with(StringComparer.Ordinal)],
            pages ?? [with(StringComparer.Ordinal)])
        {
            AssignedVersion = version,
        };
    }

    private static string ReadVersion(JsonElement element)
    {
        return element.ValueKind is JsonValueKind.String
            ? element.GetString() ?? ""
            : throw new JsonException("version must be a string.");
    }

    private static Dictionary<string, ComponentNode> ReadMap(JsonElement element, JsonSerializerOptions options)
    {
        if (element.ValueKind is not JsonValueKind.Object)
        {
            throw new JsonException("A document map must be a JSON object.");
        }

        var map = new Dictionary<string, ComponentNode>(StringComparer.Ordinal);
        foreach (var property in element.EnumerateObject())
        {
            DocumentPath.Read(property.Name, () =>
            {
                if (property.Value.ValueKind is not JsonValueKind.Object)
                {
                    throw new JsonException("A document entry must be a JSON object.");
                }

                var node = JsonSerializer.Deserialize<ComponentNode>(property.Value, options)
                    ?? throw new JsonException("A document entry must be a component.");
                if (!map.TryAdd(property.Name, node))
                {
                    throw new JsonException($"Document entry '{property.Name}' is duplicated.");
                }
            });
        }

        return map;
    }
}
