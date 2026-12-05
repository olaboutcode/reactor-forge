using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ReactorForge.DSL;

/// <summary>Reads and writes a component, omitting fields the node does not use.</summary>
public sealed class ComponentNodeJsonConverter : JsonConverter<ComponentNode>
{
    public override ComponentNode? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        return document.RootElement.ValueKind is JsonValueKind.Object
            ? ReadObject(document.RootElement)
            : throw new JsonException("A Reactor.Forge component must be a JSON object.");
    }

    public override void Write(Utf8JsonWriter writer, ComponentNode value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        writer.WriteStartObject();
        writer.WriteString("name", value.Name);
        WriteString(writer, "id", value.Id);
        WriteNode(writer, "value", value.Value, options);
        WriteString(writer, "items", value.Items);
        WriteNode(writer, "when", value.When, options);
        if (value.Children.Count > 0)
        {
            writer.WritePropertyName("children");
            writer.WriteStartArray();
            foreach (var child in value.Children)
            {
                Write(writer, child, options);
            }

            writer.WriteEndArray();
        }

        WriteObjects(writer, "actions", value.Actions, options);
        WriteObjects(writer, "motions", value.Motions, options);
        WriteNode(writer, "properties", value.Properties, options);
        WriteNode(writer, "state", value.State, options);
        writer.WriteEndObject();
    }

    private static ComponentNode ReadObject(JsonElement element)
    {
        var draft = new Draft();
        foreach (var property in element.EnumerateObject())
        {
            draft.Read(property);
        }

        return draft.ToNode();
    }

    private static List<ComponentNode> ReadChildren(JsonElement element)
    {
        var children = new List<ComponentNode>();
        foreach (var child in element.EnumerateArray())
        {
            children.Add(ReadObject(child));
        }

        return children;
    }

    private static List<JsonObject> ReadObjects(JsonElement element)
    {
        var objects = new List<JsonObject>();
        foreach (var item in element.EnumerateArray())
        {
            var node = ReadObjectNode(item);
            if (node is not null)
            {
                objects.Add(node);
            }
        }

        return objects;
    }

    private static JsonNode? ReadNode(JsonElement element)
    {
        return element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
            ? null
            : JsonNode.Parse(element.GetRawText());
    }

    private static JsonObject? ReadObjectNode(JsonElement element) => ReadNode(element) is JsonObject { Count: > 0 } node ? node : null;

    private static void WriteString(Utf8JsonWriter writer, string name, string? value)
    {
        if (value is not null)
        {
            writer.WriteString(name, value);
        }
    }

    private static void WriteNode(Utf8JsonWriter writer, string name, JsonNode? value, JsonSerializerOptions options)
    {
        if (value is null or JsonObject { Count: 0 })
        {
            return;
        }

        writer.WritePropertyName(name);
        value.WriteTo(writer, options);
    }

    private static void WriteObjects(
        Utf8JsonWriter writer,
        string name,
        IReadOnlyList<JsonObject> values,
        JsonSerializerOptions options)
    {
        if (values.Count is 0)
        {
            return;
        }

        writer.WritePropertyName(name);
        writer.WriteStartArray();
        foreach (var value in values)
        {
            value.WriteTo(writer, options);
        }

        writer.WriteEndArray();
    }

    private sealed class Draft
    {
        public string? Name { get; set; }

        public string? Id { get; set; }

        public JsonNode? Value { get; set; }

        public string? Items { get; set; }

        public JsonNode? When { get; set; }

        public IReadOnlyList<ComponentNode> Children { get; set; } = [];

        public IReadOnlyList<JsonObject> Actions { get; set; } = [];

        public IReadOnlyList<JsonObject> Motions { get; set; } = [];

        public JsonObject? Properties { get; set; }

        public JsonObject? State { get; set; }

        public void Read(JsonProperty property)
        {
            switch (property.Name)
            {
                case "name":
                    Name = property.Value.GetString();
                    break;
                case "id":
                    Id = property.Value.GetString();
                    break;
                case "value":
                    Value = ReadNode(property.Value);
                    break;
                case "items":
                    Items = property.Value.GetString();
                    break;
                case "when":
                    When = ReadNode(property.Value);
                    break;
                case "children":
                    Children = ReadChildren(property.Value);
                    break;
                case "actions":
                    Actions = ReadObjects(property.Value);
                    break;
                case "motions":
                    Motions = ReadObjects(property.Value);
                    break;
                case "properties":
                    Properties = ReadObjectNode(property.Value);
                    break;
                case "state":
                    State = ReadObjectNode(property.Value);
                    break;
            }
        }

        public ComponentNode ToNode()
        {
            return new ComponentNode
            {
                Name = Name ?? "",
                Id = Id,
                Value = Value,
                Items = Items,
                When = When,
                Children = Children,
                Actions = Actions,
                Motions = Motions,
                Properties = Properties,
                State = State,
            };
        }
    }
}
