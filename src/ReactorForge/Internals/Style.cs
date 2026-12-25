using System.Globalization;
using System.Text.Json.Nodes;
using DocumentThickness = ReactorForge.Document.Thickness;
using MauiThickness = Microsoft.Maui.Thickness;
using LayoutOptions = Microsoft.Maui.Controls.LayoutOptions;
using SafeAreaEdges = Microsoft.Maui.SafeAreaEdges;
using VisualMarker = Microsoft.Maui.Controls.VisualMarker;

namespace ReactorForge.Internals;

/// <summary>
/// Packed property records for one component. <see cref="For"/> reads what <see cref="Forge.Parse"/> stored.
/// A color stays in <see cref="Colors"/>, so it is not boxed. A property the document omits has no slot.
/// </summary>
internal sealed partial class Style
{
    /// <summary>
    /// A node that sets no properties.
    /// </summary>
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
        Reading.None);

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
        RectRecord[] rects,
        ShadowRecord[] shadows,
        SafeAreaEdges[] edges,
        DoubleCollection[] dashes,
        ShapeRecord[] shapes,
        GeometryRecord[] geometries,
        FormattedRecord[] formatted,
        ContentRecord[] contents,
        ItemsLayoutRecord[] itemLayouts,
        SourceRecord[] sources,
        object[] items,
        Formula[] formulas,
        string[] imageSources,
        string[] keyboardNames,
        Reading reading)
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
        Rects = rects;
        Shadows = shadows;
        Edges = edges;
        Dashes = dashes;
        Shapes = shapes;
        Geometries = geometries;
        Formatted = formatted;
        Contents = contents;
        ItemLayouts = itemLayouts;
        Sources = sources;
        Items = items;
        Formulas = formulas;
        ImageSources = imageSources;
        KeyboardNames = keyboardNames;
        Spoken = reading;
    }

    /// <summary>
    /// True when the document set no properties on this node.
    /// </summary>
    public bool IsEmpty => Slots.Length == 0 && Spoken.IsEmpty;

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

    private RectRecord[] Rects { get; }

    private ShadowRecord[] Shadows { get; }

    internal SafeAreaEdges[] Edges { get; }

    private DoubleCollection[] Dashes { get; }

    private ShapeRecord[] Shapes { get; }

    private GeometryRecord[] Geometries { get; }

    private FormattedRecord[] Formatted { get; }

    private ContentRecord[] Contents { get; }

    private ItemsLayoutRecord[] ItemLayouts { get; }

    private SourceRecord[] Sources { get; }

    private object[] Items { get; }

    internal Formula[] Formulas { get; }

    private string[] ImageSources { get; }

    private string[] KeyboardNames { get; }

    private Reading Spoken { get; }

    /// <summary>
    /// The packed records for <paramref name="node"/>, or <see cref="Empty"/> when it sets none.
    /// </summary>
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
            if (property.Key is "semanticDescription")
            {
                PackDescription(primitive, property.Value, builder);
                continue;
            }

            if (property.Key is "headingLevel")
            {
                PackHeading(primitive, property.Value, builder);
                continue;
            }

            if (!PropertyTables.TryGet(primitive, property.Key, out var described))
            {
                throw new FormatException($"Unknown property '{property.Key}' on '{primitive}'.");
            }

            if (property.Value is ComponentNode)
            {
                if (described.Kind is ValueKind.Node or ValueKind.Template || property.Key is "emptyView")
                {
                    continue;
                }

                throw new FormatException($"Property '{property.Key}' on '{primitive}' does not take a component.");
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

    internal Rect ReadRect(Slot slot, JsonNode? scope, ScreenState? state)
    {
        var record = slot.Expression ? RectFrom(Run(slot, scope, state)) : Rects[slot.Index];
        return new Rect(record.X, record.Y, record.Width, record.Height);
    }

    internal void Describe(MauiReactor.VisualNode visual, JsonNode? scope, ScreenState? state)
    {
        if (Spoken.Description is not null || Spoken.DescriptionFormula >= 0)
        {
            MauiReactor.VisualNodeExtensions.Set(visual, SemanticProperties.DescriptionProperty, DescriptionText(scope, state));
        }

        if (Spoken.Heading >= 0)
        {
            MauiReactor.VisualNodeExtensions.Set(visual, SemanticProperties.HeadingLevelProperty, (SemanticHeadingLevel)Spoken.Heading);
        }
    }

    internal MauiReactor.IShadow ReadShadow(Slot slot, JsonNode? scope, ScreenState? state)
    {
        var record = slot.Expression ? ShadowFrom(Run(slot, scope, state)) : Shadows[slot.Index];
        var shadow = new MauiReactor.Shadow();
        MauiReactor.ShadowExtensions.Brush(shadow, new SolidColorBrush(record.Brush));
        MauiReactor.ShadowExtensions.Radius(shadow, record.Radius);
        MauiReactor.ShadowExtensions.Opacity(shadow, record.Opacity);
        MauiReactor.ShadowExtensions.Offset(shadow, record.X, record.Y);
        return shadow;
    }

    internal SafeAreaEdges ReadEdges(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? EdgesFrom(Run(slot, scope, state)) : Edges[slot.Index];

    internal DoubleCollection ReadDashes(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? DashesFrom(Run(slot, scope, state)) : Dashes[slot.Index];

    internal MauiReactor.Shapes.IShape ReadShape(Slot slot, JsonNode? scope, ScreenState? state) =>
        ShapeOf(slot.Expression ? ShapeFrom(Run(slot, scope, state)) : Shapes[slot.Index]);

    internal MauiReactor.Shapes.IGeometry ReadGeometry(Slot slot, JsonNode? scope, ScreenState? state) =>
        GeometryOf(slot.Expression ? GeometryFrom(Run(slot, scope, state)) : Geometries[slot.Index]);

    internal FormattedString ReadFormatted(Slot slot, JsonNode? scope, ScreenState? state) =>
        FormattedOf(slot.Expression ? FormattedFrom(Run(slot, scope, state)) : Formatted[slot.Index]);

    internal Button.ButtonContentLayout ReadContent(Slot slot, JsonNode? scope, ScreenState? state) =>
        ContentOf(slot.Expression ? ContentFrom(Run(slot, scope, state)) : Contents[slot.Index]);

    internal MauiReactor.IItemsLayout ReadItemsLayout(Slot slot, JsonNode? scope, ScreenState? state) =>
        ItemsLayoutOf(slot.Expression ? ItemsLayoutFrom(Run(slot, scope, state)) : ItemLayouts[slot.Index]);

    internal List<object> ReadSource(Slot slot, JsonNode? scope, ScreenState? state)
    {
        var items = slot.Expression ? SourceFrom(Run(slot, scope, state)).Items : Sources[slot.Index].Items;
        return [.. items];
    }

    internal object ReadItem(Slot slot, JsonNode? scope, ScreenState? state) =>
        slot.Expression ? ItemFrom(Run(slot, scope, state)) : Items[slot.Index];

    internal IVisual ReadVisual(Slot slot, JsonNode? scope, ScreenState? state) =>
        VisualOf(slot.Expression ? ParseVisual(Text(Run(slot, scope, state), "visual")) : Enums[slot.Index]);

    internal static Color ParseColor(string text)
    {
        return Color.TryParse(text, out var color)
            ? color
            : throw new FormatException($"'{text}' is not a color.");
    }

    private string DescriptionText(JsonNode? scope, ScreenState? state)
    {
        if (Spoken.DescriptionFormula < 0)
        {
            return Spoken.Description ?? throw new FormatException($"'{Primitive}' needs a string.");
        }

        var slot = new Slot(0, ValueKind.Text, 0, Spoken.DescriptionFormula, true);
        return Text(Run(slot, scope, state), "string");
    }

    private static void PackDescription(string primitive, PropertyValue value, Builder builder)
    {
        if (value is Literal literal && literal is Text text)
        {
            builder.Description = text.Value;
            return;
        }

        if (value is not Expr expr)
        {
            throw new FormatException($"Property 'semanticDescription' on '{primitive}' needs a string.");
        }

        var formula = Formula.Lower(expr);
        if (Folded(formula) && formula.Literals[formula.Steps[0].Arg] is Text folded)
        {
            builder.Description = folded.Value;
            return;
        }

        builder.DescriptionFormula = Add(builder.Formulas, formula);
    }

    private static void PackHeading(string primitive, PropertyValue value, Builder builder)
    {
        if (value is Literal literal && literal is Text text && HeadingNames.TryParse(text.Value, out var level))
        {
            builder.Heading = level;
            return;
        }

        var shown = value is Literal word && word is Text name ? name.Value : null;
        throw new FormatException(shown is null
            ? $"Property 'headingLevel' on '{primitive}' needs a heading level."
            : $"'{shown}' is not a heading level.");
    }

    private static void PackValue(
        string primitive,
        string property,
        PropertyTables.PropertyDescriptor described,
        PropertyValue value,
        Builder builder,
        List<Slot> slots)
    {
        if (described.Kind is ValueKind.Node or ValueKind.Template)
        {
            throw new FormatException($"Property '{property}' on '{primitive}' needs a component.");
        }

        switch (value)
        {
            case DocumentThickness thickness:
                PackThickness(primitive, property, described, thickness, builder, slots);
                break;
            case Literal literal:
                PackLiteral(primitive, property, described, literal, builder, slots);
                break;
            case Expr expr:
                PackExpr(primitive, property, described, expr, builder, slots);
                break;
            case Fields fields:
                PackFields(primitive, property, described, fields, builder, slots);
                break;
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
            ValueKind.Keyboard => AddKeyboard(builder, text),
            ValueKind.Image => AddImage(builder, text),
            ValueKind.Brush => Add(builder.Brushes, ParseBrush(text)),
            ValueKind.Edges => Add(builder.Edges, new SafeAreaEdges(Region(text))),
            ValueKind.Dashes => Add(builder.Dashes, ParseDashes(text)),
            ValueKind.Source => Add(builder.Sources, SourceFromText(text)),
            ValueKind.Item => Add(builder.Items, text),
            ValueKind.Visual => Add(builder.Enums, ParseVisual(text)),
            ValueKind.Binding => Add(builder.Texts, text),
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
            ValueKind.Item => Add(builder.Items, number),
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
        DocumentThickness thickness,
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

    private static int AddImage(Builder builder, string text)
    {
        builder.ImageSources.Add(text);
        return Add(builder.Images, ParseImage(text));
    }

    private static int AddKeyboard(Builder builder, string text)
    {
        builder.KeyboardNames.Add(text);
        return Add(builder.Keyboards, PropertyTables.ParseKeyboard(text));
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

    private JsonNode? Run(Slot slot, JsonNode? scope, ScreenState? state)
    {
        var formula = Formulas[slot.Index];
        if (!TokenName(formula, out var name))
        {
            return Evaluation.Run(formula, scope, state);
        }

        var literal = Tokens.Resolve(name);
        return NumberKind(slot.Kind)
            ? JsonValue.Create(Parsed(literal))
            : JsonValue.Create(literal) ?? throw new FormatException("token needs a name.");
    }

    private double Parsed(string literal)
    {
        return double.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            ? number
            : throw new FormatException($"'{Primitive}' needs a number.");
    }

    private static bool NumberKind(ValueKind kind) =>
        kind is ValueKind.Double or ValueKind.Float or ValueKind.Int or ValueKind.Radius or ValueKind.Thickness;

    private static bool TokenName(Formula formula, out string name)
    {
        if (formula.Steps.Length == 1
            && formula.Steps[0].Code == Opcode.Token
            && formula.Literals[formula.Steps[0].Arg] is Text text
            && text.Value.Length > 0)
        {
            name = text.Value;
            return true;
        }

        name = "";
        return false;
    }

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
            JsonObject sides when sides.ContainsKey("topLeft") => new CornerRadius(
                Measure(sides, "topLeft", "corner radius"),
                Measure(sides, "topRight", "corner radius"),
                Measure(sides, "bottomLeft", "corner radius"),
                Measure(sides, "bottomRight", "corner radius")),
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

    private static ImageSource ParseImage(string text) => Pictures.Load(text);

    private static SolidColorBrush ParseBrush(string text) => new(ParseColor(text));

    private static void PackFields(
        string primitive,
        string property,
        PropertyTables.PropertyDescriptor described,
        Fields fields,
        Builder builder,
        List<Slot> slots)
    {
        var index = described.Kind switch
        {
            ValueKind.Rect => Add(builder.Rects, RectFrom(fields, property)),
            ValueKind.Shadow => Add(builder.Shadows, ShadowFrom(fields, property)),
            ValueKind.Edges => Add(builder.Edges, EdgesFrom(fields, property)),
            ValueKind.Shape => Add(builder.Shapes, ShapeFrom(fields, property)),
            ValueKind.Geometry => Add(builder.Geometries, GeometryFrom(fields, property)),
            ValueKind.Formatted => Add(builder.Formatted, FormattedFrom(fields, property)),
            ValueKind.Content => Add(builder.Contents, ContentFrom(fields, property)),
            ValueKind.ItemsLayout => Add(builder.ItemLayouts, ItemsLayoutFrom(fields, property)),
            ValueKind.Radius => Add(builder.Radii, RadiusFrom(fields, property)),
            _ => throw new FormatException($"Property '{property}' on '{primitive}' does not take an object."),
        };
        slots.Add(new Slot(described.Id, described.Kind, described.Token, index, false));
    }

    private static CornerRadius RadiusFrom(Fields fields, string property)
    {
        return fields.Values.ContainsKey("topLeft")
            ? new CornerRadius(
                NumberField(fields, "topLeft", property),
                NumberField(fields, "topRight", property),
                NumberField(fields, "bottomLeft", property),
                NumberField(fields, "bottomRight", property))
            : new CornerRadius(
                NumberField(fields, "left", property),
                NumberField(fields, "top", property),
                NumberField(fields, "right", property),
                NumberField(fields, "bottom", property));
    }

    private static int ParseVisual(string text) =>
        text.Equals("Default", StringComparison.OrdinalIgnoreCase) ? 0
        : text.Equals("MatchParent", StringComparison.OrdinalIgnoreCase) ? 1
        : throw new FormatException($"'{text}' is not a visual.");

    private static IVisual VisualOf(int code)
    {
        return code switch
        {
            0 => VisualMarker.Default,
            1 => VisualMarker.MatchParent,
            _ => throw new FormatException("A visual is Default or MatchParent."),
        };
    }

    private static RectRecord RectFrom(Fields fields, string property) => new(
        NumberField(fields, "x", property),
        NumberField(fields, "y", property),
        NumberField(fields, "width", property),
        NumberField(fields, "height", property));

    private static RectRecord RectFrom(JsonNode? node)
    {
        return node is JsonObject sides
            ? new RectRecord(Measure(sides, "x", "rectangle"), Measure(sides, "y", "rectangle"), Measure(sides, "width", "rectangle"), Measure(sides, "height", "rectangle"))
            : throw new FormatException("A rectangle needs x, y, width, and height.");
    }

    private static ShadowRecord ShadowFrom(Fields fields, string property)
    {
        return fields.Values.TryGetValue("offset", out var offset) && offset is Fields point
            ? new ShadowRecord(
                ParseColor(TextField(fields, "brush", property)),
                (float)NumberField(fields, "radius", property),
                (float)NumberField(fields, "opacity", property),
                NumberField(point, "x", property),
                NumberField(point, "y", property))
            : throw new FormatException($"Property '{property}' needs 'offset'.");
    }

    private static ShadowRecord ShadowFrom(JsonNode? node)
    {
        return node is JsonObject shadow && shadow["offset"] is JsonObject point
            ? new ShadowRecord(
                ParseColor(Word(shadow, "brush", "shadow")),
                (float)Measure(shadow, "radius", "shadow"),
                (float)Measure(shadow, "opacity", "shadow"),
                Measure(point, "x", "shadow"),
                Measure(point, "y", "shadow"))
            : throw new FormatException("A shadow needs brush, radius, opacity, and offset.");
    }

    private static SafeAreaEdges EdgesFrom(Fields fields, string property)
    {
        return fields.Values.ContainsKey("left")
            ? new SafeAreaEdges(
                Region(TextField(fields, "left", property)),
                Region(TextField(fields, "top", property)),
                Region(TextField(fields, "right", property)),
                Region(TextField(fields, "bottom", property)))
            : new SafeAreaEdges(
                Region(TextField(fields, "horizontal", property)),
                Region(TextField(fields, "vertical", property)));
    }

    private static SafeAreaEdges EdgesFrom(JsonNode? node)
    {
        return node switch
        {
            JsonValue value when value.TryGetValue<string>(out var text) => new SafeAreaEdges(Region(text)),
            JsonObject sides when sides.ContainsKey("left") => new SafeAreaEdges(
                Region(Word(sides, "left", "safe area")),
                Region(Word(sides, "top", "safe area")),
                Region(Word(sides, "right", "safe area")),
                Region(Word(sides, "bottom", "safe area"))),
            JsonObject sides => new SafeAreaEdges(
                Region(Word(sides, "horizontal", "safe area")),
                Region(Word(sides, "vertical", "safe area"))),
            _ => throw new FormatException("A safe area needs a region name."),
        };
    }

    private static DoubleCollection ParseDashes(string text)
    {
        var dashes = new DoubleCollection();
        foreach (var part in Parts(text, "dash list"))
        {
            dashes.Add(double.TryParse(part, NumberStyles.Float, CultureInfo.InvariantCulture, out var dash)
                ? dash
                : throw new FormatException($"'{part}' is not a dash length."));
        }

        return dashes;
    }

    private static DoubleCollection DashesFrom(JsonNode? node)
    {
        if (node is JsonValue value && value.TryGetValue<string>(out var text))
        {
            return ParseDashes(text);
        }

        if (node is not JsonArray array || array.Count == 0)
        {
            throw new FormatException("A dash list needs a length.");
        }

        var dashes = new DoubleCollection();
        foreach (var item in array)
        {
            dashes.Add(item is JsonValue entry && entry.TryGetValue<double>(out var dash)
                ? dash
                : throw new FormatException("A dash list needs numbers."));
        }

        return dashes;
    }

    private static string[] Parts(string text, string label)
    {
        var parts = text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 0
            ? throw new FormatException($"A {label} needs a length.")
            : parts;
    }

    private static SafeAreaRegions Region(string text)
    {
        SafeAreaRegions region = default;
        var any = false;
        foreach (var part in text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (!Enum.TryParse(part, ignoreCase: true, out SafeAreaRegions parsed))
            {
                throw new FormatException($"'{text}' is not a safe area.");
            }

            region |= parsed;
            any = true;
        }

        return any ? region : throw new FormatException($"'{text}' is not a safe area.");
    }

    private static double NumberField(Fields fields, string name, string property)
    {
        return fields.Values.TryGetValue(name, out var value) && value is Literal literal && literal is Number number
            ? number.Value
            : throw new FormatException($"Property '{property}' needs '{name}'.");
    }

    private static string TextField(Fields fields, string name, string property)
    {
        return fields.Values.TryGetValue(name, out var value) && value is Literal literal && literal is Text text
            ? text.Value
            : throw new FormatException($"Property '{property}' needs '{name}'.");
    }

    private static double Measure(JsonObject sides, string name, string label)
    {
        return sides[name] is JsonValue value && value.TryGetValue<double>(out var side)
            ? side
            : throw new FormatException($"A {label} needs '{name}'.");
    }

    private static string Word(JsonObject sides, string name, string label)
    {
        return sides[name] is JsonValue value && value.TryGetValue<string>(out var text)
            ? text
            : throw new FormatException($"A {label} needs '{name}'.");
    }

    private static ShapeRecord ShapeFrom(Fields fields, string property)
    {
        var type = ShapeType(TextField(fields, "type", property), property);
        var corner = CornerOf(fields, "cornerRadius", property);
        return new ShapeRecord(type, RoundCorner(type, corner, property));
    }

    private static ShapeRecord ShapeFrom(JsonNode? node)
    {
        if (node is not JsonObject shape)
        {
            throw new FormatException("A stroke shape needs a type.");
        }

        var type = ShapeType(Word(shape, "type", "shape"), "strokeShape");
        var corner = shape.ContainsKey("cornerRadius") ? Radius(shape["cornerRadius"]) : UnsetCorner;
        return new ShapeRecord(type, RoundCorner(type, corner, "strokeShape"));
    }

    private static MauiReactor.Shapes.IShape ShapeOf(ShapeRecord record)
    {
        if (record.Type is "Rectangle")
        {
            return new MauiReactor.Shapes.Rectangle();
        }

        if (record.Type is "Ellipse")
        {
            return new MauiReactor.Shapes.Ellipse();
        }

        var round = new MauiReactor.Shapes.RoundRectangle();
        ApplyCorner(record.Corner, value => MauiReactor.Shapes.RoundRectangleExtensions.CornerRadius(round, value), (topLeft, topRight, bottomLeft, bottomRight) => MauiReactor.Shapes.RoundRectangleExtensions.CornerRadius(round, topLeft, topRight, bottomLeft, bottomRight));
        return round;
    }

    private static GeometryRecord GeometryFrom(Fields fields, string property)
    {
        var type = ShapeType(TextField(fields, "type", property), property);
        var corner = RoundCorner(type, CornerOf(fields, "cornerRadius", property), property);
        return type is "Ellipse"
            ? new GeometryRecord(
                type,
                NumberField(fields, "x", property),
                NumberField(fields, "y", property),
                NumberField(fields, "radiusX", property),
                NumberField(fields, "radiusY", property),
                corner)
            : new GeometryRecord(
                type,
                NumberField(fields, "x", property),
                NumberField(fields, "y", property),
                NumberField(fields, "width", property),
                NumberField(fields, "height", property),
                corner);
    }

    private static GeometryRecord GeometryFrom(JsonNode? node)
    {
        if (node is not JsonObject geometry)
        {
            throw new FormatException("A clip needs a type.");
        }

        var type = ShapeType(Word(geometry, "type", "clip"), "clip");
        var corner = RoundCorner(type, geometry.ContainsKey("cornerRadius") ? Radius(geometry["cornerRadius"]) : UnsetCorner, "clip");
        return type is "Ellipse"
            ? new GeometryRecord(type, Measure(geometry, "x", "clip"), Measure(geometry, "y", "clip"), Measure(geometry, "radiusX", "clip"), Measure(geometry, "radiusY", "clip"), corner)
            : new GeometryRecord(type, Measure(geometry, "x", "clip"), Measure(geometry, "y", "clip"), Measure(geometry, "width", "clip"), Measure(geometry, "height", "clip"), corner);
    }

    private static MauiReactor.Shapes.IGeometry GeometryOf(GeometryRecord record)
    {
        if (record.Type is "Ellipse")
        {
            var ellipse = new MauiReactor.Shapes.EllipseGeometry();
            MauiReactor.Shapes.EllipseGeometryExtensions.Center(ellipse, record.X, record.Y);
            MauiReactor.Shapes.EllipseGeometryExtensions.RadiusX(ellipse, record.Width);
            MauiReactor.Shapes.EllipseGeometryExtensions.RadiusY(ellipse, record.Height);
            return ellipse;
        }

        var rect = new Rect(record.X, record.Y, record.Width, record.Height);
        if (record.Type is "Rectangle")
        {
            var geometry = new MauiReactor.Shapes.RectangleGeometry();
            MauiReactor.Shapes.RectangleGeometryExtensions.Rect(geometry, rect);
            return geometry;
        }

        var round = new MauiReactor.Shapes.RoundRectangleGeometry();
        MauiReactor.Shapes.RoundRectangleGeometryExtensions.Rect(round, rect);
        ApplyCorner(record.Corner, value => MauiReactor.Shapes.RoundRectangleGeometryExtensions.CornerRadius(round, value), (topLeft, topRight, bottomLeft, bottomRight) => MauiReactor.Shapes.RoundRectangleGeometryExtensions.CornerRadius(round, topLeft, topRight, bottomLeft, bottomRight));
        return round;
    }

    private static string ShapeType(string type, string property) =>
        type.Equals("Rectangle", StringComparison.OrdinalIgnoreCase) ? "Rectangle"
        : type.Equals("Ellipse", StringComparison.OrdinalIgnoreCase) ? "Ellipse"
        : type.Equals("RoundRectangle", StringComparison.OrdinalIgnoreCase) ? "RoundRectangle"
        : throw new FormatException($"Property '{property}' needs Rectangle, Ellipse, or RoundRectangle.");

    private static CornerRadius RoundCorner(string type, CornerRadius corner, string property)
    {
        return type is "RoundRectangle" || double.IsNaN(corner.TopLeft)
            ? corner
            : throw new FormatException($"Property '{property}' keeps a corner radius on a round rectangle.");
    }

    private static CornerRadius CornerOf(Fields fields, string name, string property)
    {
        return !fields.Values.TryGetValue(name, out var value)
            ? UnsetCorner
            : value is Literal literal && literal is Number number
                ? new CornerRadius(number.Value)
                : value is Fields sides
                    ? RadiusFrom(sides, property)
                    : throw new FormatException($"Property '{property}' needs a corner radius.");
    }

    private static void ApplyCorner(CornerRadius corner, Action<double> uniform, Action<double, double, double, double> distinct)
    {
        if (double.IsNaN(corner.TopLeft))
        {
            return;
        }

        if (corner.TopLeft == corner.TopRight && corner.TopLeft == corner.BottomLeft && corner.TopLeft == corner.BottomRight)
        {
            uniform(corner.TopLeft);
            return;
        }

        distinct(corner.TopLeft, corner.TopRight, corner.BottomLeft, corner.BottomRight);
    }

    private static CornerRadius UnsetCorner => new(double.NaN);

    private static FormattedRecord FormattedFrom(Fields fields, string property)
    {
        if (fields.Values.Count == 0)
        {
            throw new FormatException($"Property '{property}' needs a span.");
        }

        var spans = new SpanRecord[fields.Values.Count];
        var index = 0;
        foreach (var field in fields.Values)
        {
            spans[index++] = field.Value is Fields span
                ? SpanFrom(span, property)
                : throw new FormatException($"Property '{property}' needs a span.");
        }

        return new FormattedRecord(spans);
    }

    private static FormattedRecord FormattedFrom(JsonNode? node)
    {
        if (node is not JsonObject formatted || formatted.Count == 0)
        {
            throw new FormatException("Formatted text needs a span.");
        }

        var spans = new SpanRecord[formatted.Count];
        var index = 0;
        foreach (var field in formatted)
        {
            spans[index++] = field.Value is JsonObject span
                ? new SpanRecord(Word(span, "text", "span"), OptionalWord(span, "textColor"), OptionalMeasure(span, "fontSize"), OptionalWord(span, "fontAttributes"), OptionalWord(span, "fontFamily"))
                : throw new FormatException("Formatted text needs a span.");
        }

        return new FormattedRecord(spans);
    }

    private static SpanRecord SpanFrom(Fields fields, string property) => new(
        TextField(fields, "text", property),
        OptionalText(fields, "textColor", property),
        OptionalNumber(fields, "fontSize", property),
        OptionalText(fields, "fontAttributes", property),
        OptionalText(fields, "fontFamily", property));

    private static FormattedString FormattedOf(FormattedRecord record)
    {
        var formatted = new FormattedString();
        foreach (var span in record.Spans)
        {
            var item = new Span { Text = span.Text };
            if (span.TextColor is not null)
            {
                item.TextColor = ParseColor(span.TextColor);
            }

            if (!double.IsNaN(span.FontSize))
            {
                item.FontSize = span.FontSize;
            }

            if (span.FontAttributes is not null)
            {
                item.FontAttributes = Enum.TryParse<FontAttributes>(span.FontAttributes, ignoreCase: true, out var attributes)
                    ? attributes
                    : throw new FormatException($"'{span.FontAttributes}' is not a font attribute.");
            }

            if (span.FontFamily is not null)
            {
                item.FontFamily = span.FontFamily;
            }

            formatted.Spans.Add(item);
        }

        return formatted;
    }

    private static ContentRecord ContentFrom(Fields fields, string property) =>
        new(TextField(fields, "position", property), NumberField(fields, "spacing", property));

    private static ContentRecord ContentFrom(JsonNode? node)
    {
        return node is JsonObject content
            ? new ContentRecord(Word(content, "position", "content layout"), Measure(content, "spacing", "content layout"))
            : throw new FormatException("A content layout needs a position and a spacing.");
    }

    private static Button.ButtonContentLayout ContentOf(ContentRecord record)
    {
        return Enum.TryParse<Button.ButtonContentLayout.ImagePosition>(record.Position, ignoreCase: true, out var position)
            ? new Button.ButtonContentLayout(position, record.Spacing)
            : throw new FormatException($"'{record.Position}' is not a content position.");
    }

    private static ItemsLayoutRecord ItemsLayoutFrom(Fields fields, string property) => CheckedLayout(new(
        Horizontal(TextField(fields, "orientation", property)),
        WholeSpan(OptionalNumber(fields, "span", property), property),
        OptionalNumber(fields, "itemSpacing", property),
        OptionalNumber(fields, "horizontalItemSpacing", property),
        OptionalNumber(fields, "verticalItemSpacing", property)));

    private static ItemsLayoutRecord ItemsLayoutFrom(JsonNode? node) =>
        node is JsonObject layout
            ? CheckedLayout(new ItemsLayoutRecord(
            Horizontal(Word(layout, "orientation", "items layout")),
            WholeSpan(OptionalMeasure(layout, "span"), "itemsLayout"),
            OptionalMeasure(layout, "itemSpacing"),
            OptionalMeasure(layout, "horizontalItemSpacing"),
            OptionalMeasure(layout, "verticalItemSpacing")))
        : throw new FormatException("An items layout needs an orientation.");

    private static ItemsLayoutRecord CheckedLayout(ItemsLayoutRecord record) =>
        record.Span > 0 && !double.IsNaN(record.ItemSpacing)
            ? throw new FormatException("A grid items layout uses horizontalItemSpacing and verticalItemSpacing.")
            : record.Span == 0 && (!double.IsNaN(record.HorizontalSpacing) || !double.IsNaN(record.VerticalSpacing))
                ? throw new FormatException("A linear items layout uses itemSpacing.")
                : record;

    private static MauiReactor.IItemsLayout ItemsLayoutOf(ItemsLayoutRecord record)
    {
        if (record.Span > 0)
        {
            var grid = record.Horizontal
                ? (MauiReactor.IGridItemsLayout)new MauiReactor.HorizontalGridItemsLayout()
                : new MauiReactor.VerticalGridItemsLayout();
            MauiReactor.GridItemsLayoutExtensions.Span(grid, record.Span);
            if (!double.IsNaN(record.HorizontalSpacing))
            {
                MauiReactor.GridItemsLayoutExtensions.HorizontalItemSpacing(grid, record.HorizontalSpacing);
            }

            if (!double.IsNaN(record.VerticalSpacing))
            {
                MauiReactor.GridItemsLayoutExtensions.VerticalItemSpacing(grid, record.VerticalSpacing);
            }

            return grid;
        }

        var linear = record.Horizontal
            ? (MauiReactor.ILinearItemsLayout)new MauiReactor.HorizontalLinearItemsLayout()
            : new MauiReactor.VerticalLinearItemsLayout();
        if (!double.IsNaN(record.ItemSpacing))
        {
            MauiReactor.LinearItemsLayoutExtensions.ItemSpacing(linear, record.ItemSpacing);
        }

        return linear;
    }

    private static bool Horizontal(string orientation) =>
        orientation.Equals("Horizontal", StringComparison.OrdinalIgnoreCase) ? true
        : orientation.Equals("Vertical", StringComparison.OrdinalIgnoreCase) ? false
        : throw new FormatException($"'{orientation}' is not an items orientation.");

    private static int WholeSpan(double span, string property) =>
        double.IsNaN(span) ? 0
        : span == Math.Truncate(span) && span >= 1 && span <= int.MaxValue ? (int)span
        : throw new FormatException($"Property '{property}' needs a span of at least 1.");

    private static SourceRecord SourceFromText(string text)
    {
        var parts = Parts(text, "item list");
        var items = new object[parts.Length];
        for (var index = 0; index < parts.Length; index++)
        {
            items[index] = parts[index];
        }

        return new SourceRecord(items);
    }

    private static SourceRecord SourceFrom(JsonNode? node)
    {
        if (node is JsonValue value && value.TryGetValue<string>(out var text))
        {
            return SourceFromText(text);
        }

        if (node is not JsonArray array || array.Count == 0)
        {
            throw new FormatException("An item list needs a length.");
        }

        var items = new object[array.Count];
        for (var index = 0; index < array.Count; index++)
        {
            items[index] = ItemFrom(array[index]);
        }

        return new SourceRecord(items);
    }

    private static object ItemFrom(JsonNode? node) =>
        node is JsonValue text && text.TryGetValue<string>(out var word) ? word
        : node is JsonValue number && number.TryGetValue<double>(out var parsed) ? parsed
        : throw new FormatException("An item needs text or a number.");

    private static double OptionalNumber(Fields fields, string name, string property) =>
        !fields.Values.TryGetValue(name, out var value) ? double.NaN
        : value is Literal literal && literal is Number number ? number.Value
        : throw new FormatException($"Property '{property}' needs '{name}'.");

    private static string? OptionalText(Fields fields, string name, string property) =>
        !fields.Values.TryGetValue(name, out var value) ? null
        : value is Literal literal && literal is Text text ? text.Value
        : throw new FormatException($"Property '{property}' needs '{name}'.");

    private static double OptionalMeasure(JsonObject sides, string name) =>
        sides[name] is null ? double.NaN
        : sides[name] is JsonValue value && value.TryGetValue<double>(out var side) ? side
        : throw new FormatException($"A value needs '{name}'.");

    private static string? OptionalWord(JsonObject sides, string name) =>
        sides[name] is null ? null
        : sides[name] is JsonValue value && value.TryGetValue<string>(out var text) ? text
        : throw new FormatException($"A value needs '{name}'.");

    private sealed record RectRecord(double X, double Y, double Width, double Height);

    private sealed record ShadowRecord(Color Brush, float Radius, float Opacity, double X, double Y);

    private sealed record ShapeRecord(string Type, CornerRadius Corner);

    private sealed record GeometryRecord(string Type, double X, double Y, double Width, double Height, CornerRadius Corner);

    private sealed record SpanRecord(string Text, string? TextColor, double FontSize, string? FontAttributes, string? FontFamily);

    private sealed record FormattedRecord(SpanRecord[] Spans);

    private sealed record ContentRecord(string Position, double Spacing);

    private sealed record ItemsLayoutRecord(bool Horizontal, int Span, double ItemSpacing, double HorizontalSpacing, double VerticalSpacing);

    private sealed record SourceRecord(object[] Items);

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

        public List<RectRecord> Rects { get; } = [];

        public List<ShadowRecord> Shadows { get; } = [];

        public List<SafeAreaEdges> Edges { get; } = [];

        public List<DoubleCollection> Dashes { get; } = [];

        public List<ShapeRecord> Shapes { get; } = [];

        public List<GeometryRecord> Geometries { get; } = [];

        public List<FormattedRecord> Formatted { get; } = [];

        public List<ContentRecord> Contents { get; } = [];

        public List<ItemsLayoutRecord> ItemLayouts { get; } = [];

        public List<SourceRecord> Sources { get; } = [];

        public List<object> Items { get; } = [];

        public List<Formula> Formulas { get; } = [];

        public List<string> ImageSources { get; } = [];

        public List<string> KeyboardNames { get; } = [];

        public string? Description { get; set; }

        public int DescriptionFormula { get; set; } = -1;

        public int Heading { get; set; } = -1;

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
            [.. Rects],
            [.. Shadows],
            [.. Edges],
            [.. Dashes],
            [.. Shapes],
            [.. Geometries],
            [.. Formatted],
            [.. Contents],
            [.. ItemLayouts],
            [.. Sources],
            [.. Items],
            [.. Formulas],
            [.. ImageSources],
            [.. KeyboardNames],
            new Reading(Description, DescriptionFormula, Heading));
    }

    private readonly record struct Reading(string? Description, int DescriptionFormula, int Heading)
    {
        public static Reading None { get; } = new(null, -1, -1);

        public bool IsEmpty => Description is null && DescriptionFormula < 0 && Heading < 0;
    }
}
