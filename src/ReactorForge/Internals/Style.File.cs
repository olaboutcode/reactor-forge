using MauiThickness = Microsoft.Maui.Thickness;
using SafeAreaEdges = Microsoft.Maui.SafeAreaEdges;

namespace ReactorForge.Internals;

internal sealed partial class Style
{
    internal bool TryExport(BinaryWriter writer)
    {
        if (ImageSources.Length != Images.Length || KeyboardNames.Length != Keyboards.Length || !Supported())
        {
            return false;
        }

        writer.Write(PrimitiveId);
        writer.Write(Primitive);
        WriteSlots(writer);
        WriteScalars(writer);
        WriteRecords(writer);
        writer.Write(Formulas.Length);
        for (var index = 0; index < Formulas.Length; index++)
        {
            LoweredFile.WriteFormula(writer, Formulas[index]);
        }

        WriteText(writer, ImageSources);
        WriteText(writer, KeyboardNames);
        LoweredFile.WriteOptional(writer, Spoken.Description);
        writer.Write(Spoken.DescriptionFormula);
        writer.Write(Spoken.Heading);
        return true;
    }

    internal static Style Import(BinaryReader reader)
    {
        var primitiveId = reader.ReadUInt16();
        var primitive = reader.ReadString();
        var slots = ReadSlots(reader);
        var colors = ReadColors(reader);
        var numbers = ReadDoubles(reader);
        var floats = ReadFloats(reader);
        var ints = ReadInts(reader);
        var flags = ReadFlags(reader);
        var texts = ReadText(reader);
        var thicknesses = ReadThicknesses(reader);
        var radii = ReadRadii(reader);
        var enums = ReadInts(reader);
        var dates = ReadDates(reader);
        var times = ReadTimes(reader);
        return Rest(reader, primitiveId, primitive, slots, colors, numbers, floats, ints, flags, texts, thicknesses, radii, enums, dates, times);
    }

    private static Style Rest(
        BinaryReader reader,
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
        TimeSpan[] times)
    {
        var layouts = ReadLayouts(reader);
        var lengths = ReadLengths(reader);
        var keyboards = ReadKeyboards(reader);
        var images = ReadImages(reader);
        var brushes = ReadBrushes(reader);
        var rects = ReadRects(reader);
        var shadows = ReadShadows(reader);
        var edges = ReadEdges(reader);
        var dashes = ReadDashes(reader);
        var shapes = ReadShapes(reader);
        var geometries = ReadGeometries(reader);
        var formatted = ReadFormatted(reader);
        var contents = ReadContents(reader);
        var itemLayouts = ReadItemLayouts(reader);
        var sources = ReadSources(reader);
        var items = ReadItems(reader);
        var formulas = ReadFormulas(reader);
        var imageSources = ReadText(reader);
        var keyboardNames = ReadText(reader);
        var spoken = new Reading(LoweredFile.ReadOptional(reader), reader.ReadInt32(), reader.ReadInt32());
        return new Style(
            primitiveId,
            primitive,
            slots,
            colors,
            numbers,
            floats,
            ints,
            flags,
            texts,
            thicknesses,
            radii,
            enums,
            dates,
            times,
            layouts,
            lengths,
            keyboards,
            images,
            brushes,
            rects,
            shadows,
            edges,
            dashes,
            shapes,
            geometries,
            formatted,
            contents,
            itemLayouts,
            sources,
            items,
            formulas,
            imageSources,
            keyboardNames,
            spoken);
    }

    private bool Supported()
    {
        for (var index = 0; index < Brushes.Length; index++)
        {
            if (Brushes[index] is not SolidColorBrush)
            {
                return false;
            }
        }

        return ItemsOf(Items) && SourcesOf();
    }

    private bool SourcesOf()
    {
        for (var index = 0; index < Sources.Length; index++)
        {
            if (!ItemsOf(Sources[index].Items))
            {
                return false;
            }
        }

        return true;
    }

    private static bool ItemsOf(object[] items)
    {
        for (var index = 0; index < items.Length; index++)
        {
            if (items[index] is not (string or double))
            {
                return false;
            }
        }

        return true;
    }

    private void WriteSlots(BinaryWriter writer)
    {
        writer.Write(Slots.Length);
        for (var index = 0; index < Slots.Length; index++)
        {
            var slot = Slots[index];
            writer.Write(slot.Id);
            writer.Write((byte)slot.Kind);
            writer.Write(slot.Token);
            writer.Write(slot.Index);
            writer.Write(slot.Expression);
        }
    }

    private void WriteScalars(BinaryWriter writer)
    {
        WriteColors(writer, Colors);
        WriteDoubles(writer, Numbers);
        WriteFloats(writer, Floats);
        WriteInts(writer, Ints);
        WriteFlags(writer, Flags);
        WriteText(writer, Texts);
        WriteThicknesses(writer, Thicknesses);
        WriteRadii(writer, Radii);
        WriteInts(writer, Enums);
        WriteDates(writer, Dates);
        WriteTimes(writer, Times);
        WriteLayouts(writer, Layouts);
        WriteLengths(writer, Lengths);
        WriteText(writer, KeyboardNames);
        WriteText(writer, ImageSources);
        WriteBrushes(writer, Brushes);
    }

    private void WriteRecords(BinaryWriter writer)
    {
        WriteRects(writer);
        WriteShadows(writer);
        WriteEdges(writer);
        WriteDashes(writer);
        WriteShapes(writer);
        WriteGeometries(writer);
        WriteFormatted(writer);
        WriteContents(writer);
        WriteItemLayouts(writer);
        WriteSources(writer);
        WriteItems(writer);
    }

    private static void WriteColors(BinaryWriter writer, Color[] values)
    {
        writer.Write(values.Length);
        foreach (var color in values)
        {
            writer.Write(color.Red);
            writer.Write(color.Green);
            writer.Write(color.Blue);
            writer.Write(color.Alpha);
        }
    }

    private static void WriteDoubles(BinaryWriter writer, double[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value);
        }
    }

    private static void WriteFloats(BinaryWriter writer, float[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value);
        }
    }

    private static void WriteInts(BinaryWriter writer, int[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value);
        }
    }

    private static void WriteFlags(BinaryWriter writer, bool[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value);
        }
    }

    private static void WriteText(BinaryWriter writer, string[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value);
        }
    }

    private static void WriteThicknesses(BinaryWriter writer, MauiThickness[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value.Left);
            writer.Write(value.Top);
            writer.Write(value.Right);
            writer.Write(value.Bottom);
        }
    }

    private static void WriteRadii(BinaryWriter writer, CornerRadius[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value.TopLeft);
            writer.Write(value.TopRight);
            writer.Write(value.BottomLeft);
            writer.Write(value.BottomRight);
        }
    }

    private static void WriteDates(BinaryWriter writer, DateTime[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value.Ticks);
            writer.Write((byte)value.Kind);
        }
    }

    private static void WriteTimes(BinaryWriter writer, TimeSpan[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value.Ticks);
        }
    }

    private static void WriteLayouts(BinaryWriter writer, LayoutOptions[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write((int)value.Alignment);
            writer.Write(value.Expands);
        }
    }

    private static void WriteLengths(BinaryWriter writer, GridLength[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            writer.Write(value.Value);
            writer.Write((int)value.GridUnitType);
        }
    }

    private static void WriteBrushes(BinaryWriter writer, Brush[] values)
    {
        writer.Write(values.Length);
        foreach (var value in values)
        {
            var color = ((SolidColorBrush)value).Color;
            writer.Write(color.Red);
            writer.Write(color.Green);
            writer.Write(color.Blue);
            writer.Write(color.Alpha);
        }
    }

    private void WriteRects(BinaryWriter writer)
    {
        writer.Write(Rects.Length);
        foreach (var value in Rects)
        {
            writer.Write(value.X);
            writer.Write(value.Y);
            writer.Write(value.Width);
            writer.Write(value.Height);
        }
    }

    private void WriteShadows(BinaryWriter writer)
    {
        writer.Write(Shadows.Length);
        foreach (var value in Shadows)
        {
            writer.Write(value.Brush.Red);
            writer.Write(value.Brush.Green);
            writer.Write(value.Brush.Blue);
            writer.Write(value.Brush.Alpha);
            writer.Write(value.Radius);
            writer.Write(value.Opacity);
            writer.Write(value.X);
            writer.Write(value.Y);
        }
    }

    private void WriteEdges(BinaryWriter writer)
    {
        writer.Write(Edges.Length);
        foreach (var value in Edges)
        {
            writer.Write((int)value.Left);
            writer.Write((int)value.Top);
            writer.Write((int)value.Right);
            writer.Write((int)value.Bottom);
        }
    }

    private void WriteDashes(BinaryWriter writer)
    {
        writer.Write(Dashes.Length);
        foreach (var value in Dashes)
        {
            writer.Write(value.Count);
            foreach (var dash in value)
            {
                writer.Write(dash);
            }
        }
    }

    private void WriteShapes(BinaryWriter writer)
    {
        writer.Write(Shapes.Length);
        foreach (var value in Shapes)
        {
            writer.Write(value.Type);
            WriteRadius(writer, value.Corner);
        }
    }

    private void WriteGeometries(BinaryWriter writer)
    {
        writer.Write(Geometries.Length);
        foreach (var value in Geometries)
        {
            writer.Write(value.Type);
            writer.Write(value.X);
            writer.Write(value.Y);
            writer.Write(value.Width);
            writer.Write(value.Height);
            WriteRadius(writer, value.Corner);
        }
    }

    private void WriteFormatted(BinaryWriter writer)
    {
        writer.Write(Formatted.Length);
        foreach (var value in Formatted)
        {
            writer.Write(value.Spans.Length);
            foreach (var span in value.Spans)
            {
                writer.Write(span.Text);
                LoweredFile.WriteOptional(writer, span.TextColor);
                writer.Write(span.FontSize);
                LoweredFile.WriteOptional(writer, span.FontAttributes);
                LoweredFile.WriteOptional(writer, span.FontFamily);
            }
        }
    }

    private void WriteContents(BinaryWriter writer)
    {
        writer.Write(Contents.Length);
        foreach (var value in Contents)
        {
            writer.Write(value.Position);
            writer.Write(value.Spacing);
        }
    }

    private void WriteItemLayouts(BinaryWriter writer)
    {
        writer.Write(ItemLayouts.Length);
        foreach (var value in ItemLayouts)
        {
            writer.Write(value.Horizontal);
            writer.Write(value.Span);
            writer.Write(value.ItemSpacing);
            writer.Write(value.HorizontalSpacing);
            writer.Write(value.VerticalSpacing);
        }
    }

    private void WriteSources(BinaryWriter writer)
    {
        writer.Write(Sources.Length);
        foreach (var value in Sources)
        {
            WriteObjects(writer, value.Items);
        }
    }

    private void WriteItems(BinaryWriter writer) => WriteObjects(writer, Items);

    private static void WriteObjects(BinaryWriter writer, object[] items)
    {
        writer.Write(items.Length);
        foreach (var item in items)
        {
            if (item is string text)
            {
                writer.Write((byte)1);
                writer.Write(text);
            }
            else
            {
                writer.Write((byte)2);
                writer.Write((double)item);
            }
        }
    }

    private static void WriteRadius(BinaryWriter writer, CornerRadius value)
    {
        writer.Write(value.TopLeft);
        writer.Write(value.TopRight);
        writer.Write(value.BottomLeft);
        writer.Write(value.BottomRight);
    }

    private static Slot[] ReadSlots(BinaryReader reader)
    {
        var slots = new Slot[reader.ReadInt32()];
        for (var index = 0; index < slots.Length; index++)
        {
            slots[index] = new Slot(reader.ReadUInt16(), (ValueKind)reader.ReadByte(), reader.ReadUInt16(), reader.ReadInt32(), reader.ReadBoolean());
        }

        return slots;
    }

    private static Color[] ReadColors(BinaryReader reader)
    {
        var values = new Color[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = Color.FromRgba(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        }

        return values;
    }

    private static double[] ReadDoubles(BinaryReader reader)
    {
        var values = new double[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = reader.ReadDouble();
        }

        return values;
    }

    private static float[] ReadFloats(BinaryReader reader)
    {
        var values = new float[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = reader.ReadSingle();
        }

        return values;
    }

    private static int[] ReadInts(BinaryReader reader)
    {
        var values = new int[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = reader.ReadInt32();
        }

        return values;
    }

    private static bool[] ReadFlags(BinaryReader reader)
    {
        var values = new bool[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = reader.ReadBoolean();
        }

        return values;
    }

    private static string[] ReadText(BinaryReader reader)
    {
        var values = new string[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = reader.ReadString();
        }

        return values;
    }

    private static MauiThickness[] ReadThicknesses(BinaryReader reader)
    {
        var values = new MauiThickness[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new MauiThickness(reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble());
        }

        return values;
    }

    private static CornerRadius[] ReadRadii(BinaryReader reader)
    {
        var values = new CornerRadius[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = ReadRadius(reader);
        }

        return values;
    }

    private static DateTime[] ReadDates(BinaryReader reader)
    {
        var values = new DateTime[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new DateTime(reader.ReadInt64(), (DateTimeKind)reader.ReadByte());
        }

        return values;
    }

    private static TimeSpan[] ReadTimes(BinaryReader reader)
    {
        var values = new TimeSpan[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new TimeSpan(reader.ReadInt64());
        }

        return values;
    }

    private static LayoutOptions[] ReadLayouts(BinaryReader reader)
    {
        var values = new LayoutOptions[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new LayoutOptions((LayoutAlignment)reader.ReadInt32(), reader.ReadBoolean());
        }

        return values;
    }

    private static GridLength[] ReadLengths(BinaryReader reader)
    {
        var values = new GridLength[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new GridLength(reader.ReadDouble(), (GridUnitType)reader.ReadInt32());
        }

        return values;
    }

    private static Keyboard[] ReadKeyboards(BinaryReader reader)
    {
        var names = ReadText(reader);
        var values = new Keyboard[names.Length];
        for (var index = 0; index < names.Length; index++)
        {
            values[index] = PropertyTables.ParseKeyboard(names[index]);
        }

        return values;
    }

    private static ImageSource[] ReadImages(BinaryReader reader)
    {
        var names = ReadText(reader);
        var values = new ImageSource[names.Length];
        for (var index = 0; index < names.Length; index++)
        {
            values[index] = Pictures.Load(names[index]);
        }

        return values;
    }

    private static Brush[] ReadBrushes(BinaryReader reader)
    {
        var values = new Brush[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new SolidColorBrush(Color.FromRgba(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
        }

        return values;
    }

    private static RectRecord[] ReadRects(BinaryReader reader)
    {
        var values = new RectRecord[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new RectRecord(reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble());
        }

        return values;
    }

    private static ShadowRecord[] ReadShadows(BinaryReader reader)
    {
        var values = new ShadowRecord[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            var brush = Color.FromRgba(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            values[index] = new ShadowRecord(brush, reader.ReadSingle(), reader.ReadSingle(), reader.ReadDouble(), reader.ReadDouble());
        }

        return values;
    }

    private static SafeAreaEdges[] ReadEdges(BinaryReader reader)
    {
        var values = new SafeAreaEdges[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new SafeAreaEdges(
                (SafeAreaRegions)reader.ReadInt32(),
                (SafeAreaRegions)reader.ReadInt32(),
                (SafeAreaRegions)reader.ReadInt32(),
                (SafeAreaRegions)reader.ReadInt32());
        }

        return values;
    }

    private static DoubleCollection[] ReadDashes(BinaryReader reader)
    {
        var values = new DoubleCollection[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            var dashes = new DoubleCollection();
            var count = reader.ReadInt32();
            for (var dash = 0; dash < count; dash++)
            {
                dashes.Add(reader.ReadDouble());
            }

            values[index] = dashes;
        }

        return values;
    }

    private static ShapeRecord[] ReadShapes(BinaryReader reader)
    {
        var values = new ShapeRecord[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new ShapeRecord(reader.ReadString(), ReadRadius(reader));
        }

        return values;
    }

    private static GeometryRecord[] ReadGeometries(BinaryReader reader)
    {
        var values = new GeometryRecord[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new GeometryRecord(
                reader.ReadString(),
                reader.ReadDouble(),
                reader.ReadDouble(),
                reader.ReadDouble(),
                reader.ReadDouble(),
                ReadRadius(reader));
        }

        return values;
    }

    private static FormattedRecord[] ReadFormatted(BinaryReader reader)
    {
        var values = new FormattedRecord[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            var spans = new SpanRecord[reader.ReadInt32()];
            for (var span = 0; span < spans.Length; span++)
            {
                spans[span] = new SpanRecord(
                    reader.ReadString(),
                    LoweredFile.ReadOptional(reader),
                    reader.ReadDouble(),
                    LoweredFile.ReadOptional(reader),
                    LoweredFile.ReadOptional(reader));
            }

            values[index] = new FormattedRecord(spans);
        }

        return values;
    }

    private static ContentRecord[] ReadContents(BinaryReader reader)
    {
        var values = new ContentRecord[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new ContentRecord(reader.ReadString(), reader.ReadDouble());
        }

        return values;
    }

    private static ItemsLayoutRecord[] ReadItemLayouts(BinaryReader reader)
    {
        var values = new ItemsLayoutRecord[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new ItemsLayoutRecord(
                reader.ReadBoolean(),
                reader.ReadInt32(),
                reader.ReadDouble(),
                reader.ReadDouble(),
                reader.ReadDouble());
        }

        return values;
    }

    private static SourceRecord[] ReadSources(BinaryReader reader)
    {
        var values = new SourceRecord[reader.ReadInt32()];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = new SourceRecord(ReadObjects(reader));
        }

        return values;
    }

    private static object[] ReadItems(BinaryReader reader) => ReadObjects(reader);

    private static object[] ReadObjects(BinaryReader reader)
    {
        var items = new object[reader.ReadInt32()];
        for (var index = 0; index < items.Length; index++)
        {
            items[index] = reader.ReadByte() switch
            {
                1 => reader.ReadString(),
                2 => reader.ReadDouble(),
                _ => throw new InvalidDataException("An item cannot be read."),
            };
        }

        return items;
    }

    private static Formula[] ReadFormulas(BinaryReader reader)
    {
        var formulas = new Formula[reader.ReadInt32()];
        for (var index = 0; index < formulas.Length; index++)
        {
            formulas[index] = LoweredFile.ReadFormula(reader);
        }

        return formulas;
    }

    private static CornerRadius ReadRadius(BinaryReader reader) =>
        new(reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble());
}
