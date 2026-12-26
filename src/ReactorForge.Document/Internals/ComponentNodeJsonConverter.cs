using System.Text.Json;
using System.Text.Json.Serialization;

namespace ReactorForge.Document.Internals;

/// <summary>
/// Reads and writes a component, omitting fields the node does not use.
/// </summary>
internal sealed class ComponentNodeJsonConverter : JsonConverter<ComponentNode>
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
        WriteNode(writer, value, options);
    }

    private static void WriteNode(Utf8JsonWriter writer, ComponentNode value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("name", value.Name);
        WriteString(writer, "title", value.Title);
        WriteString(writer, "id", value.Id);
        WriteValue(writer, value.Value);
        WriteItems(writer, value.Items);
        WriteKey(writer, value.Key);
        WriteExpr(writer, "case", value.Case);
        WriteDefault(writer, value.Default);
        WriteExpr(writer, "when", value.When);
        WriteChildren(writer, value.Children, options);
        WriteActions(writer, value.Actions);
        WriteProperties(writer, "properties", value.Properties, options);
        WriteProperties(writer, "custom", value.Custom, options);
        WriteState(writer, value.State, value.StateTypes);
        WriteTriggers(writer, value.Triggers);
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
        if (element.ValueKind is not JsonValueKind.Array)
        {
            throw DocumentPath.Fail("children", new JsonException("children must be a JSON array."));
        }

        var children = new List<ComponentNode>();
        var index = 0;
        foreach (var child in element.EnumerateArray())
        {
            var segment = $"children[{index}]";
            if (child.ValueKind is not JsonValueKind.Object)
            {
                throw DocumentPath.Fail(segment, new JsonException("A child must be a JSON object."));
            }

            children.Add(DocumentPath.Read(segment, () => ReadObject(child)));
            index++;
        }

        return children;
    }

    private static void WriteString(Utf8JsonWriter writer, string name, string? value)
    {
        if (value is not null)
        {
            writer.WriteString(name, value);
        }
    }

    private static void WriteValue(Utf8JsonWriter writer, Expr? value)
    {
        if (value is null)
        {
            return;
        }

        writer.WritePropertyName("value");
        ExprJson.WriteValue(writer, value.Value);
    }

    private static void WriteItems(Utf8JsonWriter writer, Expr? items)
    {
        if (items is null)
        {
            return;
        }

        writer.WritePropertyName("items");
        ExprJson.WriteValue(writer, items.Value);
    }

    private static Expr ReadItems(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => new Path(RequiredString(element)),
            JsonValueKind.Object => ExprJson.Read(element),
            _ => throw new JsonException("items is a path or an expression."),
        };
    }

    private static void WriteKey(Utf8JsonWriter writer, Expr? key)
    {
        if (key is null)
        {
            return;
        }

        writer.WritePropertyName("key");
        ExprJson.Write(writer, key.Value);
    }

    private static void WriteExpr(Utf8JsonWriter writer, string name, Expr? value)
    {
        if (value is null)
        {
            return;
        }

        writer.WritePropertyName(name);
        ExprJson.Write(writer, value.Value);
    }

    private static void WriteDefault(Utf8JsonWriter writer, bool value)
    {
        if (value)
        {
            writer.WriteBoolean("default", true);
        }
    }

    private static void WriteChildren(
        Utf8JsonWriter writer,
        IReadOnlyList<ComponentNode> children,
        JsonSerializerOptions options)
    {
        if (children.Count is 0)
        {
            return;
        }

        writer.WritePropertyName("children");
        writer.WriteStartArray();
        foreach (var child in children)
        {
            WriteNode(writer, child, options);
        }

        writer.WriteEndArray();
    }

    private static void WriteActions(Utf8JsonWriter writer, IReadOnlyList<Action> actions)
    {
        if (actions.Count is 0)
        {
            return;
        }

        writer.WritePropertyName("actions");
        writer.WriteStartArray();
        foreach (var action in actions)
        {
            WriteAction(writer, action);
        }

        writer.WriteEndArray();
    }

    private static void WriteAction(Utf8JsonWriter writer, Action action)
    {
        writer.WriteStartObject();
        WriteString(writer, "source", action.Source);
        switch (action.Command)
        {
            case Popup popup:
                writer.WriteString("popup", popup.Name);
                break;
            case Intent intent:
                WriteIntent(writer, intent);
                break;
            case Navigate navigate:
                WriteNavigate(writer, navigate);
                break;
            case Store store:
                writer.WritePropertyName("set");
                writer.WriteStartObject();
                foreach (var assignment in store.Assignments)
                {
                    writer.WritePropertyName(assignment.StateKey);
                    ExprJson.Write(writer, assignment.Value);
                }

                writer.WriteEndObject();
                break;
            case Toggle toggle:
                writer.WriteString("toggle", toggle.StateKey);
                break;
            case Increment increment:
                WriteIncrement(writer, increment);
                break;
            case Submit submit:
                writer.WriteString("form", submit.Form);
                WriteFields(writer, submit.Fields);
                break;
            case Back:
                writer.WriteString("action", "back");
                break;
            case null:
                throw new JsonException("An action has no command.");
        }

        writer.WriteEndObject();
    }

    private static void WriteFields(Utf8JsonWriter writer, IReadOnlyList<string>? fields)
    {
        if (fields is null)
        {
            return;
        }

        writer.WritePropertyName("fields");
        writer.WriteStartArray();
        foreach (var field in fields)
        {
            writer.WriteStringValue(field);
        }

        writer.WriteEndArray();
    }

    private static void WriteProperties(
        Utf8JsonWriter writer,
        string name,
        IReadOnlyDictionary<string, PropertyValue>? properties,
        JsonSerializerOptions options)
    {
        if (properties is null || properties.Count is 0)
        {
            return;
        }

        writer.WritePropertyName(name);
        writer.WriteStartObject();
        foreach (var property in properties)
        {
            writer.WritePropertyName(property.Key);
            WriteProperty(writer, property.Value, options);
        }

        writer.WriteEndObject();
    }

    private static void WriteProperty(Utf8JsonWriter writer, PropertyValue value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case Literal literal:
                ExprJson.Write(writer, literal);
                break;
            case Expr expr:
                ExprJson.Write(writer, expr);
                break;
            case Thickness thickness:
                writer.WriteStartObject();
                writer.WriteNumber("left", thickness.Left);
                writer.WriteNumber("top", thickness.Top);
                writer.WriteNumber("right", thickness.Right);
                writer.WriteNumber("bottom", thickness.Bottom);
                writer.WriteEndObject();
                break;
            case Fields fields:
                WriteFields(writer, fields, options);
                break;
            case ComponentNode child:
                WriteNode(writer, child, options);
                break;
            case null:
                throw new JsonException("A property has no value.");
        }
    }

    private static void WriteFields(Utf8JsonWriter writer, Fields fields, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        foreach (var field in fields.Values)
        {
            writer.WritePropertyName(field.Key);
            WriteProperty(writer, field.Value, options);
        }

        writer.WriteEndObject();
    }

    private static void WriteIncrement(Utf8JsonWriter writer, Increment increment)
    {
        if (increment.Step == 1)
        {
            writer.WriteString("increment", increment.StateKey);
            return;
        }

        writer.WritePropertyName("increment");
        writer.WriteStartObject();
        writer.WriteString("key", increment.StateKey);
        writer.WriteNumber("by", increment.Step);
        writer.WriteEndObject();
    }

    private static void WriteState(
        Utf8JsonWriter writer,
        IReadOnlyDictionary<string, Literal>? state,
        IReadOnlyDictionary<string, string>? types)
    {
        if (state is null || state.Count is 0)
        {
            return;
        }

        writer.WritePropertyName("state");
        writer.WriteStartObject();
        foreach (var entry in state)
        {
            writer.WritePropertyName(entry.Key);
            if (types is not null && types.TryGetValue(entry.Key, out var kind))
            {
                writer.WriteStartObject();
                writer.WriteString("type", kind);
                writer.WritePropertyName("value");
                ExprJson.Write(writer, entry.Value);
                writer.WriteEndObject();
            }
            else
            {
                ExprJson.Write(writer, entry.Value);
            }
        }

        writer.WriteEndObject();
    }

    private static void WriteTriggers(Utf8JsonWriter writer, IReadOnlyDictionary<string, Command>? triggers)
    {
        if (triggers is null || triggers.Count is 0)
        {
            return;
        }

        writer.WritePropertyName("triggers");
        writer.WriteStartObject();
        foreach (var entry in triggers)
        {
            writer.WritePropertyName(entry.Key);
            WriteAction(writer, new Action(null, entry.Value));
        }

        writer.WriteEndObject();
    }

    private static Action ReadAction(JsonElement element)
    {
        if (element.ValueKind is not JsonValueKind.Object)
        {
            throw new JsonException("An action must be a JSON object.");
        }

        string? source = null;
        Command? command = null;
        Expr? url = null;
        var navigateUrl = false;
        var namedIntent = false;
        Presentation? presentation = null;
        IReadOnlyList<string>? fields = null;
        var sawFields = false;
        foreach (var property in element.EnumerateObject())
        {
            ReadActionField(
                property,
                ref source,
                ref command,
                ref url,
                ref navigateUrl,
                ref namedIntent,
                ref presentation,
                ref fields,
                ref sawFields);
        }

        command = FinishNavigate(command, url, navigateUrl);
        command = FinishIntent(command, namedIntent);
        command = WithPresentation(command, presentation);
        command = ApplyFields(command, fields, sawFields);
        return command is null
            ? throw new JsonException("An action needs a command.")
            : new Action(source, command.Value);
    }

    private static Command? ApplyFields(Command? command, IReadOnlyList<string>? fields, bool sawFields)
    {
        return command is Submit submit
            ? submit with { Fields = fields }
            : sawFields
                ? throw new JsonException("Action fields belong to a form.")
                : command;
    }

    private static Command One(Command? current, Command next)
    {
        return current is null
            ? next
            : throw new JsonException("An action has one command.");
    }

    private static void WriteNavigate(Utf8JsonWriter writer, Navigate navigate)
    {
        var hasPage = !string.IsNullOrEmpty(navigate.Page);
        var hasUrl = navigate.Url is not null;
        if (hasPage == hasUrl)
        {
            throw new JsonException(hasPage ? "An action has one command." : "navigate needs a page.");
        }

        if (navigate.Url is { } url)
        {
            writer.WriteString("action", "navigate");
            writer.WritePropertyName("url");
            ExprJson.Write(writer, url);
            WritePresentation(writer, navigate.Presentation);
            return;
        }

        writer.WritePropertyName("navigate");
        writer.WriteStartObject();
        writer.WriteString("page", navigate.Page);
        WritePresentation(writer, navigate.Presentation);
        writer.WriteEndObject();
    }

    private static void WritePresentation(Utf8JsonWriter writer, Presentation? presentation)
    {
        if (presentation is not { } value)
        {
            return;
        }

        writer.WriteString("presentation", Name(value));
    }

    private static Presentation ReadPresentation(string value)
    {
        return value switch
        {
            "push" => Presentation.Push,
            "sheet" => Presentation.Sheet,
            _ => throw new JsonException("presentation is push or sheet."),
        };
    }

    private static string Name(Presentation presentation)
    {
        return presentation switch
        {
            Presentation.Push => "push",
            Presentation.Sheet => "sheet",
            _ => throw new JsonException("presentation is push or sheet."),
        };
    }

    private static Command? WithPresentation(Command? command, Presentation? presentation)
    {
        return presentation is null
            ? command
            : command is Navigate navigate
                ? navigate with { Presentation = presentation }
                : throw new JsonException("presentation belongs to a navigate action.");
    }

    private static void ReadActionField(
        JsonProperty property,
        ref string? source,
        ref Command? command,
        ref Expr? url,
        ref bool navigateUrl,
        ref bool namedIntent,
        ref Presentation? presentation,
        ref IReadOnlyList<string>? fields,
        ref bool sawFields)
    {
        switch (property.Name)
        {
            case "source":
                source = RequiredString(property.Value);
                break;
            case "popup":
                command = One(command, new Popup(RequiredString(property.Value)));
                break;
            case "intent":
                command = One(command, ReadIntent(property.Value));
                break;
            case "navigate":
                command = One(command, ReadNavigate(property.Value));
                break;
            case "set":
                command = One(command, ReadSet(property.Value));
                break;
            case "toggle":
                command = One(command, new Toggle(RequiredString(property.Value)));
                break;
            case "increment":
                command = One(command, ReadIncrement(property.Value));
                break;
            case "form":
                command = One(command, new Submit(RequiredString(property.Value), null));
                break;
            case "fields":
                fields = ReadStrings(property.Value);
                sawFields = true;
                break;
            case "url":
                url = ExprJson.Read(property.Value);
                break;
            case "presentation":
                presentation = ReadPresentation(RequiredString(property.Value));
                break;
            case "action":
                ReadActionName(property.Value, ref command, ref navigateUrl, ref namedIntent);
                break;
            default:
                throw new JsonException($"Unknown action field '{property.Name}'.");
        }
    }

    private static void WriteIntent(Utf8JsonWriter writer, Intent intent)
    {
        writer.WriteString("action", "intent");
        writer.WritePropertyName("intent");
        writer.WriteStartObject();
        writer.WriteString("name", intent.Name);
        if (intent.Value is { } value)
        {
            writer.WritePropertyName("value");
            ExprJson.Write(writer, value);
        }

        writer.WriteEndObject();
    }

    private static Intent ReadIntent(JsonElement element)
    {
        if (element.ValueKind is not JsonValueKind.Object)
        {
            throw new JsonException("intent is an object with a name.");
        }

        string? name = null;
        Expr? value = null;
        foreach (var property in element.EnumerateObject())
        {
            switch (property.Name)
            {
                case "name":
                    name = RequiredString(property.Value);
                    break;
                case "value":
                    value = ExprJson.Read(property.Value);
                    break;
                default:
                    throw new JsonException($"Unknown intent field '{property.Name}'.");
            }
        }

        return name is null
            ? throw new JsonException("intent needs a name.")
            : new Intent(name, value);
    }

    private static Command? FinishIntent(Command? command, bool namedIntent)
    {
        return !namedIntent
            ? command is Intent
                ? throw new JsonException("An intent belongs to an intent action.")
                : command
            : command is Intent
                ? command
                : command is null
                    ? throw new JsonException("intent needs a name.")
                    : throw new JsonException("An action has one command.");
    }

    private static void ReadActionName(JsonElement element, ref Command? command, ref bool navigateUrl, ref bool namedIntent)
    {
        var name = RequiredString(element);
        if (name is "back")
        {
            command = One(command, new Back());
            return;
        }

        if (name is "navigate")
        {
            if (navigateUrl || namedIntent || command is not null)
            {
                throw new JsonException("An action has one command.");
            }

            navigateUrl = true;
            return;
        }

        if (name is "intent")
        {
            if (namedIntent || navigateUrl)
            {
                throw new JsonException("An action has one command.");
            }

            namedIntent = true;
            return;
        }

        throw new JsonException("The only action names are back, navigate, and intent.");
    }

    private static Command? FinishNavigate(Command? command, Expr? url, bool navigateUrl)
    {
        return !navigateUrl
            ? url is not null
                ? throw new JsonException("A url belongs to a navigate action.")
                : command
            : command is not null
                ? throw new JsonException("An action has one command.")
                : url is null
                    ? throw new JsonException("navigate needs a url.")
                    : new Navigate(Url: url);
    }

    private static Navigate ReadNavigate(JsonElement element)
    {
        if (element.ValueKind is not JsonValueKind.Object)
        {
            throw new JsonException("navigate is an object with a page.");
        }

        string? page = null;
        Presentation? presentation = null;
        foreach (var property in element.EnumerateObject())
        {
            switch (property.Name)
            {
                case "page":
                    page = RequiredString(property.Value);
                    break;
                case "presentation":
                    presentation = ReadPresentation(RequiredString(property.Value));
                    break;
                default:
                    throw new JsonException($"Unknown navigate field '{property.Name}'.");
            }
        }

        return page is null
            ? throw new JsonException("navigate needs a page.")
            : new Navigate(page, Presentation: presentation);
    }

    private static Store ReadSet(JsonElement element)
    {
        if (element.ValueKind is not JsonValueKind.Object)
        {
            throw new JsonException("set is an object of state keys.");
        }

        var assignments = new List<Assignment>();
        foreach (var property in element.EnumerateObject())
        {
            assignments.Add(new Assignment(property.Name, ExprJson.Read(property.Value)));
        }

        return assignments.Count is 0
            ? throw new JsonException("set needs a key.")
            : new Store(assignments);
    }

    private static Increment ReadIncrement(JsonElement element)
    {
        if (element.ValueKind is JsonValueKind.String)
        {
            return new Increment(RequiredString(element), 1);
        }

        if (element.ValueKind is not JsonValueKind.Object)
        {
            throw new JsonException("increment is a key or an object.");
        }

        string? key = null;
        double by = 1;
        foreach (var property in element.EnumerateObject())
        {
            switch (property.Name)
            {
                case "key":
                    key = RequiredString(property.Value);
                    break;
                case "by":
                    by = property.Value.ValueKind is JsonValueKind.Number
                        ? property.Value.GetDouble()
                        : throw new JsonException("increment by is a number.");
                    break;
                default:
                    throw new JsonException($"Unknown increment field '{property.Name}'.");
            }
        }

        return string.IsNullOrEmpty(key)
            ? throw new JsonException("increment needs a key.")
            : new Increment(key, by);
    }

    private static List<string> ReadStrings(JsonElement element)
    {
        if (element.ValueKind is not JsonValueKind.Array)
        {
            throw new JsonException("fields must be a JSON array.");
        }

        var fields = new List<string>();
        foreach (var field in element.EnumerateArray())
        {
            fields.Add(RequiredString(field));
        }

        return fields;
    }

    private static Dictionary<string, PropertyValue>? ReadProperties(JsonElement element) => ReadPropertyMap(element, "properties");

    private static Dictionary<string, PropertyValue>? ReadCustom(JsonElement element) => ReadPropertyMap(element, "custom");

    private static Dictionary<string, PropertyValue>? ReadPropertyMap(JsonElement element, string field)
    {
        if (element.ValueKind is not JsonValueKind.Object)
        {
            throw DocumentPath.Fail(field, new JsonException($"{field} must be a JSON object."));
        }

        var properties = new Dictionary<string, PropertyValue>(StringComparer.Ordinal);
        foreach (var property in element.EnumerateObject())
        {
            properties[property.Name] = DocumentPath.Read(
                $"{field}.{property.Name}",
                () => ReadProperty(property.Name, property.Value));
        }

        return properties.Count is 0 ? null : properties;
    }

    private static PropertyValue ReadProperty(JsonElement element) => ReadProperty(null, element);

    private static PropertyValue ReadProperty(string? name, JsonElement element) => ReadComponent(name, element) ?? ReadStored(element);

    private static PropertyValue? ReadComponent(string? name, JsonElement element)
    {
        return name is null
            || !ComponentProperty(name)
            || element.ValueKind is not JsonValueKind.Object
            || IsExpression(element)
            ? (PropertyValue?)null
            : element.TryGetProperty("name", out var title) && title.ValueKind is JsonValueKind.String
                ? (PropertyValue)ReadObject(element)
                : throw new JsonException($"Property '{name}' needs a component.");
    }

    private static PropertyValue ReadStored(JsonElement element)
    {
        return TryReadThickness(element, out var thickness)
            ? thickness
            : element.ValueKind switch
            {
                JsonValueKind.String or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False =>
                    ReadLiteral(element),
                JsonValueKind.Object => IsExpression(element) ? (PropertyValue)ExprJson.Read(element) : ReadFields(element),
                _ => throw new JsonException("A property must be a literal, a thickness, an object, a component, or an expression."),
            };
    }

    private static bool ComponentProperty(string name) =>
        name is "header" or "footer" or "emptyView" or "indicatorTemplate";

    private static PropertyValue ReadLiteral(JsonElement element)
    {
        return ExprJson.Read(element) is Literal literal
            ? literal
            : throw new JsonException("A property literal is a string, a number, or a boolean.");
    }

    private static bool IsExpression(JsonElement element)
    {
        var count = 0;
        string? name = null;
        foreach (var property in element.EnumerateObject())
        {
            count++;
            name = property.Name;
            if (count > 1)
            {
                return false;
            }
        }

        return count == 1 && name is not null && ExprJson.IsOpcode(name);
    }

    private static Fields ReadFields(JsonElement element)
    {
        var fields = new Dictionary<string, PropertyValue>(StringComparer.Ordinal);
        foreach (var property in element.EnumerateObject())
        {
            fields.Add(property.Name, ReadProperty(property.Value));
        }

        return new Fields(fields);
    }

    private static bool TryReadThickness(JsonElement element, out Thickness thickness)
    {
        thickness = null!;
        if (element.ValueKind is not JsonValueKind.Object
            || element.GetPropertyCount() is not 4
            || !element.TryGetProperty("left", out var left)
            || !element.TryGetProperty("top", out var top)
            || !element.TryGetProperty("right", out var right)
            || !element.TryGetProperty("bottom", out var bottom)
            || left.ValueKind is not JsonValueKind.Number
            || top.ValueKind is not JsonValueKind.Number
            || right.ValueKind is not JsonValueKind.Number
            || bottom.ValueKind is not JsonValueKind.Number)
        {
            return false;
        }

        thickness = new Thickness(left.GetDouble(), top.GetDouble(), right.GetDouble(), bottom.GetDouble());
        return true;
    }

    private static (Dictionary<string, Literal>? Values, Dictionary<string, string>? Types) ReadState(JsonElement element)
    {
        if (element.ValueKind is not JsonValueKind.Object)
        {
            throw new JsonException("state must be a JSON object.");
        }

        var state = new Dictionary<string, Literal>(StringComparer.Ordinal);
        Dictionary<string, string>? types = null;
        foreach (var property in element.EnumerateObject())
        {
            var (literal, kind) = ReadStateLiteral(property.Value);
            state[property.Name] = literal;
            if (kind is null)
            {
                continue;
            }

            types ??= [with(StringComparer.Ordinal)];
            types[property.Name] = kind;
        }

        return (state.Count is 0 ? null : state, types);
    }

    private static (Literal Literal, string? Kind) ReadStateLiteral(JsonElement element)
    {
        if (!IsTagged(element))
        {
            return ExprJson.Read(element) is Literal plain
                ? (plain, null)
                : throw new JsonException("Screen state holds literals.");
        }

        Literal? literal = null;
        string? kind = null;
        foreach (var property in element.EnumerateObject())
        {
            switch (property.Name)
            {
                case "value":
                    literal = ExprJson.Read(property.Value) is Literal value
                        ? value
                        : throw new JsonException("Screen state holds literals.");
                    break;
                case "type":
                    kind = RequiredString(property.Value);
                    break;
                default:
                    throw new JsonException($"Unknown state field '{property.Name}'.");
            }
        }

        return literal is { } stored
            ? (stored, kind)
            : throw new JsonException("A typed state key needs a value.");
    }

    private static bool IsTagged(JsonElement element)
    {
        if (element.ValueKind is not JsonValueKind.Object)
        {
            return false;
        }

        var tagged = false;
        foreach (var property in element.EnumerateObject())
        {
            if (property.Name is not ("type" or "value"))
            {
                return false;
            }

            tagged = true;
        }

        return tagged;
    }

    private static Dictionary<string, Command>? ReadTriggers(JsonElement element)
    {
        if (element.ValueKind is not JsonValueKind.Object)
        {
            throw new JsonException("triggers must be a JSON object.");
        }

        var triggers = new Dictionary<string, Command>(StringComparer.Ordinal);
        foreach (var property in element.EnumerateObject())
        {
            var action = ReadAction(property.Value);
            if (!string.IsNullOrEmpty(action.Source))
            {
                throw new JsonException("A trigger has no source.");
            }

            triggers[property.Name] = action.Command;
        }

        return triggers.Count is 0 ? null : triggers;
    }

    private static bool ReadDefault(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => throw new JsonException("default must be a boolean."),
        };
    }

    private static string RequiredString(JsonElement element)
    {
        return element.ValueKind is JsonValueKind.String && element.GetString() is { Length: > 0 } value
            ? value
            : throw new JsonException("Expected a non-empty string.");
    }

    private static List<Action> ReadActions(JsonElement element)
    {
        if (element.ValueKind is not JsonValueKind.Array)
        {
            throw DocumentPath.Fail("actions", new JsonException("actions must be a JSON array."));
        }

        var actions = new List<Action>();
        var index = 0;
        foreach (var item in element.EnumerateArray())
        {
            actions.Add(DocumentPath.Read($"actions[{index}]", () => ReadAction(item)));
            index++;
        }

        return actions;
    }

    private sealed class Draft
    {
        public string? Name { get; set; }

        public string? Title { get; set; }

        public string? Id { get; set; }

        public Expr? Value { get; set; }

        public Expr? Items { get; set; }

        public Expr? Key { get; set; }

        public Expr? Case { get; set; }

        public bool Default { get; set; }

        public Expr? When { get; set; }

        public IReadOnlyList<ComponentNode> Children { get; set; } = [];

        public IReadOnlyList<Action> Actions { get; set; } = [];

        public IReadOnlyDictionary<string, PropertyValue>? Properties { get; set; }

        public IReadOnlyDictionary<string, PropertyValue>? Custom { get; set; }

        public IReadOnlyDictionary<string, Literal>? State { get; set; }

        public IReadOnlyDictionary<string, string>? StateTypes { get; set; }

        public IReadOnlyDictionary<string, Command>? Triggers { get; set; }

        public void Read(JsonProperty property)
        {
            switch (property.Name)
            {
                case "name":
                    Name = property.Value.ValueKind is JsonValueKind.String ? property.Value.GetString() : null;
                    break;
                case "title":
                    Title = DocumentPath.Read("title", () => RequiredString(property.Value));
                    break;
                case "id":
                    Id = DocumentPath.Read("id", () => RequiredString(property.Value));
                    break;
                case "value":
                    Value = DocumentPath.Read("value", () => ExprJson.ReadValue(property.Value));
                    break;
                case "items":
                    Items = DocumentPath.Read("items", () => ReadItems(property.Value));
                    break;
                case "key":
                    Key = DocumentPath.Read("key", () => ExprJson.Read(property.Value));
                    break;
                case "case":
                    Case = DocumentPath.Read("case", () => ExprJson.Read(property.Value));
                    break;
                case "default":
                    Default = DocumentPath.Read("default", () => ReadDefault(property.Value));
                    break;
                case "when":
                    When = DocumentPath.Read("when", () => ExprJson.Read(property.Value));
                    break;
                case "children":
                    Children = ReadChildren(property.Value);
                    break;
                case "actions":
                    Actions = ReadActions(property.Value);
                    break;
                case "properties":
                    Properties = ReadProperties(property.Value);
                    break;
                case "custom":
                    Custom = ReadCustom(property.Value);
                    break;
                case "state":
                    var bag = DocumentPath.Read("state", () => ReadState(property.Value));
                    State = bag.Values;
                    StateTypes = bag.Types;
                    break;
                case "triggers":
                    Triggers = DocumentPath.Read("triggers", () => ReadTriggers(property.Value));
                    break;
            }
        }

        public ComponentNode ToNode()
        {
            return new ComponentNode
            {
                Name = Name ?? "",
                Title = Title,
                Id = Id,
                Value = Value,
                Items = Items,
                Key = Key,
                Case = Case,
                Default = Default,
                When = When,
                Children = Children,
                Actions = Actions,
                Properties = Properties,
                Custom = Custom,
                State = State,
                StateTypes = StateTypes,
                Triggers = Triggers,
            };
        }
    }
}
