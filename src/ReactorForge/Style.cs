using System.Globalization;
using System.Text.Json.Nodes;
using DslThickness = ReactorForge.DSL.Thickness;
using MauiThickness = Microsoft.Maui.Thickness;

namespace ReactorForge;

/// <summary>
/// Packed property records for one component. <see cref="For"/> reads what <see cref="Forge.Parse"/> stored.
/// A color stays in <see cref="Colors"/>, so it is not boxed. A property the document omits has no slot.
/// </summary>
public sealed class Style
{
    /// <summary>A node that sets no properties.</summary>
    public static Style Empty { get; } = new(
        0,
        "",
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        [],
        []);

    private Style(
        ushort primitiveId,
        string primitive,
        Slot[] slots,
        Color[] colors,
        double[] numbers,
        float[] floats,
        int[] ints,
        bool[] flags,
        string[] texts,
        MauiThickness[] thicknesses,
        CornerRadius[] radii,
        int[] enums,
        DateTime[] dates,
        TimeSpan[] times,
        LayoutOptions[] layouts,
        GridLength[] lengths,
        Keyboard[] keyboards,
        ImageSource[] images,
        Brush[] brushes,
        Formula[] formulas)
    {
        PrimitiveId = primitiveId;
        Primitive = primitive;
        Slots = slots;
        Colors = colors;
        Numbers = numbers;
        Floats = floats;
        Ints = ints;
        Flags = flags;
        Texts = texts;
        Thicknesses = thicknesses;
        Radii = radii;
        Enums = enums;
        Dates = dates;
        Times = times;
        Layouts = layouts;
        Lengths = lengths;
        Keyboards = keyboards;
        Images = images;
        Brushes = brushes;
        Formulas = formulas;
    }

    /// <summary>True when the document set no properties on this node.</summary>
    public bool IsEmpty => Slots.Length == 0;

    internal ushort PrimitiveId { get; }

    internal string Primitive { get; }

    internal Slot[] Slots { get; }

    internal Color[] Colors { get; }

    internal double[] Numbers { get; }

    internal float[] Floats { get; }

    internal int[] Ints { get; }

    internal bool[] Flags { get; }

    internal string[] Texts { get; }

    internal MauiThickness[] Thicknesses { get; }

    internal CornerRadius[] Radii { get; }

    internal int[] Enums { get; }

    internal DateTime[] Dates { get; }

    internal TimeSpan[] Times { get; }

    internal LayoutOptions[] Layouts { get; }

    internal GridLength[] Lengths { get; }

    internal Keyboard[] Keyboards { get; }

    internal ImageSource[] Images { get; }

    internal Brush[] Brushes { get; }

    internal Formula[] Formulas { get; }

    /// <summary>The packed records for <paramref name="node"/>, or <see cref="Empty"/> when it sets none.</summary>
    public static Style For(ComponentNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return node.Packed as Style ?? Empty;
    }

    internal static Style Pack(string primitive, IReadOnlyDictionary<string, PropertyValue> properties)
    {
        var builder = new Builder();
        var slots = new List<Slot>(properties.Count);
        foreach (var property in properties)
        {
            if (!PropertyTables.TryGet(primitive, property.Key, out var described))
            {
                throw new FormatException($"Unknown property '{property.Key}' on '{primitive}'.");
            }

            PackValue(primitive, property.Key, described, property.Value, builder, slots);
        }

        return builder.Build(PropertyTables.IdOf(primitive), primitive, [.. slots]);
    }

    internal Color ReadColor(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? ParseColor(Text(Run(slot, scope, state), "color")) : Colors[slot.Index];

    internal double ReadNumber(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? Number(Run(slot, scope, state)) : Numbers[slot.Index];

    internal float ReadFloat(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? (float)Number(Run(slot, scope, state)) : Floats[slot.Index];

    internal int ReadInt(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? Whole(Number(Run(slot, scope, state))) : Ints[slot.Index];

    internal bool ReadBool(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? Flag(Run(slot, scope, state)) : Flags[slot.Index];

    internal string ReadText(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? Text(Run(slot, scope, state), "string") : Texts[slot.Index];

    internal MauiThickness ReadThickness(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? Thickness(Run(slot, scope, state)) : Thicknesses[slot.Index];

    internal CornerRadius ReadRadius(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? Radius(Run(slot, scope, state)) : Radii[slot.Index];

    internal int ReadEnum(Slot slot, JsonNode? scope, ScreenState? state)
    {
        return slot.Expression
            ? PropertyTables.ParseEnum(slot.Token, Text(Run(slot, scope, state), "enum"))
            : Enums[slot.Index];
    }

    internal DateTime ReadDate(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? ParseDate(Text(Run(slot, scope, state), "date")) : Dates[slot.Index];

    internal TimeSpan ReadTime(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? ParseTime(Text(Run(slot, scope, state), "time")) : Times[slot.Index];

    internal LayoutOptions ReadLayout(Slot slot, JsonNode? scope, ScreenState? state)
    {
        return slot.Expression
            ? PropertyTables.ParseLayout(Text(Run(slot, scope, state), "layout option"))
            : Layouts[slot.Index];
    }

    internal GridLength ReadLength(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? ParseLength(Text(Run(slot, scope, state), "grid length")) : Lengths[slot.Index];

    internal Keyboard ReadKeyboard(Slot slot, JsonNode? scope, ScreenState? state)
    {
        return slot.Expression
            ? PropertyTables.ParseKeyboard(Text(Run(slot, scope, state), "keyboard"))
            : Keyboards[slot.Index];
    }

    internal ImageSource ReadImage(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? ParseImage(Text(Run(slot, scope, state), "image")) : Images[slot.Index];

    internal Brush ReadBrush(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? ParseBrush(Text(Run(slot, scope, state), "brush")) : Brushes[slot.Index];

    internal static Color ParseColor(string text)
    {
        if (text.StartsWith('#'))
        {
            try
            {
                return Color.FromArgb(text);
            }
            catch (ArgumentException error)
            {
                throw new FormatException($"'{text}' is not a color.", error);
            }
        }

        return PropertyTables.ParseNamedColor(text);
    }

    private static void PackValue(
        string primitive,
        string property,
        PropertyTables.PropertyDescriptor described,
        PropertyValue value,
        Builder builder,
        List<Slot> slots)
    {
        switch (value)
        {
            case DslThickness thickness:
                PackThickness(primitive, property, described, thickness, builder, slots);
                break;
            case Literal literal:
                PackLiteral(primitive, property, described, literal, builder, slots);
                break;
            case Expr expr:
                PackExpr(primitive, property, described, expr, builder, slots);
                break;
            case Fields:
                throw new FormatException($"Property '{property}' on '{primitive}' does not take an object.");
            default:
                throw new FormatException($"Property '{property}' on '{primitive}' has no value.");
        }
    }

    private static void PackExpr(
        string primitive,
        string property,
        PropertyTables.PropertyDescriptor described,
        Expr expr,
        Builder builder,
        List<Slot> slots)
    {
        var formula = Formula.Lower(expr);
        if (Folded(formula))
        {
            PackLiteral(primitive, property, described, formula.Literals[formula.Steps[0].Arg], builder, slots);
            return;
        }

        slots.Add(new Slot(described.Id, described.Kind, described.Token, builder.Formulas.Count, true));
        builder.Formulas.Add(formula);
    }

    private static void PackLiteral(
        string primitive,
        string property,
        PropertyTables.PropertyDescriptor described,
        Literal literal,
        Builder builder,
        List<Slot> slots)
    {
        switch (literal)
        {
            case Text text:
                PackText(primitive, property, described, text.Value, builder, slots);
                break;
            case Number number:
                PackNumber(primitive, property, described, number.Value, builder, slots);
                break;
            case Flag flag:
                PackFlag(primitive, property, described, flag.Value, builder, slots);
                break;
            default:
                throw new FormatException($"Property '{property}' on '{primitive}' has no value.");
        }
    }

    private static void PackText(
        string primitive,
        string property,
        PropertyTables.PropertyDescriptor described,
        string text,
        Builder builder,
        List<Slot> slots)
    {
        var index = described.Kind switch
        {
            ValueKind.Color => Add(builder.Colors, ParseColor(text)),
            ValueKind.Text => Add(builder.Texts, text),
            ValueKind.Enum => Add(builder.Enums, PropertyTables.ParseEnum(described.Token, text)),
            ValueKind.Date => Add(builder.Dates, ParseDate(text)),
            ValueKind.Time => Add(builder.Times, ParseTime(text)),
            ValueKind.Layout => Add(builder.Layouts, PropertyTables.ParseLayout(text)),
            ValueKind.GridLength => Add(builder.Lengths, ParseLength(text)),
            ValueKind.Keyboard => Add(builder.Keyboards, PropertyTables.ParseKeyboard(text)),
            ValueKind.Image => Add(builder.Images, ParseImage(text)),
            ValueKind.Brush => Add(builder.Brushes, ParseBrush(text)),
            _ => throw Need(primitive, property, described.Kind),
        };
        slots.Add(new Slot(described.Id, described.Kind, described.Token, index, false));
    }

    private static void PackNumber(
        string primitive,
        string property,
        PropertyTables.PropertyDescriptor described,
        double number,
        Builder builder,
        List<Slot> slots)
    {
        var index = described.Kind switch
        {
            ValueKind.Double => Add(builder.Numbers, number),
            ValueKind.Float => Add(builder.Floats, (float)number),
            ValueKind.Int => Add(builder.Ints, Whole(number)),
            ValueKind.Radius => Add(builder.Radii, new CornerRadius(number)),
            ValueKind.Thickness => Add(builder.Thicknesses, new MauiThickness(number)),
            ValueKind.GridLength => Add(builder.Lengths, new GridLength(number)),
            _ => throw Need(primitive, property, described.Kind),
        };
        slots.Add(new Slot(described.Id, described.Kind, described.Token, index, false));
    }

    private static void PackFlag(
        string primitive,
        string property,
        PropertyTables.PropertyDescriptor described,
        bool flag,
        Builder builder,
        List<Slot> slots)
    {
        if (described.Kind != ValueKind.Bool)
        {
            throw Need(primitive, property, described.Kind);
        }

        slots.Add(new Slot(described.Id, described.Kind, described.Token, Add(builder.Flags, flag), false));
    }

    private static void PackThickness(
        string primitive,
        string property,
        PropertyTables.PropertyDescriptor described,
        DslThickness thickness,
        Builder builder,
        List<Slot> slots)
    {
        var index = described.Kind switch
        {
            ValueKind.Thickness => Add(
                builder.Thicknesses,
                new MauiThickness(thickness.Left, thickness.Top, thickness.Right, thickness.Bottom)),
            ValueKind.Radius => Add(
                builder.Radii,
                new CornerRadius(thickness.Left, thickness.Top, thickness.Right, thickness.Bottom)),
            _ => throw Need(primitive, property, described.Kind),
        };
        slots.Add(new Slot(described.Id, described.Kind, described.Token, index, false));
    }

    private static int Add<T>(List<T> values, T value)
    {
        values.Add(value);
        return values.Count - 1;
    }

    private static FormatException Need(string primitive, string property, ValueKind kind) =>
        new($"Property '{property}' on '{primitive}' needs a {kind}.");

    private static bool Folded(Formula formula) =>
        formula.Steps.Length == 1 && formula.Steps[0].Code == Opcode.Lit;

    private JsonNode? Run(Slot slot, JsonNode? scope, ScreenState? state) =>
        Evaluation.Run(Formulas[slot.Index], scope, state);

    private string Text(JsonNode? node, string kind)
    {
        return node is JsonValue value && value.TryGetValue<string>(out var text)
            ? text
            : throw new FormatException($"'{Primitive}' needs a {kind}.");
    }

    private double Number(JsonNode? node)
    {
        return node is JsonValue value && value.TryGetValue<double>(out var number)
            ? number
            : throw new FormatException($"'{Primitive}' needs a number.");
    }

    private bool Flag(JsonNode? node)
    {
        return node is JsonValue value && value.TryGetValue<bool>(out var flag)
            ? flag
            : throw new FormatException($"'{Primitive}' needs a boolean.");
    }

    private static MauiThickness Thickness(JsonNode? node)
    {
        return node switch
        {
            JsonValue value when value.TryGetValue<double>(out var uniform) => new MauiThickness(uniform),
            JsonObject sides => new MauiThickness(Side(sides, "left"), Side(sides, "top"), Side(sides, "right"), Side(sides, "bottom")),
            _ => throw new FormatException("A thickness property needs numbers."),
        };
    }

    private static CornerRadius Radius(JsonNode? node)
    {
        return node switch
        {
            JsonValue value when value.TryGetValue<double>(out var uniform) => new CornerRadius(uniform),
            JsonObject sides => new CornerRadius(Side(sides, "left"), Side(sides, "top"), Side(sides, "right"), Side(sides, "bottom")),
            _ => throw new FormatException("A corner radius needs a number."),
        };
    }

    private static double Side(JsonObject sides, string name)
    {
        return sides[name] is JsonValue value && value.TryGetValue<double>(out var side)
            ? side
            : throw new FormatException($"A thickness needs '{name}'.");
    }

    private static int Whole(double number)
    {
        return number != Math.Truncate(number) || number < int.MinValue || number > int.MaxValue
            ? throw new FormatException("An integer property needs a whole number.")
            : (int)number;
    }

    private static DateTime ParseDate(string text) =>
        DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    private static TimeSpan ParseTime(string text) => TimeSpan.Parse(text, CultureInfo.InvariantCulture);

    private static GridLength ParseLength(string text)
    {
        return text.Equals("auto", StringComparison.OrdinalIgnoreCase) ? GridLength.Auto
            : string.Equals(text, "*", StringComparison.Ordinal) ? GridLength.Star
            : text.EndsWith('*') && double.TryParse(text[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out var stars)
                ? new GridLength(stars, GridUnitType.Star)
                : double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var absolute)
                    ? new GridLength(absolute)
                    : throw new FormatException($"'{text}' is not a grid length.");
    }

    private static ImageSource ParseImage(string text)
    {
        return text.Contains("://", StringComparison.Ordinal)
            ? ImageSource.FromUri(new Uri(text, UriKind.Absolute))
            : ImageSource.FromFile(text);
    }

    private static SolidColorBrush ParseBrush(string text) => new(ParseColor(text));

    private sealed class Builder
    {
        public List<Color> Colors { get; } = [];

        public List<double> Numbers { get; } = [];

        public List<float> Floats { get; } = [];

        public List<int> Ints { get; } = [];

        public List<bool> Flags { get; } = [];

        public List<string> Texts { get; } = [];

        public List<MauiThickness> Thicknesses { get; } = [];

        public List<CornerRadius> Radii { get; } = [];

        public List<int> Enums { get; } = [];

        public List<DateTime> Dates { get; } = [];

        public List<TimeSpan> Times { get; } = [];

        public List<LayoutOptions> Layouts { get; } = [];

        public List<GridLength> Lengths { get; } = [];

        public List<Keyboard> Keyboards { get; } = [];

        public List<ImageSource> Images { get; } = [];

        public List<Brush> Brushes { get; } = [];

        public List<Formula> Formulas { get; } = [];

        public Style Build(ushort primitiveId, string primitive, Slot[] slots) => new(
            primitiveId,
            primitive,
            slots,
            [.. Colors],
            [.. Numbers],
            [.. Floats],
            [.. Ints],
            [.. Flags],
            [.. Texts],
            [.. Thicknesses],
            [.. Radii],
            [.. Enums],
            [.. Dates],
            [.. Times],
            [.. Layouts],
            [.. Lengths],
            [.. Keyboards],
            [.. Images],
            [.. Brushes],
            [.. Formulas]);
    }
}
