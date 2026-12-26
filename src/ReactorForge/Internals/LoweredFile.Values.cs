namespace ReactorForge.Internals;

internal static partial class LoweredFile
{
    private static void WriteOptionalFormula(BinaryWriter writer, Formula? formula)
    {
        writer.Write(formula is not null);
        if (formula is not null)
        {
            WriteFormula(writer, formula);
        }
    }

    private static Formula? ReadOptionalFormula(BinaryReader reader) => reader.ReadBoolean() ? ReadFormula(reader) : null;

    private static bool WriteFormulaMap(BinaryWriter writer, IReadOnlyDictionary<string, Formula>? formulas)
    {
        writer.Write(formulas is not null);
        if (formulas is null)
        {
            return true;
        }

        writer.Write(formulas.Count);
        foreach (var entry in formulas)
        {
            writer.Write(entry.Key);
            WriteFormula(writer, entry.Value);
        }

        return true;
    }

    private static Dictionary<string, Formula>? ReadFormulaMap(BinaryReader reader)
    {
        if (!reader.ReadBoolean())
        {
            return null;
        }

        var count = reader.ReadInt32();
        var map = new Dictionary<string, Formula>(count, StringComparer.Ordinal);
        for (var index = 0; index < count; index++)
        {
            map.Add(reader.ReadString(), ReadFormula(reader));
        }

        return map;
    }

    private static bool WriteProperties(BinaryWriter writer, IReadOnlyDictionary<string, PropertyValue>? properties)
    {
        writer.Write(properties is not null);
        if (properties is null)
        {
            return true;
        }

        writer.Write(properties.Count);
        foreach (var entry in properties)
        {
            writer.Write(entry.Key);
            if (!WriteProperty(writer, entry.Value))
            {
                return false;
            }
        }

        return true;
    }

    private static Dictionary<string, PropertyValue>? ReadProperties(BinaryReader reader)
    {
        if (!reader.ReadBoolean())
        {
            return null;
        }

        var count = reader.ReadInt32();
        var map = new Dictionary<string, PropertyValue>(count, StringComparer.Ordinal);
        for (var index = 0; index < count; index++)
        {
            map.Add(reader.ReadString(), ReadProperty(reader));
        }

        return map;
    }

    private static bool WriteProperty(BinaryWriter writer, PropertyValue value)
    {
        switch (value)
        {
            case Literal literal:
                writer.Write((byte)1);
                WriteLiteral(writer, literal);
                return true;
            case Expr expr:
                writer.Write((byte)2);
                WriteExpr(writer, expr);
                return true;
            case Document.Thickness thickness:
                writer.Write((byte)3);
                writer.Write(thickness.Left);
                writer.Write(thickness.Top);
                writer.Write(thickness.Right);
                writer.Write(thickness.Bottom);
                return true;
            case Fields fields:
                writer.Write((byte)4);
                return WriteProperties(writer, fields.Values);
            case ComponentNode node:
                writer.Write((byte)5);
                return WriteNode(writer, node);
            default:
                return false;
        }
    }

    private static PropertyValue ReadProperty(BinaryReader reader)
    {
        return reader.ReadByte() switch
        {
            1 => ReadLiteral(reader),
            2 => ReadExpr(reader),
            3 => new Document.Thickness(reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble()),
            4 => new Fields(ReadProperties(reader) ?? [with(StringComparer.Ordinal)]),
            5 => ReadNode(reader),
            _ => throw new InvalidDataException("A property cannot be read."),
        };
    }

    private static bool WriteState(BinaryWriter writer, IReadOnlyDictionary<string, Literal>? state)
    {
        writer.Write(state is not null);
        if (state is null)
        {
            return true;
        }

        writer.Write(state.Count);
        foreach (var entry in state)
        {
            writer.Write(entry.Key);
            WriteLiteral(writer, entry.Value);
        }

        return true;
    }

    private static Dictionary<string, Literal>? ReadState(BinaryReader reader)
    {
        if (!reader.ReadBoolean())
        {
            return null;
        }

        var count = reader.ReadInt32();
        var map = new Dictionary<string, Literal>(count, StringComparer.Ordinal);
        for (var index = 0; index < count; index++)
        {
            map.Add(reader.ReadString(), ReadLiteral(reader));
        }

        return map;
    }

    private static bool WriteTypes(BinaryWriter writer, IReadOnlyDictionary<string, string>? types)
    {
        writer.Write(types is not null);
        if (types is null)
        {
            return true;
        }

        writer.Write(types.Count);
        foreach (var entry in types)
        {
            writer.Write(entry.Key);
            writer.Write(entry.Value);
        }

        return true;
    }

    private static Dictionary<string, string>? ReadTypes(BinaryReader reader)
    {
        if (!reader.ReadBoolean())
        {
            return null;
        }

        var count = reader.ReadInt32();
        var map = new Dictionary<string, string>(count, StringComparer.Ordinal);
        for (var index = 0; index < count; index++)
        {
            map.Add(reader.ReadString(), reader.ReadString());
        }

        return map;
    }

    private static bool WriteTriggers(BinaryWriter writer, IReadOnlyDictionary<string, Document.Command>? triggers)
    {
        writer.Write(triggers is not null);
        if (triggers is null)
        {
            return true;
        }

        writer.Write(triggers.Count);
        foreach (var entry in triggers)
        {
            writer.Write(entry.Key);
            WriteCommand(writer, entry.Value);
        }

        return true;
    }

    private static Dictionary<string, Document.Command>? ReadTriggers(BinaryReader reader)
    {
        if (!reader.ReadBoolean())
        {
            return null;
        }

        var count = reader.ReadInt32();
        var map = new Dictionary<string, Document.Command>(count, StringComparer.Ordinal);
        for (var index = 0; index < count; index++)
        {
            map.Add(reader.ReadString(), ReadCommand(reader));
        }

        return map;
    }

    private static void WriteActions(BinaryWriter writer, IReadOnlyList<Document.Action> actions)
    {
        writer.Write(actions.Count);
        for (var index = 0; index < actions.Count; index++)
        {
            WriteOptional(writer, actions[index].Source);
            WriteCommand(writer, actions[index].Command);
        }
    }

    private static Document.Action[] ReadActions(BinaryReader reader)
    {
        var actions = new Document.Action[reader.ReadInt32()];
        for (var index = 0; index < actions.Length; index++)
        {
            actions[index] = new Document.Action(ReadOptional(reader), ReadCommand(reader));
        }

        return actions;
    }

    private static void WriteCommand(BinaryWriter writer, Document.Command command)
    {
        switch (command)
        {
            case Navigate navigate:
                writer.Write((byte)1);
                WriteOptional(writer, navigate.Page);
                WriteOptionalExpr(writer, navigate.Url);
                writer.Write(navigate.Presentation is not null);
                if (navigate.Presentation is { } presentation)
                {
                    writer.Write((int)presentation);
                }

                WriteOptionalFormula(writer, navigate.Formula);
                break;
            case Popup popup:
                writer.Write((byte)2);
                writer.Write(popup.Name);
                break;
            case Intent intent:
                writer.Write((byte)3);
                writer.Write(intent.Name);
                WriteOptionalExpr(writer, intent.Value);
                WriteOptionalFormula(writer, intent.Formula);
                break;
            case Store store:
                WriteStore(writer, store);
                break;
            case Submit submit:
                writer.Write((byte)5);
                writer.Write(submit.Form);
                writer.Write(submit.Fields is not null);
                if (submit.Fields is { } fields)
                {
                    writer.Write(fields.Count);
                    for (var index = 0; index < fields.Count; index++)
                    {
                        writer.Write(fields[index]);
                    }
                }

                break;
            case Back:
                writer.Write((byte)6);
                break;
            case Toggle toggle:
                writer.Write((byte)7);
                writer.Write(toggle.StateKey);
                break;
            case Increment increment:
                writer.Write((byte)8);
                writer.Write(increment.StateKey);
                writer.Write(increment.Step);
                break;
            default:
                throw new InvalidDataException("A command cannot be stored.");
        }
    }

    private static void WriteStore(BinaryWriter writer, Store store)
    {
        writer.Write((byte)4);
        writer.Write(store.Assignments.Count);
        for (var index = 0; index < store.Assignments.Count; index++)
        {
            var assignment = store.Assignments[index];
            writer.Write(assignment.StateKey);
            WriteExpr(writer, assignment.Value);
            WriteOptionalFormula(writer, assignment.Formula);
        }
    }

    private static Document.Command ReadCommand(BinaryReader reader)
    {
        return reader.ReadByte() switch
        {
            1 => ReadNavigate(reader),
            2 => new Popup(reader.ReadString()),
            3 => ReadIntent(reader),
            4 => ReadStore(reader),
            5 => ReadSubmit(reader),
            6 => new Back(),
            7 => new Toggle(reader.ReadString()),
            8 => new Increment(reader.ReadString(), reader.ReadDouble()),
            _ => throw new InvalidDataException("A command cannot be read."),
        };
    }

    private static Navigate ReadNavigate(BinaryReader reader)
    {
        var page = ReadOptional(reader);
        var url = ReadOptionalExpr(reader);
        Document.Presentation? presentation = reader.ReadBoolean() ? (Document.Presentation)reader.ReadInt32() : null;
        var formula = ReadOptionalFormula(reader);
        return new Navigate(page, url, presentation) { Formula = formula };
    }

    private static Intent ReadIntent(BinaryReader reader)
    {
        var name = reader.ReadString();
        var value = ReadOptionalExpr(reader);
        var formula = ReadOptionalFormula(reader);
        return new Intent(name, value) { Formula = formula };
    }

    private static Store ReadStore(BinaryReader reader)
    {
        var assignments = new Assignment[reader.ReadInt32()];
        for (var index = 0; index < assignments.Length; index++)
        {
            var key = reader.ReadString();
            var value = ReadExpr(reader);
            var formula = ReadOptionalFormula(reader);
            assignments[index] = new Assignment(key, value) { Formula = formula };
        }

        return new Store(assignments);
    }

    private static Submit ReadSubmit(BinaryReader reader)
    {
        var form = reader.ReadString();
        if (!reader.ReadBoolean())
        {
            return new Submit(form, null);
        }

        var fields = new string[reader.ReadInt32()];
        for (var index = 0; index < fields.Length; index++)
        {
            fields[index] = reader.ReadString();
        }

        return new Submit(form, fields);
    }

    private static void WriteLiteral(BinaryWriter writer, Literal literal)
    {
        switch (literal)
        {
            case Text text:
                writer.Write((byte)1);
                writer.Write(text.Value);
                break;
            case Number number:
                writer.Write((byte)2);
                writer.Write(number.Value);
                break;
            case Flag flag:
                writer.Write((byte)3);
                writer.Write(flag.Value);
                break;
            default:
                throw new InvalidDataException("A literal cannot be stored.");
        }
    }

    private static Literal ReadLiteral(BinaryReader reader)
    {
        return reader.ReadByte() switch
        {
            1 => new Text(reader.ReadString()),
            2 => new Number(reader.ReadDouble()),
            3 => new Flag(reader.ReadBoolean()),
            _ => throw new InvalidDataException("A literal cannot be read."),
        };
    }

    private static void WriteOptionalExpr(BinaryWriter writer, Expr? expr)
    {
        writer.Write(expr is not null);
        if (expr is not null)
        {
            WriteExpr(writer, expr.Value);
        }
    }

    private static Expr? ReadOptionalExpr(BinaryReader reader) => reader.ReadBoolean() ? ReadExpr(reader) : default(Expr?);

    internal static void WriteOptional(BinaryWriter writer, string? value)
    {
        writer.Write(value is not null);
        if (value is not null)
        {
            writer.Write(value);
        }
    }

    internal static string? ReadOptional(BinaryReader reader) => reader.ReadBoolean() ? reader.ReadString() : null;
}
