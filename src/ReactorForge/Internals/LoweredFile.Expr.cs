namespace ReactorForge.Internals;

internal static partial class LoweredFile
{
    private static void WriteExpr(BinaryWriter writer, Expr expr)
    {
        switch (expr)
        {
            case Document.Path path:
                writer.Write((byte)1);
                writer.Write(path.Key);
                break;
            case Literal literal:
                WriteLiteralExpr(writer, literal);
                break;
            default:
                WriteCall(writer, expr);
                break;
        }
    }

    private static void WriteLiteralExpr(BinaryWriter writer, Literal literal)
    {
        switch (literal)
        {
            case Text text:
                writer.Write((byte)2);
                writer.Write(text.Value);
                break;
            case Number number:
                writer.Write((byte)3);
                writer.Write(number.Value);
                break;
            case Flag flag:
                writer.Write((byte)4);
                writer.Write(flag.Value);
                break;
            default:
                throw new InvalidDataException("An expression cannot be stored.");
        }
    }

    private static void WriteCall(BinaryWriter writer, Expr expr)
    {
        switch (expr)
        {
            case Eq eq:
                WritePair(writer, 5, eq.Left, eq.Right);
                break;
            case Ne ne:
                WritePair(writer, 6, ne.Left, ne.Right);
                break;
            case Lt lt:
                WritePair(writer, 7, lt.Left, lt.Right);
                break;
            case Gt gt:
                WritePair(writer, 8, gt.Left, gt.Right);
                break;
            case All all:
                WriteList(writer, 9, all.Terms);
                break;
            case Any any:
                WriteList(writer, 10, any.Terms);
                break;
            case Negate negate:
                writer.Write((byte)11);
                WriteExpr(writer, negate.Operand);
                break;
            case Add add:
                WritePair(writer, 12, add.Left, add.Right);
                break;
            case Subtract subtract:
                WritePair(writer, 13, subtract.Left, subtract.Right);
                break;
            case Mul mul:
                WritePair(writer, 14, mul.Left, mul.Right);
                break;
            case Div div:
                WritePair(writer, 15, div.Left, div.Right);
                break;
            case Contains contains:
                WritePair(writer, 27, contains.Text, contains.Part);
                break;
            case StartsWith startsWith:
                WritePair(writer, 28, startsWith.Text, startsWith.Prefix);
                break;
            case EndsWith endsWith:
                WritePair(writer, 29, endsWith.Text, endsWith.Suffix);
                break;
            default:
                WriteTextCall(writer, expr);
                break;
        }
    }

    private static void WriteTextCall(BinaryWriter writer, Expr expr)
    {
        switch (expr)
        {
            case Concat concat:
                WriteList(writer, 16, concat.Parts);
                break;
            case Choose choose:
                writer.Write((byte)17);
                WriteExpr(writer, choose.Condition);
                WriteExpr(writer, choose.WhenTrue);
                WriteExpr(writer, choose.WhenFalse);
                break;
            case Coalesce coalesce:
                WritePair(writer, 18, coalesce.Left, coalesce.Right);
                break;
            case Format format:
                writer.Write((byte)19);
                WriteExpr(writer, format.Value);
                writer.Write((int)format.Style);
                WriteList(writer, format.Args);
                break;
            case Token token:
                writer.Write((byte)20);
                writer.Write(token.Name);
                break;
            case Filter filter:
                WritePair(writer, 21, filter.Items, filter.Predicate);
                break;
            case Document.Map map:
                WritePair(writer, 22, map.Items, map.Projection);
                break;
            case Count count:
                writer.Write((byte)23);
                WriteExpr(writer, count.Items);
                writer.Write(count.Predicate is not null);
                if (count.Predicate is { } predicate)
                {
                    WriteExpr(writer, predicate);
                }

                break;
            case Sum sum:
                WriteItem(writer, 24, sum.Items);
                break;
            case Min min:
                WriteItem(writer, 25, min.Items);
                break;
            case Max max:
                WriteItem(writer, 26, max.Items);
                break;
            default:
                WriteScalar(writer, expr);
                break;
        }
    }

    private static void WriteScalar(BinaryWriter writer, Expr expr)
    {
        switch (expr)
        {
            case ToLower lower:
                WriteItem(writer, 30, lower.Text);
                break;
            case ToUpper upper:
                WriteItem(writer, 31, upper.Text);
                break;
            case Trim trim:
                WriteItem(writer, 32, trim.Text);
                break;
            case Length length:
                WriteItem(writer, 33, length.Text);
                break;
            case Abs abs:
                WriteItem(writer, 34, abs.Value);
                break;
            case Round round:
                WriteItem(writer, 35, round.Value);
                break;
            case First first:
                WriteItem(writer, 36, first.Items);
                break;
            case Last last:
                WriteItem(writer, 37, last.Items);
                break;
            default:
                WriteSpan(writer, expr);
                break;
        }
    }

    private static void WriteSpan(BinaryWriter writer, Expr expr)
    {
        switch (expr)
        {
            case Substring substring:
                writer.Write((byte)38);
                WriteExpr(writer, substring.Text);
                WriteExpr(writer, substring.Start);
                writer.Write(substring.Length is not null);
                if (substring.Length is { } length)
                {
                    WriteExpr(writer, length);
                }

                break;
            case Replace replace:
                writer.Write((byte)39);
                WriteExpr(writer, replace.Text);
                WriteExpr(writer, replace.Part);
                WriteExpr(writer, replace.Replacement);
                break;
            case Slice slice:
                writer.Write((byte)40);
                WriteExpr(writer, slice.Items);
                WriteExpr(writer, slice.Start);
                writer.Write(slice.Count is not null);
                if (slice.Count is { } count)
                {
                    WriteExpr(writer, count);
                }

                break;
            case IndexOf index:
                WritePair(writer, 41, index.Items, index.Value);
                break;
            case Clamp clamp:
                writer.Write((byte)42);
                WriteExpr(writer, clamp.Value);
                WriteExpr(writer, clamp.Low);
                WriteExpr(writer, clamp.High);
                break;
            default:
                throw new InvalidDataException("An expression cannot be stored.");
        }
    }

    private static Expr ReadExpr(BinaryReader reader)
    {
        var tag = reader.ReadByte();
        return tag < 30 ? ReadKnown(reader, tag) : ReadScalar(reader, tag);
    }

    private static Expr ReadKnown(BinaryReader reader, byte tag)
    {
        return tag switch
        {
            1 => new Document.Path(reader.ReadString()),
            2 => new Literal(new Text(reader.ReadString())),
            3 => new Literal(new Number(reader.ReadDouble())),
            4 => new Literal(new Flag(reader.ReadBoolean())),
            5 => new Eq(ReadExpr(reader), ReadExpr(reader)),
            6 => new Ne(ReadExpr(reader), ReadExpr(reader)),
            7 => new Lt(ReadExpr(reader), ReadExpr(reader)),
            8 => new Gt(ReadExpr(reader), ReadExpr(reader)),
            9 => new All(ReadList(reader)),
            10 => new Any(ReadList(reader)),
            11 => new Negate(ReadExpr(reader)),
            12 => new Add(ReadExpr(reader), ReadExpr(reader)),
            13 => new Subtract(ReadExpr(reader), ReadExpr(reader)),
            14 => new Mul(ReadExpr(reader), ReadExpr(reader)),
            15 => new Div(ReadExpr(reader), ReadExpr(reader)),
            16 => new Concat(ReadList(reader)),
            17 => new Choose(ReadExpr(reader), ReadExpr(reader), ReadExpr(reader)),
            18 => new Coalesce(ReadExpr(reader), ReadExpr(reader)),
            19 => ReadFormat(reader),
            20 => new Token(reader.ReadString()),
            21 => new Filter(ReadExpr(reader), ReadExpr(reader)),
            22 => new Document.Map(ReadExpr(reader), ReadExpr(reader)),
            23 => ReadCount(reader),
            24 => new Sum(ReadExpr(reader)),
            25 => new Min(ReadExpr(reader)),
            26 => new Max(ReadExpr(reader)),
            27 => new Contains(ReadExpr(reader), ReadExpr(reader)),
            28 => new StartsWith(ReadExpr(reader), ReadExpr(reader)),
            29 => new EndsWith(ReadExpr(reader), ReadExpr(reader)),
            _ => throw new InvalidDataException("An expression cannot be read."),
        };
    }

    private static Expr ReadScalar(BinaryReader reader, byte tag)
    {
        return tag switch
        {
            30 => new ToLower(ReadExpr(reader)),
            31 => new ToUpper(ReadExpr(reader)),
            32 => new Trim(ReadExpr(reader)),
            33 => new Length(ReadExpr(reader)),
            34 => new Abs(ReadExpr(reader)),
            35 => new Round(ReadExpr(reader)),
            36 => new First(ReadExpr(reader)),
            37 => new Last(ReadExpr(reader)),
            38 => ReadSubstring(reader),
            39 => new Replace(ReadExpr(reader), ReadExpr(reader), ReadExpr(reader)),
            40 => ReadSlice(reader),
            41 => new IndexOf(ReadExpr(reader), ReadExpr(reader)),
            42 => new Clamp(ReadExpr(reader), ReadExpr(reader), ReadExpr(reader)),
            _ => throw new InvalidDataException("An expression cannot be read."),
        };
    }

    private static Substring ReadSubstring(BinaryReader reader)
    {
        var text = ReadExpr(reader);
        var start = ReadExpr(reader);
        return reader.ReadBoolean()
            ? new Substring(text, start, ReadExpr(reader))
            : new Substring(text, start, null);
    }

    private static Slice ReadSlice(BinaryReader reader)
    {
        var items = ReadExpr(reader);
        var start = ReadExpr(reader);
        return reader.ReadBoolean()
            ? new Slice(items, start, ReadExpr(reader))
            : new Slice(items, start, null);
    }

    private static Count ReadCount(BinaryReader reader)
    {
        var items = ReadExpr(reader);
        return reader.ReadBoolean()
            ? new Count(items, ReadExpr(reader))
            : new Count(items, null);
    }

    private static Format ReadFormat(BinaryReader reader)
    {
        var value = ReadExpr(reader);
        var style = (FormatStyle)reader.ReadInt32();
        return new Format(value, style, ReadList(reader));
    }

    private static void WriteItem(BinaryWriter writer, byte tag, Expr value)
    {
        writer.Write(tag);
        WriteExpr(writer, value);
    }

    private static void WritePair(BinaryWriter writer, byte tag, Expr left, Expr right)
    {
        writer.Write(tag);
        WriteExpr(writer, left);
        WriteExpr(writer, right);
    }

    private static void WriteList(BinaryWriter writer, byte tag, IReadOnlyList<Expr> terms)
    {
        writer.Write(tag);
        WriteList(writer, terms);
    }

    private static void WriteList(BinaryWriter writer, IReadOnlyList<Expr> terms)
    {
        writer.Write(terms.Count);
        for (var index = 0; index < terms.Count; index++)
        {
            WriteExpr(writer, terms[index]);
        }
    }

    private static Expr[] ReadList(BinaryReader reader)
    {
        var terms = new Expr[reader.ReadInt32()];
        for (var index = 0; index < terms.Length; index++)
        {
            terms[index] = ReadExpr(reader);
        }

        return terms;
    }
}
