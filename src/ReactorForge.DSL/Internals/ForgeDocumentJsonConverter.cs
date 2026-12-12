using System.Text.Json;
using System.Text.Json.Serialization;

namespace ReactorForge.DSL.Internals;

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
        writer.WriteStartObject();
        writer.WriteString("version", value.Version);
        WriteMap(writer, "components", value.Components, options);
        WriteMap(writer, "pages", value.Pages, options);
        writer.WriteEndObject();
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
                    version = ReadVersion(property.Value);
                    break;
                case "components":
                    components = ReadMap(property.Value, options);
                    break;
                case "pages":
                    pages = ReadMap(property.Value, options);
                    break;
            }
        }

        return new ForgeDocument(
            version,
            components ?? [with(StringComparer.Ordinal)],
            pages ?? [with(StringComparer.Ordinal)]);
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
        }

        return map;
    }

    private static void WriteMap(
        Utf8JsonWriter writer,
        string name,
        IReadOnlyDictionary<string, ComponentNode>? map,
        JsonSerializerOptions options)
    {
        if (map is null || map.Count == 0)
        {
            return;
        }

        writer.WritePropertyName(name);
        writer.WriteStartObject();
        foreach (var entry in map)
        {
            writer.WritePropertyName(entry.Key);
            JsonSerializer.Serialize(writer, entry.Value, options);
        }

        writer.WriteEndObject();
    }
}
