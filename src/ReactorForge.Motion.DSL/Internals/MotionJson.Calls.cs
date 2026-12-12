using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge.Motion.DSL.Internals;

internal static partial class MotionJson
{
    private static Step ReadTrack(string name, JsonNode? value) => name switch
    {
        "fadeIn" => Flag(value, name, static () => new FadeIn()),
        "fadeOut" => Flag(value, name, static () => new FadeOut()),
        "slideIn" => ReadSlide(value, inbound: true),
        "slideOut" => ReadSlide(value, inbound: false),
        "scaleIn" => new ScaleIn(ReadScale(value, name, 0.85)),
        "scaleOut" => new ScaleOut(ReadScale(value, name, 0.85)),
        "opacity" => ReadSpanOrFrames(value, name, static (from, to) => new Opacity(from, to)),
        "translate" => ReadTranslate(value),
        "translateX" => ReadSpanOrFrames(value, name, static (from, to) => new TranslateX(from, to)),
        "translateY" => ReadSpanOrFrames(value, name, static (from, to) => new TranslateY(from, to)),
        "anchorX" => ReadSpanOrFrames(value, name, static (from, to) => new AnchorX(from, to)),
        "anchorY" => ReadSpanOrFrames(value, name, static (from, to) => new AnchorY(from, to)),
        "scale" => ReadSpanOrFrames(value, name, static (from, to) => new Scale(from, to)),
        "scaleX" => ReadSpanOrFrames(value, name, static (from, to) => new ScaleX(from, to)),
        "scaleY" => ReadSpanOrFrames(value, name, static (from, to) => new ScaleY(from, to)),
        "rotate" => ReadSpanOrFrames(value, name, static (from, to) => new Rotate(from, to)),
        "rotateX" => ReadSpanOrFrames(value, name, static (from, to) => new RotateX(from, to)),
        "rotateY" => ReadSpanOrFrames(value, name, static (from, to) => new RotateY(from, to)),
        "perspective" => new Perspective(ReadDouble(value, name)),
        _ => throw new JsonException($"Motion has an unknown call '{name}'."),
    };

    private static Step ReadTiming(string name, JsonNode? value) => name switch
    {
        "withDuration" => new WithDuration(ReadUint(value, name)),
        "withDelay" => new WithDelay(ReadUint(value, name)),
        "withEasing" => ReadEasing(value),
        "withRate" => new WithRate(ReadDouble(value, name)),
        "withReduceMotion" => new WithReduceMotion(ReadBool(value, name)),
        "repeat" => new Repeat(ReadInt(value, name)),
        "yoyo" => new Yoyo(ReadBool(value, name)),
        "stagger" => ReadStagger(value),
        "withSpring" => ReadSpringCall(value, name, static (spring, velocity) => new WithSpring(spring, velocity)),
        "settle" => ReadSpringCall(value, name, static (spring, velocity) => new Settle(spring, velocity)),
        "withPose" => Flag(value, name, static () => new WithPose()),
        "fromPlace" => Flag(value, name, static () => new FromPlace()),
        "withColorSpace" => new WithColorSpace(ReadSpace(value)),
        _ => throw new JsonException($"Motion has an unknown call '{name}'."),
    };

    private static Step ReadSequence(string name, JsonNode? value) => name switch
    {
        "then" => ReadThen(value),
        "add" => ReadAdd(value),
        "and" => ReadAnd(value),
        "keyframes" => new Keyframes(ReadKeyframes(value)),
        _ => throw new JsonException($"Motion has an unknown call '{name}'."),
    };

    private static Step ReadPaint(string name, JsonNode? value) => name switch
    {
        "path" => ReadPath(value),
        "backgroundColor" => ReadBackground(value),
        "width" => ReadSpanOrFrames(value, name, static (from, to) => new Width(from, to)),
        "height" => ReadSpanOrFrames(value, name, static (from, to) => new Height(from, to)),
        "widthToContent" => new WidthToContent(ReadDouble(value, name)),
        "heightToContent" => new HeightToContent(ReadDouble(value, name)),
        "cornerRadius" => ReadCorner(value),
        _ => throw new JsonException($"Motion has an unknown call '{name}'."),
    };

    private static Step ReadSpanOrFrames(JsonNode? value, string name, Func<double?, double, Step> create) =>
        value is JsonArray array
            ? new Frames(name, ReadStops(array, name, static node => ReadDouble(node, "value")))
            : ReadAxis(value, name, create);

    private static List<KeyframeStop<T>> ReadStops<T>(JsonArray array, string name, Func<JsonNode?, T> read)
    {
        var stops = new List<KeyframeStop<T>>(array.Count);
        foreach (var item in array)
        {
            var stop = Object(item, name);
            Known(stop, name, "at", "value", "easing");
            var (easing, curve) = stop.ContainsKey("easing") ? ReadCurve(stop["easing"], "easing") : default;
            stops.Add(new KeyframeStop<T>(ReadDouble(Required(stop, "at", name), "at"), read(Required(stop, "value", name)), easing, curve));
        }

        return stops;
    }

    private static (string? Name, CubicBezier? Curve) ReadCurve(JsonNode? value, string field)
    {
        if (value is JsonValue scalar && scalar.TryGetValue(out string? name) && name is not null)
        {
            return IsEasing(name) ? (name, null) : throw new JsonException($"No easing is named '{name}'.");
        }

        var item = Object(value, field);
        Known(item, field, "cubicBezier");
        var points = item["cubicBezier"] as JsonArray;
        return points is { Count: 4 }
            ? (null, new CubicBezier(ReadDouble(points[0], "cubicBezier"), ReadDouble(points[1], "cubicBezier"), ReadDouble(points[2], "cubicBezier"), ReadDouble(points[3], "cubicBezier")))
            : throw new JsonException("cubicBezier needs four numbers.");
    }

    private static Step ReadSpringCall(JsonNode? value, string name, Func<Spring, double, Step> create)
    {
        var (spring, velocity) = ReadSpring(value, name);
        return create(spring, velocity);
    }

    private static (Spring Spring, double Velocity) ReadSpring(JsonNode? value, string name)
    {
        if (value is JsonValue scalar && scalar.TryGetValue(out string? named) && named is not null)
        {
            return (NamedSpring(named), 0);
        }

        var item = Object(value, name);
        if (item.ContainsKey("stiffness") || item.ContainsKey("damping") || item.ContainsKey("mass"))
        {
            Known(item, name, "stiffness", "damping", "mass", "velocity");
            var spring = new Spring(
                ReadDouble(Required(item, "stiffness", name), "stiffness"),
                ReadDouble(Required(item, "damping", name), "damping"),
                ReadDouble(Required(item, "mass", name), "mass"));
            var velocity = item.ContainsKey("velocity") ? ReadDouble(item["velocity"], "velocity") : 0;
            return (spring, velocity);
        }

        Known(item, name, "spring", "velocity");
        return (ReadSpringValue(Required(item, "spring", name)), item.ContainsKey("velocity") ? ReadDouble(item["velocity"], "velocity") : 0);
    }

    private static Spring ReadSpringValue(JsonNode? value)
    {
        if (value is JsonValue scalar && scalar.TryGetValue(out string? named) && named is not null)
        {
            return NamedSpring(named);
        }

        var item = Object(value, "spring");
        Known(item, "spring", "stiffness", "damping", "mass");
        return new Spring(
            ReadDouble(Required(item, "stiffness", "spring"), "stiffness"),
            ReadDouble(Required(item, "damping", "spring"), "damping"),
            ReadDouble(Required(item, "mass", "spring"), "mass"));
    }

    private static Spring NamedSpring(string name) => name switch
    {
        "default" => Spring.Default,
        "snappy" => Spring.Snappy,
        "gentle" => Spring.Gentle,
        _ => throw new JsonException($"No spring is named '{name}'."),
    };

    private static ColorSpace ReadSpace(JsonNode? value) => ReadString(value, "withColorSpace") switch
    {
        "hsv" => ColorSpace.Hsv,
        "rgb" => ColorSpace.Rgb,
        var name => throw new JsonException($"No color space is named '{name}'."),
    };

    private static (string? Name, int? Index) ReadTarget(JsonObject item)
    {
        if (!item.ContainsKey("target"))
        {
            return (null, null);
        }

        var value = item["target"];
        if (value is JsonValue scalar && scalar.TryGetValue(out string? text))
        {
            return text is { Length: > 0 } ? (text, null) : throw new JsonException("target must be a string.");
        }

        var index = ReadInt(value, "target");
        return index < 0 ? throw new JsonException("target must be a positive index.") : (null, index);
    }

    private static List<Keyframe> ReadKeyframes(JsonNode? value)
    {
        if (value is not JsonArray array)
        {
            throw new JsonException("keyframes must be a JSON array.");
        }

        var frames = new List<Keyframe>(array.Count);
        foreach (var item in array)
        {
            var frame = Object(item, "keyframes");
            Known(frame, "keyframes", "at", "steps");
            var steps = frame.ContainsKey("steps") ? ReadSteps(frame["steps"]) : [];
            frames.Add(new Keyframe(ReadDouble(Required(frame, "at", "keyframes"), "at"), steps));
        }

        return frames;
    }

    private static Path ReadPath(JsonNode? value)
    {
        if (value is JsonValue)
        {
            return new Path(ReadString(value, "path"), 0, 1, false);
        }

        var item = Object(value, "path");
        Known(item, "path", "data", "from", "to", "orient");
        var data = ReadString(Required(item, "data", "path"), "data");
        var from = item.ContainsKey("from") ? ReadDouble(item["from"], "from") : 0;
        var to = item.ContainsKey("to") ? ReadDouble(item["to"], "to") : 1;
        var orient = item.ContainsKey("orient") && ReadBool(item["orient"], "orient");
        return new Path(data, from, to, orient);
    }

    private static Step ReadBackground(JsonNode? value)
    {
        if (value is JsonArray array)
        {
            return new ColorFrames(ReadStops(array, "backgroundColor", static node => ReadString(node, "value")));
        }

        if (value is not JsonObject pair)
        {
            return new BackgroundColor(null, ReadString(value, "backgroundColor"));
        }

        Known(pair, "backgroundColor", "from", "to");
        var to = ReadString(Required(pair, "to", "backgroundColor"), "to");
        var from = pair.ContainsKey("from") ? ReadString(pair["from"], "from") : null;
        return new BackgroundColor(from, to);
    }

    private static Step ReadCorner(JsonNode? value)
    {
        if (value is JsonArray array)
        {
            return new RadiusFrames(ReadStops(array, "cornerRadius", static node => ReadRadius(node, "value")));
        }

        if (value is not JsonObject item)
        {
            return new CornerRadius(null, ReadRadius(value, "cornerRadius"));
        }

        if (item.ContainsKey("from") || item.ContainsKey("to"))
        {
            Known(item, "cornerRadius", "from", "to");
            var to = ReadRadius(Required(item, "to", "cornerRadius"), "to");
            Radius? from = item.ContainsKey("from") ? ReadRadius(item["from"], "from") : null;
            return new CornerRadius(from, to);
        }

        return new CornerRadius(null, ReadRadius(item, "cornerRadius"));
    }

    private static Radius ReadRadius(JsonNode? value, string field)
    {
        if (value is not JsonObject item)
        {
            var uniform = ReadDouble(value, field);
            return Radius.Uniform(uniform);
        }

        Known(item, field, "topLeft", "topRight", "bottomLeft", "bottomRight");
        return new Radius(
            ReadDouble(Required(item, "topLeft", field), "topLeft"),
            ReadDouble(Required(item, "topRight", field), "topRight"),
            ReadDouble(Required(item, "bottomLeft", field), "bottomLeft"),
            ReadDouble(Required(item, "bottomRight", field), "bottomRight"));
    }

    private static Timeline ReadTimeline(JsonNode? value)
    {
        var item = Object(value, "timeline");
        if (item.ContainsKey("steps"))
        {
            Known(item, "timeline", "id", "steps");
            var beat = new Motion(null, ReadSteps(item["steps"]));
            return new Timeline(null, null, null, 0, 1, false, 1, null, null, ColorSpace.Hsv, null, null, 0, false, beat, ReadOptionalName(item, "id"));
        }

        Known(item, "timeline", "duration", "easing", "delay", "repeat", "yoyo", "rate", "reduceMotion", "stagger", "colorSpace", "perspective", "spring", "springVelocity", "pose");
        var (easing, curve) = item.ContainsKey("easing") ? ReadCurve(item["easing"], "easing") : default;
        return new Timeline(
            item.ContainsKey("duration") ? ReadUint(item["duration"], "duration") : null,
            easing,
            curve,
            item.ContainsKey("delay") ? ReadUint(item["delay"], "delay") : 0,
            item.ContainsKey("repeat") ? ReadInt(item["repeat"], "repeat") : 1,
            item.ContainsKey("yoyo") && ReadBool(item["yoyo"], "yoyo"),
            item.ContainsKey("rate") ? ReadDouble(item["rate"], "rate") : 1,
            item.ContainsKey("reduceMotion") ? ReadBool(item["reduceMotion"], "reduceMotion") : null,
            item.ContainsKey("stagger") ? ReadStagger(item["stagger"]) : null,
            item.ContainsKey("colorSpace") ? ReadTimelineSpace(item["colorSpace"]) : ColorSpace.Hsv,
            item.ContainsKey("perspective") ? ReadDouble(item["perspective"], "perspective") : null,
            item.ContainsKey("spring") ? ReadSpringValue(item["spring"]) : null,
            item.ContainsKey("springVelocity") ? ReadDouble(item["springVelocity"], "springVelocity") : 0,
            item.ContainsKey("pose") && ReadBool(item["pose"], "pose"),
            null,
            null);
    }

    private static ColorSpace ReadTimelineSpace(JsonNode? value) => ReadString(value, "colorSpace") switch
    {
        "hsv" => ColorSpace.Hsv,
        "rgb" => ColorSpace.Rgb,
        var name => throw new JsonException($"No color space is named '{name}'."),
    };

    private static JsonObject WriteTimeline(Timeline timeline) =>
        timeline.Beat is { } beat ? WriteBeat(beat, timeline.Id) : WriteClock(timeline);

    private static JsonObject WriteBeat(Motion beat, string? id)
    {
        var first = new JsonObject { ["steps"] = WriteSteps(beat.Steps) };
        if (id is not null)
        {
            first["id"] = id;
        }

        return first;
    }

    private static JsonObject WriteClock(Timeline timeline)
    {
        var item = new JsonObject();
        WriteClockTiming(item, timeline);
        WriteClockLook(item, timeline);
        return item;
    }

    private static void WriteClockTiming(JsonObject item, Timeline timeline)
    {
        if (timeline.Duration is uint duration)
        {
            item["duration"] = duration;
        }

        WriteEasing(item, "easing", timeline.Easing, timeline.Curve);
        if (timeline.Delay != 0)
        {
            item["delay"] = timeline.Delay;
        }

        if (timeline.Repeat != 1)
        {
            item["repeat"] = timeline.Repeat;
        }

        if (timeline.Yoyo)
        {
            item["yoyo"] = true;
        }

        if (timeline.Rate != 1)
        {
            item["rate"] = timeline.Rate;
        }

        if (timeline.ReduceMotion is bool reduce)
        {
            item["reduceMotion"] = reduce;
        }
    }

    private static void WriteClockLook(JsonObject item, Timeline timeline)
    {
        if (timeline.Stagger is { } stagger)
        {
            item["stagger"] = StaggerValue(stagger);
        }

        if (timeline.ColorSpace != ColorSpace.Hsv)
        {
            item["colorSpace"] = SpaceName(timeline.ColorSpace);
        }

        if (timeline.Perspective is double perspective)
        {
            item["perspective"] = perspective;
        }

        if (timeline.Spring is { } spring)
        {
            item["spring"] = WriteSpring(spring);
        }

        if (timeline.SpringVelocity != 0)
        {
            item["springVelocity"] = timeline.SpringVelocity;
        }

        if (timeline.Pose)
        {
            item["pose"] = true;
        }
    }

    private static void WriteEasing(JsonObject item, string field, string? name, CubicBezier? curve)
    {
        if (curve is { } bezier)
        {
            item[field] = new JsonObject { ["cubicBezier"] = new JsonArray(bezier.X1, bezier.Y1, bezier.X2, bezier.Y2) };
            return;
        }

        if (name is not null)
        {
            item[field] = name;
        }
    }

    private static JsonNode WriteSpring(Spring spring) =>
        SpringName(spring) is string name
            ? JsonValue.Create(name)!
            : new JsonObject { ["stiffness"] = spring.Stiffness, ["damping"] = spring.Damping, ["mass"] = spring.Mass };

    private static JsonNode WriteSpringCall(Spring spring, double velocity) =>
        velocity == 0 ? WriteSpring(spring) :
        SpringName(spring) is string name ? new JsonObject { ["spring"] = name, ["velocity"] = velocity } :
        new JsonObject
        {
            ["stiffness"] = spring.Stiffness,
            ["damping"] = spring.Damping,
            ["mass"] = spring.Mass,
            ["velocity"] = velocity,
        };

    private static string? SpringName(Spring spring) =>
        spring == Spring.Default ? "default" :
        spring == Spring.Snappy ? "snappy" :
        spring == Spring.Gentle ? "gentle" :
        null;

    private static string SpaceName(ColorSpace space) => space switch
    {
        ColorSpace.Hsv => "hsv",
        ColorSpace.Rgb => "rgb",
        _ => throw new JsonException($"No color space is named '{space}'."),
    };

    private static JsonNode WritePath(Path path) =>
        path.From == 0 && path.To == 1 && !path.Orient
            ? JsonValue.Create(path.Data)!
            : new JsonObject
            {
                ["data"] = path.Data,
                ["from"] = path.From,
                ["to"] = path.To,
                ["orient"] = path.Orient,
            };

    private static JsonNode ColorValue(BackgroundColor color) =>
        color.From is string from
            ? new JsonObject { ["from"] = from, ["to"] = color.To }
            : JsonValue.Create(color.To)!;

    private static JsonNode WriteCorner(CornerRadius radius) =>
        radius.From is Radius from
            ? new JsonObject { ["from"] = WriteRadius(from), ["to"] = WriteRadius(radius.To) }
            : WriteRadius(radius.To);

    private static JsonNode WriteRadius(Radius radius) =>
        radius.IsUniform
            ? JsonValue.Create(radius.TopLeft)!
            : new JsonObject
            {
                ["topLeft"] = radius.TopLeft,
                ["topRight"] = radius.TopRight,
                ["bottomLeft"] = radius.BottomLeft,
                ["bottomRight"] = radius.BottomRight,
            };

    private static JsonArray WriteStops<T>(IReadOnlyList<KeyframeStop<T>> stops, Func<T, JsonNode> value)
    {
        var array = new JsonArray();
        for (var index = 0; index < stops.Count; index++)
        {
            var stop = stops[index];
            var item = new JsonObject
            {
                ["at"] = stop.At,
                ["value"] = value(stop.Value),
            };
            WriteEasing(item, "easing", stop.Easing, stop.Curve);
            array.Add(item);
        }

        return array;
    }

    private static JsonArray WriteKeyframes(Keyframes frames)
    {
        var array = new JsonArray();
        for (var index = 0; index < frames.Frames.Count; index++)
        {
            var frame = frames.Frames[index];
            array.Add(new JsonObject
            {
                ["at"] = frame.At,
                ["steps"] = WriteSteps(frame.Steps),
            });
        }

        return array;
    }
}
