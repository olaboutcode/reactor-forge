using System.Text.Json;
using System.Text.Json.Nodes;
using ReactorForge.Document;
using ReactorForge.Document.Internals;

namespace ReactorForge.Motion.DSL.Internals;

/// <summary>
/// Reads and writes the <c>motions</c> array and a button's <c>player</c> call. The core document leaves both unread.
/// </summary>
internal static partial class MotionJson
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerOptions.Web);

    internal static ComponentNode Read(string json)
    {
        var node = JsonSerializer.Deserialize<ComponentNode>(json, Json)
            ?? throw new JsonException("A Reactor.Forge component must be a JSON object.");
        Attach(node, json);
        return node;
    }

    internal static ForgeDocument ReadDocument(string json)
    {
        var document = JsonSerializer.Deserialize<ForgeDocument>(json, Json)
            ?? throw new JsonException("A Reactor.Forge document must be a JSON object.");
        Attach(document, json);
        return document;
    }

    internal static void Attach(ForgeDocument document, string json)
    {
        ArgumentNullException.ThrowIfNull(document);
        var root = ParseObject(json, "A Reactor.Forge document must be a JSON object.");
        AttachMap(document.Components, root["components"] as JsonObject);
        AttachMap(document.Pages, root["pages"] as JsonObject);
    }

    internal static void Attach(ComponentNode node, string json) =>
        AttachNode(node, ParseObject(json, "A Reactor.Forge component must be a JSON object."));

    internal static string Write(ComponentNode node)
    {
        var root = ParseObject(JsonSerializer.Serialize(node, Json), "A Reactor.Forge component must be a JSON object.");
        Splice(node, root);
        return root.ToJsonString(Json);
    }

    internal static string Write(ForgeDocument document)
    {
        var root = ParseObject(document.StructureJson(), "A Reactor.Forge document must be a JSON object.");
        SpliceMap(document.Components, root["components"] as JsonObject);
        SpliceMap(document.Pages, root["pages"] as JsonObject);
        var body = root.ToJsonString(JsonSerializerOptions.Web);
        return DocumentVersion.WithVersion(DocumentVersion.Hash(body), body);
    }

    private static JsonObject ParseObject(string json, string message) =>
        JsonNode.Parse(json) as JsonObject ?? throw new JsonException(message);

    private static void AttachMap(IReadOnlyDictionary<string, ComponentNode> nodes, JsonObject? json)
    {
        if (nodes.Count == 0)
        {
            return;
        }

        if (json is null)
        {
            throw new JsonException("A document map is missing.");
        }

        foreach (var entry in nodes)
        {
            if (json[entry.Key] is not JsonObject node)
            {
                throw new JsonException($"The document has no entry '{entry.Key}'.");
            }

            AttachNode(entry.Value, node);
        }
    }

    private static void AttachNode(ComponentNode node, JsonObject json)
    {
        MotionTable.Set(node, json.ContainsKey("motions") ? ReadMotions(json["motions"]) : []);
        PlayerTable.Set(node, json.ContainsKey("player") ? ReadPlayer(json["player"]) : null);
        if (node.Children.Count == 0)
        {
            return;
        }

        var children = Children(json, node.Children.Count);
        for (var index = 0; index < node.Children.Count; index++)
        {
            AttachNode(node.Children[index], children[index]);
        }
    }

    private static void SpliceMap(IReadOnlyDictionary<string, ComponentNode> nodes, JsonObject? json)
    {
        if (nodes.Count == 0)
        {
            return;
        }

        if (json is null)
        {
            throw new JsonException("A document map is missing.");
        }

        foreach (var entry in nodes)
        {
            if (json[entry.Key] is not JsonObject node)
            {
                throw new JsonException($"The document has no entry '{entry.Key}'.");
            }

            Splice(entry.Value, node);
        }
    }

    private static void Splice(ComponentNode node, JsonObject json)
    {
        var motions = MotionTable.Get(node);
        if (motions.Count > 0)
        {
            json["motions"] = WriteMotions(motions);
        }

        if (PlayerTable.Get(node) is { } call)
        {
            json["player"] = WritePlayer(call);
        }

        if (node.Children.Count == 0)
        {
            return;
        }

        var children = Children(json, node.Children.Count);
        for (var index = 0; index < node.Children.Count; index++)
        {
            Splice(node.Children[index], children[index]);
        }
    }

    private static JsonObject[] Children(JsonObject json, int count)
    {
        if (json["children"] is not JsonArray children || children.Count != count)
        {
            throw new JsonException("children do not match the document.");
        }

        var objects = new JsonObject[count];
        for (var index = 0; index < count; index++)
        {
            objects[index] = children[index] as JsonObject ?? throw new JsonException("A child must be a JSON object.");
        }

        return objects;
    }

    private static List<Motion> ReadMotions(JsonNode? value)
    {
        if (value is not JsonArray array)
        {
            throw new JsonException("motions must be a JSON array.");
        }

        var motions = new List<Motion>(array.Count);
        foreach (var item in array)
        {
            motions.Add(item is JsonObject motion
                ? ReadMotion(motion)
                : throw new JsonException("A motion must be a JSON object."));
        }

        return motions;
    }

    private static Motion ReadMotion(JsonObject motion)
    {
        string? target = null;
        string? id = null;
        IReadOnlyList<Step> steps = [];
        Timeline? timeline = null;
        foreach (var property in motion)
        {
            switch (property.Key)
            {
                case "id":
                    id = ReadName(property.Value, property.Key);
                    break;
                case "target":
                    target = ReadName(property.Value, property.Key);
                    break;
                case "steps":
                    steps = ReadSteps(property.Value);
                    break;
                case "timeline":
                    timeline = ReadTimeline(property.Value);
                    break;
                default:
                    throw new JsonException($"Motion has an unknown field '{property.Key}'.");
            }
        }

        return new Motion(target, steps, timeline, id);
    }

    private static PlayerCall ReadPlayer(JsonNode? value)
    {
        var item = Object(value, "player");
        if (item.Count != 1)
        {
            throw new JsonException("player has one call.");
        }

        foreach (var property in item)
        {
            return PlayerCall.Known(property.Key)
                ? new PlayerCall(property.Key, ReadName(property.Value, property.Key))
                : throw new JsonException($"Motion has an unknown player call '{property.Key}'.");
        }

        throw new JsonException("player has one call.");
    }

    private static JsonObject WritePlayer(PlayerCall call) => new()
    {
        [call.Method] = call.Id,
    };

    private static List<Step> ReadSteps(JsonNode? value)
    {
        if (value is not JsonArray array)
        {
            throw new JsonException("steps must be a JSON array.");
        }

        var steps = new List<Step>(array.Count);
        foreach (var item in array)
        {
            steps.Add(item is JsonObject step
                ? ReadStep(step)
                : throw new JsonException("A motion step must be a JSON object."));
        }

        return steps;
    }

    private static Step ReadStep(JsonObject step)
    {
        if (step.Count != 1)
        {
            throw new JsonException("A motion step has one call.");
        }

        foreach (var property in step)
        {
            return ReadCall(property.Key, property.Value);
        }

        throw new JsonException("A motion step has one call.");
    }

    private static Step ReadCall(string name, JsonNode? value) => name switch
    {
        "fadeIn" or "fadeOut" or "slideIn" or "slideOut" or "scaleIn" or "scaleOut" or "perspective"
            or "opacity" or "translate" or "translateX" or "translateY" or "anchorX" or "anchorY"
            or "scale" or "scaleX" or "scaleY" or "rotate" or "rotateX" or "rotateY"
            => ReadTrack(name, value),
        "withDuration" or "withDelay" or "withEasing" or "withRate" or "withReduceMotion" or "repeat" or "yoyo"
            or "stagger" or "withSpring" or "settle" or "withPose" or "fromPlace" or "withColorSpace"
            => ReadTiming(name, value),
        "then" or "add" or "and" or "keyframes" => ReadSequence(name, value),
        "path" or "backgroundColor" or "width" or "height" or "widthToContent" or "heightToContent" or "cornerRadius"
            => ReadPaint(name, value),
        _ => throw new JsonException($"Motion has an unknown call '{name}'."),
    };

    private static Step Flag(JsonNode? value, string name, Func<Step> create) =>
        value is JsonValue scalar && scalar.TryGetValue(out bool flag) && flag
            ? create()
            : throw new JsonException($"{name} must be true.");

    private static Step ReadSlide(JsonNode? value, bool inbound)
    {
        var name = inbound ? "slideIn" : "slideOut";
        var item = Object(value, name);
        var edgeName = inbound ? "from" : "to";
        Known(item, name, edgeName, "distance");
        var edge = Edge(ReadString(Required(item, edgeName, name), edgeName));
        var distance = item.ContainsKey("distance") ? ReadDouble(item["distance"], "distance") : 24;
        return inbound ? new SlideIn(edge, distance) : new SlideOut(edge, distance);
    }

    private static double ReadScale(JsonNode? value, string name, double fallback) =>
        value is JsonValue scalar && scalar.TryGetValue(out bool flag)
            ? flag ? fallback : throw new JsonException($"{name} must be true or a number.")
            : ReadDouble(value, name);

    private static Translate ReadTranslate(JsonNode? value)
    {
        var item = Object(value, "translate");
        if (item.ContainsKey("x") || item.ContainsKey("y"))
        {
            Known(item, "translate", "x", "y");
            return new Translate(null, null, ReadDouble(Required(item, "x", "translate"), "x"), ReadDouble(Required(item, "y", "translate"), "y"));
        }

        Known(item, "translate", "fromX", "fromY", "toX", "toY");
        return new Translate(
            ReadDouble(Required(item, "fromX", "translate"), "fromX"),
            ReadDouble(Required(item, "fromY", "translate"), "fromY"),
            ReadDouble(Required(item, "toX", "translate"), "toX"),
            ReadDouble(Required(item, "toY", "translate"), "toY"));
    }

    private static Step ReadAxis(JsonNode? value, string name, Func<double?, double, Step> create)
    {
        if (value is not JsonObject pair)
        {
            return create(null, ReadDouble(value, name));
        }

        Known(pair, name, "from", "to");
        var to = ReadDouble(Required(pair, "to", name), "to");
        double? from = pair.ContainsKey("from") ? ReadDouble(pair["from"], "from") : null;
        return create(from, to);
    }

    private static Step ReadEasing(JsonNode? value)
    {
        if (value is JsonValue scalar && scalar.TryGetValue(out string? name) && name is not null)
        {
            return IsEasing(name) ? new WithEasing(name) : throw new JsonException($"No easing is named '{name}'.");
        }

        var item = Object(value, "withEasing");
        Known(item, "withEasing", "cubicBezier");
        var points = item["cubicBezier"] as JsonArray;
        return points is { Count: 4 }
            ? new CubicBezier(
            ReadDouble(points[0], "cubicBezier"),
            ReadDouble(points[1], "cubicBezier"),
            ReadDouble(points[2], "cubicBezier"),
            ReadDouble(points[3], "cubicBezier"))
            : throw new JsonException("cubicBezier needs four numbers.");
    }

    private static Stagger ReadStagger(JsonNode? value)
    {
        var item = Object(value, "stagger");
        Known(item, "stagger", "step", "from", "columns", "rows");
        var step = ReadUint(Required(item, "step", "stagger"), "step");
        var from = item.ContainsKey("from") ? Origin(ReadString(item["from"], "from")) : StaggerFrom.Start;
        int? columns = item.ContainsKey("columns") ? ReadInt(item["columns"], "columns") : null;
        int? rows = item.ContainsKey("rows") ? ReadInt(item["rows"], "rows") : null;
        return columns is null != rows is null || columns is < 1 || rows is < 1
            ? throw new JsonException("A stagger grid needs columns and rows.")
            : new Stagger(step, from, columns, rows);
    }

    private static Then ReadThen(JsonNode? value)
    {
        var item = Object(value, "then");
        Known(item, "then", "id", "target", "offset", "steps", "timeline");
        var (name, index) = ReadTarget(item);
        var offset = item.ContainsKey("offset") ? ReadInt(item["offset"], "offset") : 0;
        return new Then(Child(item), ReadOptionalName(item, "id"), name, offset, index);
    }

    private static Add ReadAdd(JsonNode? value)
    {
        var item = Object(value, "add");
        Known(item, "add", "at", "id", "target", "steps", "timeline");
        var at = item.ContainsKey("at") ? ReadUint(item["at"], "at") : 0;
        var (name, index) = ReadTarget(item);
        return new Add(Child(item), at, ReadOptionalName(item, "id"), name, index);
    }

    private static And ReadAnd(JsonNode? value)
    {
        var item = Object(value, "and");
        Known(item, "and", "steps", "timeline");
        return new And(Child(item));
    }

    private static Motion Child(JsonObject item) =>
        new(null, item.ContainsKey("steps") ? ReadSteps(item["steps"]) : [], item.ContainsKey("timeline") ? ReadTimeline(item["timeline"]) : null);

    private static JsonArray WriteMotions(IReadOnlyList<Motion> motions)
    {
        var array = new JsonArray();
        for (var index = 0; index < motions.Count; index++)
        {
            array.Add(WriteMotion(motions[index]));
        }

        return array;
    }

    private static JsonObject WriteMotion(Motion motion)
    {
        var item = new JsonObject();
        if (motion.Id is not null)
        {
            item["id"] = motion.Id;
        }

        if (motion.Target is not null)
        {
            item["target"] = motion.Target;
        }

        if (motion.Timeline is { } timeline)
        {
            item["timeline"] = WriteTimeline(timeline);
        }

        if (motion.Steps.Count > 0)
        {
            item["steps"] = WriteSteps(motion.Steps);
        }

        return item;
    }

    private static JsonArray WriteSteps(IReadOnlyList<Step> steps)
    {
        var array = new JsonArray();
        for (var index = 0; index < steps.Count; index++)
        {
            array.Add(WriteStep(steps[index]));
        }

        return array;
    }

    private static JsonObject WriteStep(Step step) => new()
    {
        [CallName(step)] = CallValue(step),
    };

    private static string CallName(Step step) => step switch
    {
        FadeIn => "fadeIn",
        FadeOut => "fadeOut",
        SlideIn => "slideIn",
        SlideOut => "slideOut",
        ScaleIn => "scaleIn",
        ScaleOut => "scaleOut",
        Opacity => "opacity",
        Translate => "translate",
        TranslateX => "translateX",
        TranslateY => "translateY",
        AnchorX => "anchorX",
        AnchorY => "anchorY",
        Scale => "scale",
        ScaleX => "scaleX",
        ScaleY => "scaleY",
        Rotate => "rotate",
        RotateX => "rotateX",
        RotateY => "rotateY",
        Perspective => "perspective",
        WithDuration => "withDuration",
        WithDelay => "withDelay",
        WithEasing or CubicBezier => "withEasing",
        WithRate => "withRate",
        WithReduceMotion => "withReduceMotion",
        Repeat => "repeat",
        Yoyo => "yoyo",
        Stagger => "stagger",
        Then => "then",
        Add => "add",
        And => "and",
        WithSpring => "withSpring",
        Settle => "settle",
        WithPose => "withPose",
        FromPlace => "fromPlace",
        WithColorSpace => "withColorSpace",
        Path => "path",
        BackgroundColor or ColorFrames => "backgroundColor",
        Width or Frames { Call: "width" } => "width",
        Height or Frames { Call: "height" } => "height",
        WidthToContent => "widthToContent",
        HeightToContent => "heightToContent",
        CornerRadius or RadiusFrames => "cornerRadius",
        Frames frames => frames.Call,
        Keyframes => "keyframes",
        _ => throw new JsonException("Motion has an unknown call."),
    };

    private static JsonNode CallValue(Step step) => step switch
    {
        FadeIn or FadeOut => JsonValue.Create(true)!,
        SlideIn slide => SlideValue("from", EdgeName(slide.From), slide.Distance),
        SlideOut slide => SlideValue("to", EdgeName(slide.To), slide.Distance),
        ScaleIn scale => JsonValue.Create(scale.From)!,
        ScaleOut scale => JsonValue.Create(scale.To)!,
        Opacity opacity => Span(opacity.From, opacity.To),
        Translate move => Move(move),
        TranslateX axis => Span(axis.From, axis.To),
        TranslateY axis => Span(axis.From, axis.To),
        AnchorX axis => Span(axis.From, axis.To),
        AnchorY axis => Span(axis.From, axis.To),
        Scale axis => Span(axis.From, axis.To),
        ScaleX axis => Span(axis.From, axis.To),
        ScaleY axis => Span(axis.From, axis.To),
        Rotate axis => Span(axis.From, axis.To),
        RotateX axis => Span(axis.From, axis.To),
        RotateY axis => Span(axis.From, axis.To),
        Perspective perspective => JsonValue.Create(perspective.Entry)!,
        WithDuration duration => JsonValue.Create(duration.Milliseconds)!,
        WithDelay delay => JsonValue.Create(delay.Milliseconds)!,
        WithEasing easing => JsonValue.Create(easing.Name)!,
        CubicBezier curve => new JsonObject { ["cubicBezier"] = new JsonArray(curve.X1, curve.Y1, curve.X2, curve.Y2) },
        WithRate rate => JsonValue.Create(rate.Rate)!,
        WithReduceMotion reduce => JsonValue.Create(reduce.Enabled)!,
        Repeat repeat => JsonValue.Create(repeat.Count)!,
        Yoyo yoyo => JsonValue.Create(yoyo.Enabled)!,
        Stagger stagger => StaggerValue(stagger),
        Then then => BeatValue(then.Next, then.Id, then.Target, then.Index, then.Offset, null),
        Add add => BeatValue(add.Child, add.Id, add.Target, add.Index, null, add.At),
        And merge => BeatValue(merge.Other, null, null, null, null, null),
        WithSpring spring => WriteSpringCall(spring.Spring, spring.Velocity),
        Settle settle => WriteSpringCall(settle.Spring, settle.Velocity),
        WithPose or FromPlace => JsonValue.Create(true)!,
        WithColorSpace space => JsonValue.Create(SpaceName(space.Space))!,
        Path path => WritePath(path),
        BackgroundColor color => ColorValue(color),
        ColorFrames colors => WriteStops(colors.Stops, static value => JsonValue.Create(value)!),
        Width width => Span(width.From, width.To),
        Height height => Span(height.From, height.To),
        WidthToContent width => JsonValue.Create(width.From)!,
        HeightToContent height => JsonValue.Create(height.From)!,
        CornerRadius radius => WriteCorner(radius),
        RadiusFrames radii => WriteStops(radii.Stops, WriteRadius),
        Frames frames => WriteStops(frames.Stops, static value => JsonValue.Create(value)!),
        Keyframes frames => WriteKeyframes(frames),
        _ => throw new JsonException("Motion has an unknown call."),
    };

    private static JsonObject SlideValue(string edge, string name, double distance) => new()
    {
        [edge] = name,
        ["distance"] = distance,
    };

    private static JsonNode Span(double? from, double to) =>
        from is double origin
            ? new JsonObject { ["from"] = origin, ["to"] = to }
            : JsonValue.Create(to)!;

    private static JsonObject Move(Translate move) =>
        move.FromX is double fromX && move.FromY is double fromY
            ? new JsonObject { ["fromX"] = fromX, ["fromY"] = fromY, ["toX"] = move.X, ["toY"] = move.Y }
            : new JsonObject { ["x"] = move.X, ["y"] = move.Y };

    private static JsonObject StaggerValue(Stagger stagger)
    {
        var item = new JsonObject
        {
            ["step"] = stagger.StepMilliseconds,
            ["from"] = OriginName(stagger.From),
        };
        if (stagger.Columns is int columns && stagger.Rows is int rows)
        {
            item["columns"] = columns;
            item["rows"] = rows;
        }

        return item;
    }

    private static JsonObject BeatValue(Motion motion, string? id, string? target, int? index, int? offset, uint? at)
    {
        var item = new JsonObject();
        if (at is uint start)
        {
            item["at"] = start;
        }

        if (id is not null)
        {
            item["id"] = id;
        }

        if (index is int bind)
        {
            item["target"] = bind;
        }
        else if (target is not null)
        {
            item["target"] = target;
        }

        if (offset is int gap && gap != 0)
        {
            item["offset"] = gap;
        }

        if (motion.Timeline is { } timeline)
        {
            item["timeline"] = WriteTimeline(timeline);
        }

        if (motion.Steps.Count > 0)
        {
            item["steps"] = WriteSteps(motion.Steps);
        }

        return item;
    }

    private static void Known(JsonObject item, string name, params string[] keys)
    {
        foreach (var property in item)
        {
            var found = false;
            for (var index = 0; index < keys.Length; index++)
            {
                if (string.Equals(property.Key, keys[index], StringComparison.Ordinal))
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                throw new JsonException($"{name} has an unknown field '{property.Key}'.");
            }
        }
    }

    private static JsonNode Required(JsonObject item, string field, string name) =>
        item[field] ?? throw new JsonException($"{name} needs {field}.");

    private static JsonObject Object(JsonNode? value, string name) =>
        value as JsonObject ?? throw new JsonException($"{name} must be a JSON object.");

    private static string ReadString(JsonNode? value, string field) =>
        value is JsonValue scalar && scalar.TryGetValue(out string? text) && text is not null
            ? text
            : throw new JsonException($"{field} must be a string.");

    private static string ReadName(JsonNode? value, string field)
    {
        var text = ReadString(value, field);
        return text.Length == 0 ? throw new JsonException($"{field} must be a string.") : text;
    }

    private static string? ReadOptionalName(JsonObject item, string field) =>
        item.ContainsKey(field) ? ReadName(item[field], field) : null;

    private static bool ReadBool(JsonNode? value, string field) =>
        value is JsonValue scalar && scalar.TryGetValue(out bool flag)
            ? flag
            : throw new JsonException($"{field} must be a boolean.");

    private static double ReadDouble(JsonNode? value, string field)
    {
        return value is JsonValue scalar && scalar.TryGetValue(out double number) && double.IsFinite(number)
            ? number
            : value is JsonValue whole && whole.TryGetValue(out int integer)
                ? integer
                : throw new JsonException($"{field} must be a number.");
    }

    private static uint ReadUint(JsonNode? value, string field)
    {
        var number = ReadDouble(value, field);
        return number >= 0 && number <= uint.MaxValue && number == Math.Truncate(number)
            ? (uint)number
            : throw new JsonException($"{field} must be a whole number of milliseconds.");
    }

    private static int ReadInt(JsonNode? value, string field)
    {
        var number = ReadDouble(value, field);
        return number == Math.Truncate(number) && number is >= int.MinValue and <= int.MaxValue
            ? (int)number
            : throw new JsonException($"{field} must be an integer.");
    }

    private static SlideFrom Edge(string name) => name switch
    {
        "left" => SlideFrom.Left,
        "right" => SlideFrom.Right,
        "top" => SlideFrom.Top,
        "bottom" => SlideFrom.Bottom,
        _ => throw new JsonException($"No slide edge is named '{name}'."),
    };

    private static string EdgeName(SlideFrom edge) => edge switch
    {
        SlideFrom.Left => "left",
        SlideFrom.Right => "right",
        SlideFrom.Top => "top",
        SlideFrom.Bottom => "bottom",
        _ => throw new JsonException($"No slide edge is named '{edge}'."),
    };

    private static StaggerFrom Origin(string name) => name switch
    {
        "start" => StaggerFrom.Start,
        "center" => StaggerFrom.Center,
        "end" => StaggerFrom.End,
        _ => throw new JsonException($"No stagger origin is named '{name}'."),
    };

    private static string OriginName(StaggerFrom from) => from switch
    {
        StaggerFrom.Start => "start",
        StaggerFrom.Center => "center",
        StaggerFrom.End => "end",
        _ => throw new JsonException($"No stagger origin is named '{from}'."),
    };

    private static bool IsEasing(string name) => EasingNames.Is(name);
}
