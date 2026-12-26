using System.Collections.Immutable;
using System.Text;
using System.Text.Json;

namespace ReactorForge.Internals;

/// <summary>
/// One lowered document beside the stored structure JSON.
/// The file is the document after <c>Lower</c>, stamped with this build's property catalog.
/// A miss, a new version, or a new catalog deletes it and lowers the JSON once.
/// </summary>
internal static partial class LoweredFile
{
    internal static bool TryWrite(string path, ForgeDocument document)
    {
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var written = false;
        try
        {
            using (var stream = File.Create(temporary))
            using (var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
            {
                written = WriteDocument(writer, document);
                writer.Flush();
            }

            if (!written)
            {
                File.Delete(temporary);
                return false;
            }

            File.Move(temporary, path, overwrite: true);
            return true;
        }
        catch (IOException)
        {
            Delete(temporary);
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            Delete(temporary);
            return false;
        }
    }

    internal static ForgeDocument? TryRead(string path, string json)
    {
        try
        {
            using var stream = File.OpenRead(path);
            using var reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
            var document = ReadDocument(reader);
            if (!string.Equals(document.Version, Forge.VersionOf(json), StringComparison.Ordinal))
            {
                throw new InvalidDataException("The lowered document is a different version.");
            }

            if (MotionHook.Attach is not { } attach)
            {
                return document;
            }

            try
            {
                return attach(document, json);
            }
            catch (Exception)
            {
                Delete(path);
                return null;
            }
        }
        catch (Exception error) when (error is IOException or InvalidDataException or FormatException or JsonException or InvalidOperationException)
        {
            Delete(path);
            return null;
        }
    }

    internal static void WriteFormula(BinaryWriter writer, Formula formula)
    {
        writer.Write(formula.Steps.Length);
        foreach (var step in formula.Steps)
        {
            writer.Write(OpcodeIndex(step.Code));
            writer.Write(step.Arg);
        }

        writer.Write(formula.Literals.Length);
        foreach (var literal in formula.Literals)
        {
            WriteLiteral(writer, literal);
        }

        writer.Write(formula.Paths.Length);
        foreach (var path in formula.Paths)
        {
            writer.Write(path.Length);
            foreach (var segment in path)
            {
                writer.Write(segment);
            }
        }

        writer.Write(formula.Bodies.Length);
        foreach (var body in formula.Bodies)
        {
            WriteFormula(writer, body);
        }
    }

    internal static Formula ReadFormula(BinaryReader reader)
    {
        var steps = new Instruction[reader.ReadInt32()];
        for (var index = 0; index < steps.Length; index++)
        {
            var code = reader.ReadByte();
            if (code >= Opcode.Known.Count)
            {
                throw new InvalidDataException("An opcode cannot be read.");
            }

            steps[index] = new Instruction(Opcode.Known[code], reader.ReadInt32());
        }

        var literals = new Literal[reader.ReadInt32()];
        for (var index = 0; index < literals.Length; index++)
        {
            literals[index] = ReadLiteral(reader);
        }

        var paths = new ImmutableArray<string>[reader.ReadInt32()];
        for (var index = 0; index < paths.Length; index++)
        {
            var segments = new string[reader.ReadInt32()];
            for (var segment = 0; segment < segments.Length; segment++)
            {
                segments[segment] = reader.ReadString();
            }

            paths[index] = ImmutableArray.Create(segments);
        }

        var bodies = new Formula[reader.ReadInt32()];
        for (var index = 0; index < bodies.Length; index++)
        {
            bodies[index] = ReadFormula(reader);
        }

        return new Formula(
            ImmutableArray.Create(steps),
            ImmutableArray.Create(literals),
            ImmutableArray.Create(paths),
            ImmutableArray.Create(bodies));
    }

    private static bool WriteDocument(BinaryWriter writer, ForgeDocument document)
    {
        writer.Write((byte)'R');
        writer.Write((byte)'F');
        writer.Write((byte)'L');
        writer.Write((byte)'4');
        writer.Write(PropertyTables.CatalogId);
        writer.Write(document.Version);
        return WriteMap(writer, document.Components) && WriteMap(writer, document.Pages);
    }

    private static ForgeDocument ReadDocument(BinaryReader reader)
    {
        if (reader.ReadByte() != 'R' || reader.ReadByte() != 'F' || reader.ReadByte() != 'L' || reader.ReadByte() != '4')
        {
            throw new InvalidDataException("A lowered document has a bad header.");
        }

        var catalog = reader.ReadString();
        if (!string.Equals(catalog, PropertyTables.CatalogId, StringComparison.Ordinal))
        {
            throw new InvalidDataException("A lowered document was packed by another build.");
        }

        var version = reader.ReadString();
        var components = ReadMap(reader);
        var pages = ReadMap(reader);
        return new ForgeDocument(components, pages) { AssignedVersion = version };
    }

    private static bool WriteMap(BinaryWriter writer, IReadOnlyDictionary<string, ComponentNode> nodes)
    {
        writer.Write(nodes.Count);
        foreach (var entry in nodes)
        {
            writer.Write(entry.Key);
            if (!WriteNode(writer, entry.Value))
            {
                return false;
            }
        }

        return true;
    }

    private static Dictionary<string, ComponentNode> ReadMap(BinaryReader reader)
    {
        var count = reader.ReadInt32();
        var map = new Dictionary<string, ComponentNode>(count, StringComparer.Ordinal);
        for (var index = 0; index < count; index++)
        {
            map.Add(reader.ReadString(), ReadNode(reader));
        }

        return map;
    }

    private static bool WriteNode(BinaryWriter writer, ComponentNode node)
    {
        WriteIdentity(writer, node);
        WriteOptionalFormula(writer, node.ValueFormula);
        WriteOptionalFormula(writer, node.CaseFormula);
        WriteOptionalFormula(writer, node.WhenFormula);
        WriteOptionalFormula(writer, node.KeyFormula);
        WriteOptionalFormula(writer, node.ItemsFormula);
        if (!WriteChildren(writer, node.Children))
        {
            return false;
        }

        WriteActions(writer, node.Actions);
        return WriteProperties(writer, node.Properties)
            && WriteProperties(writer, node.Custom)
            && WriteState(writer, node.State)
            && WriteTypes(writer, node.StateTypes)
            && WriteTriggers(writer, node.Triggers)
            && WritePacked(writer, node.Packed)
            && WriteFormulaMap(writer, node.PropertyFormulas)
            && WriteFormulaMap(writer, node.CustomFormulas);
    }

    private static void WriteIdentity(BinaryWriter writer, ComponentNode node)
    {
        writer.Write(node.Name);
        WriteOptional(writer, node.Title);
        WriteOptional(writer, node.Id);
        WriteOptionalExpr(writer, node.Items);
        writer.Write(node.Default);
        WriteOptionalExpr(writer, node.Value);
        WriteOptionalExpr(writer, node.Key);
        WriteOptionalExpr(writer, node.Case);
        WriteOptionalExpr(writer, node.When);
    }

    private static ComponentNode ReadNode(BinaryReader reader)
    {
        var name = reader.ReadString();
        var title = ReadOptional(reader);
        var id = ReadOptional(reader);
        var items = ReadOptionalExpr(reader);
        var fallback = reader.ReadBoolean();
        var value = ReadOptionalExpr(reader);
        var key = ReadOptionalExpr(reader);
        var choice = ReadOptionalExpr(reader);
        var when = ReadOptionalExpr(reader);
        var valueFormula = ReadOptionalFormula(reader);
        var caseFormula = ReadOptionalFormula(reader);
        var whenFormula = ReadOptionalFormula(reader);
        var keyFormula = ReadOptionalFormula(reader);
        var itemsFormula = ReadOptionalFormula(reader);
        var children = ReadChildren(reader);
        var actions = ReadActions(reader);
        var properties = ReadProperties(reader);
        var custom = ReadProperties(reader);
        var state = ReadState(reader);
        var types = ReadTypes(reader);
        var triggers = ReadTriggers(reader);
        var packed = ReadPacked(reader);
        var propertyFormulas = ReadFormulaMap(reader);
        var customFormulas = ReadFormulaMap(reader);
        return new ComponentNode
        {
            Name = name,
            Title = title,
            Id = id,
            Items = items,
            ItemsFormula = itemsFormula,
            Default = fallback,
            Value = value,
            Key = key,
            Case = choice,
            When = when,
            ValueFormula = valueFormula,
            CaseFormula = caseFormula,
            WhenFormula = whenFormula,
            KeyFormula = keyFormula,
            Children = children,
            Actions = actions,
            Properties = properties,
            Custom = custom,
            State = state,
            StateTypes = types,
            Triggers = triggers,
            Packed = packed,
            PropertyFormulas = propertyFormulas,
            CustomFormulas = customFormulas,
        };
    }

    private static bool WriteChildren(BinaryWriter writer, IReadOnlyList<ComponentNode> children)
    {
        writer.Write(children.Count);
        for (var index = 0; index < children.Count; index++)
        {
            if (!WriteNode(writer, children[index]))
            {
                return false;
            }
        }

        return true;
    }

    private static ComponentNode[] ReadChildren(BinaryReader reader)
    {
        var children = new ComponentNode[reader.ReadInt32()];
        for (var index = 0; index < children.Length; index++)
        {
            children[index] = ReadNode(reader);
        }

        return children;
    }

    private static bool WritePacked(BinaryWriter writer, object? packed)
    {
        if (packed is null)
        {
            writer.Write(false);
            return true;
        }

        if (packed is not Style style)
        {
            return false;
        }

        writer.Write(true);
        return style.TryExport(writer);
    }

    private static Style? ReadPacked(BinaryReader reader) => reader.ReadBoolean() ? Style.Import(reader) : null;

    private static void Delete(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private static byte OpcodeIndex(Opcode code)
    {
        var known = Opcode.Known;
        for (var index = 0; index < known.Count; index++)
        {
            if (ReferenceEquals(known[index], code))
            {
                return (byte)index;
            }
        }

        throw new InvalidDataException("An opcode cannot be stored.");
    }
}
