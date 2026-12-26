using System.Text.Json;

namespace ReactorForge.Document.Internals;

/// <summary>
/// Reads and writes the document form of an expression. A formula is not run.
/// </summary>
internal static class ExprJson
{
    public static Expr ReadValue(JsonElement element)
    {
        return element.ValueKind is JsonValueKind.String
            ? new Path(RequiredString(element))
            : Read(element);
    }

    public static Expr Read(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => new Literal(new Text(element.GetString()!)),
            JsonValueKind.Number => new Literal(new Number(element.GetDouble())),
            JsonValueKind.True => new Literal(new Flag(Value: true)),
            JsonValueKind.False => new Literal(new Flag(Value: false)),
            JsonValueKind.Object => ReadObject(element),
            _ => throw new JsonException("An expression must be a literal or an opcode object."),
        };
    }

    public static void WriteValue(Utf8JsonWriter writer, Expr expr)
    {
        if (expr is Path path)
        {
            writer.WriteStringValue(path.Key);
            return;
        }

        // A string value is a path. A string literal has to be a lit object or it is read back as a path.
        if (expr is Literal literal && literal is Text)
        {
            writer.WriteStartObject();
            writer.WritePropertyName(Opcode.Lit.Name);
            WriteLiteral(writer, literal);
            writer.WriteEndObject();
            return;
        }

        Write(writer, expr);
    }

    public static void Write(Utf8JsonWriter writer, Expr expr)
    {
        switch (expr)
        {
            case Path path:
                WritePath(writer, path);
                break;
            case Literal literal:
                WriteLiteral(writer, literal);
                break;
            case Eq eq:
                WriteBinary(writer, Opcode.Eq, eq.Left, eq.Right);
                break;
            case Ne ne:
                WriteBinary(writer, Opcode.Ne, ne.Left, ne.Right);
                break;
            case Lt lt:
                WriteBinary(writer, Opcode.Lt, lt.Left, lt.Right);
                break;
            case Gt gt:
                WriteBinary(writer, Opcode.Gt, gt.Left, gt.Right);
                break;
            case All all:
                WriteList(writer, Opcode.And, all.Terms);
                break;
            case Any any:
                WriteList(writer, Opcode.Or, any.Terms);
                break;
            case Negate negate:
                WriteUnary(writer, Opcode.Not, negate.Operand);
                break;
            case Add add:
                WriteBinary(writer, Opcode.Add, add.Left, add.Right);
                break;
            case Subtract subtract:
                WriteBinary(writer, Opcode.Sub, subtract.Left, subtract.Right);
                break;
            case Mul mul:
                WriteBinary(writer, Opcode.Mul, mul.Left, mul.Right);
                break;
            case Div div:
                WriteBinary(writer, Opcode.Div, div.Left, div.Right);
                break;
            case Concat concat:
                WriteList(writer, Opcode.Concat, concat.Parts);
                break;
            case Choose choice:
                WriteChoose(writer, choice);
                break;
            case Coalesce coalesce:
                WriteBinary(writer, Opcode.Coalesce, coalesce.Left, coalesce.Right);
                break;
            default:
                WriteRest(writer, expr);
                break;
        }
    }

    private static void WriteRest(Utf8JsonWriter writer, Expr expr)
    {
        switch (expr)
        {
            case Format format:
                WriteFormat(writer, format);
                break;
            case Token token:
                WriteToken(writer, token);
                break;
            default:
                WriteArray(writer, expr);
                break;
        }
    }

    private static void WriteArray(Utf8JsonWriter writer, Expr expr)
    {
        switch (expr)
        {
            case Filter filter:
                WriteBinary(writer, Opcode.Filter, filter.Items, filter.Predicate);
                break;
            case Map map:
                WriteBinary(writer, Opcode.Map, map.Items, map.Projection);
                break;
            case Count count:
                WriteList(writer, Opcode.Count, count.Predicate is { } predicate ? [count.Items, predicate] : [count.Items]);
                break;
            case Sum sum:
                WriteList(writer, Opcode.Sum, [sum.Items]);
                break;
            case Min min:
                WriteList(writer, Opcode.Min, [min.Items]);
                break;
            case Max max:
                WriteList(writer, Opcode.Max, [max.Items]);
                break;
            case Contains contains:
                WriteBinary(writer, Opcode.Contains, contains.Text, contains.Part);
                break;
            case StartsWith startsWith:
                WriteBinary(writer, Opcode.StartsWith, startsWith.Text, startsWith.Prefix);
                break;
            case EndsWith endsWith:
                WriteBinary(writer, Opcode.EndsWith, endsWith.Text, endsWith.Suffix);
                break;
            default:
                WriteScalar(writer, expr);
                break;
        }
    }

    private static void WriteScalar(Utf8JsonWriter writer, Expr expr)
    {
        switch (expr)
        {
            case ToLower lower:
                WriteList(writer, Opcode.ToLower, [lower.Text]);
                break;
            case ToUpper upper:
                WriteList(writer, Opcode.ToUpper, [upper.Text]);
                break;
            case Trim trim:
                WriteList(writer, Opcode.Trim, [trim.Text]);
                break;
            case Length length:
                WriteList(writer, Opcode.Length, [length.Text]);
                break;
            case Substring substring:
                WriteList(
                    writer,
                    Opcode.Substring,
                    substring.Length is { } span ? [substring.Text, substring.Start, span] : [substring.Text, substring.Start]);
                break;
            case Replace replace:
                WriteList(writer, Opcode.Replace, [replace.Text, replace.Part, replace.Replacement]);
                break;
            case First first:
                WriteList(writer, Opcode.First, [first.Items]);
                break;
            case Last last:
                WriteList(writer, Opcode.Last, [last.Items]);
                break;
            case Slice slice:
                WriteList(
                    writer,
                    Opcode.Slice,
                    slice.Count is { } taken ? [slice.Items, slice.Start, taken] : [slice.Items, slice.Start]);
                break;
            case IndexOf index:
                WriteBinary(writer, Opcode.IndexOf, index.Items, index.Value);
                break;
            case Abs abs:
                WriteList(writer, Opcode.Abs, [abs.Value]);
                break;
            case Round round:
                WriteList(writer, Opcode.Round, [round.Value]);
                break;
            case Clamp clamp:
                WriteList(writer, Opcode.Clamp, [clamp.Value, clamp.Low, clamp.High]);
                break;
            default:
                throw new JsonException("An expression has no value.");
        }
    }

    private static Expr ReadObject(JsonElement element)
    {
        using var properties = element.EnumerateObject();
        if (!properties.MoveNext())
        {
            throw new JsonException("An expression object needs an opcode.");
        }

        var property = properties.Current;
        return properties.MoveNext()
            ? throw new JsonException("An expression object has one opcode.")
            : ReadOpcode(Parse(property.Name), property.Value);
    }

    private static Expr ReadOpcode(Opcode opcode, JsonElement element)
    {
        return opcode switch
        {
            _ when opcode == Opcode.Path => new Path(RequiredString(element)),
            _ when opcode == Opcode.Lit => Read(element) is Literal literal
                ? literal
                : throw new JsonException("lit takes a literal."),
            _ when opcode == Opcode.Eq => ReadBinary(element, static (left, right) => new Eq(left, right)),
            _ when opcode == Opcode.Ne => ReadBinary(element, static (left, right) => new Ne(left, right)),
            _ when opcode == Opcode.Lt => ReadBinary(element, static (left, right) => new Lt(left, right)),
            _ when opcode == Opcode.Gt => ReadBinary(element, static (left, right) => new Gt(left, right)),
            _ when opcode == Opcode.And => new All(ReadList(element, 2)),
            _ when opcode == Opcode.Or => new Any(ReadList(element, 2)),
            _ when opcode == Opcode.Not => new Negate(Read(element)),
            _ when opcode == Opcode.Add => ReadBinary(element, static (left, right) => new Add(left, right)),
            _ when opcode == Opcode.Sub => ReadBinary(element, static (left, right) => new Subtract(left, right)),
            _ when opcode == Opcode.Mul => ReadBinary(element, static (left, right) => new Mul(left, right)),
            _ when opcode == Opcode.Div => ReadBinary(element, static (left, right) => new Div(left, right)),
            _ when opcode == Opcode.Concat => new Concat(ReadList(element, 1)),
            _ when opcode == Opcode.If => ReadChoose(element),
            _ when opcode == Opcode.Coalesce => ReadBinary(element, static (left, right) => new Coalesce(left, right)),
            _ when opcode == Opcode.Format => ReadFormat(element),
            _ when opcode == Opcode.Token => new Token(RequiredString(element)),
            _ when opcode == Opcode.Filter => ReadBinary(element, static (items, predicate) => new Filter(items, predicate)),
            _ when opcode == Opcode.Map => ReadBinary(element, static (items, projection) => new Map(items, projection)),
            _ when opcode == Opcode.Count => ReadCount(element),
            _ when opcode == Opcode.Sum => ReadSingle(element, "sum", static items => new Sum(items)),
            _ when opcode == Opcode.Min => ReadSingle(element, "min", static items => new Min(items)),
            _ when opcode == Opcode.Max => ReadSingle(element, "max", static items => new Max(items)),
            _ when opcode == Opcode.Contains => ReadBinary(element, static (text, part) => new Contains(text, part)),
            _ when opcode == Opcode.StartsWith => ReadBinary(element, static (text, prefix) => new StartsWith(text, prefix)),
            _ when opcode == Opcode.EndsWith => ReadBinary(element, static (text, suffix) => new EndsWith(text, suffix)),
            _ => ReadScalar(opcode, element),
        };
    }

    private static Expr ReadScalar(Opcode? opcode, JsonElement element)
    {
        return opcode == Opcode.ToLower ? ReadSingle(element, "toLower", static text => new ToLower(text))
            : opcode == Opcode.ToUpper ? ReadSingle(element, "toUpper", static text => new ToUpper(text))
            : opcode == Opcode.Trim ? ReadSingle(element, "trim", static text => new Trim(text))
            : opcode == Opcode.Length ? ReadSingle(element, "length", static text => new Length(text))
            : opcode == Opcode.Substring ? ReadSubstring(element)
            : opcode == Opcode.Replace ? ReadTriple(element, "replace", static (text, part, next) => new Replace(text, part, next))
            : opcode == Opcode.First ? ReadSingle(element, "first", static items => new First(items))
            : opcode == Opcode.Last ? ReadSingle(element, "last", static items => new Last(items))
            : opcode == Opcode.Slice ? ReadSlice(element)
            : opcode == Opcode.IndexOf ? ReadBinary(element, static (items, value) => new IndexOf(items, value))
            : opcode == Opcode.Abs ? ReadSingle(element, "abs", static value => new Abs(value))
            : opcode == Opcode.Round ? ReadSingle(element, "round", static value => new Round(value))
            : opcode == Opcode.Clamp ? ReadTriple(element, "clamp", static (value, low, high) => new Clamp(value, low, high))
            : throw new JsonException($"Unknown opcode '{opcode?.Name}'.");
    }

    private static Substring ReadSubstring(JsonElement element)
    {
        var terms = ReadList(element, 2);
        return terms.Count switch
        {
            2 => new Substring(terms[0], terms[1], null),
            3 => new Substring(terms[0], terms[1], terms[2]),
            _ => throw new JsonException("substring takes text, a start, and an optional length."),
        };
    }

    private static Slice ReadSlice(JsonElement element)
    {
        var terms = ReadList(element, 2);
        return terms.Count switch
        {
            2 => new Slice(terms[0], terms[1], null),
            3 => new Slice(terms[0], terms[1], terms[2]),
            _ => throw new JsonException("slice takes an array, a start, and an optional count."),
        };
    }

    private static Expr ReadTriple(JsonElement element, string name, Func<Expr, Expr, Expr, Expr> create)
    {
        var terms = ReadList(element, 3);
        return terms.Count is 3
            ? create(terms[0], terms[1], terms[2])
            : throw new JsonException($"{name} takes three operands.");
    }

    private static Count ReadCount(JsonElement element)
    {
        var terms = ReadList(element, 1);
        return terms.Count switch
        {
            1 => new Count(terms[0], null),
            2 => new Count(terms[0], terms[1]),
            _ => throw new JsonException("count takes an array and an optional predicate."),
        };
    }

    private static Expr ReadSingle(JsonElement element, string name, Func<Expr, Expr> create)
    {
        var terms = ReadList(element, 1);
        return terms.Count is 1
            ? create(terms[0])
            : throw new JsonException($"{name} takes an array.");
    }

    internal static bool IsOpcode(string name)
    {
        foreach (var opcode in Opcode.Known)
        {
            if (string.Equals(opcode.Name, name, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static Opcode Parse(string name)
    {
        foreach (var opcode in Opcode.Known)
        {
            if (string.Equals(opcode.Name, name, StringComparison.Ordinal))
            {
                return opcode;
            }
        }

        throw new JsonException($"Unknown opcode '{name}'.");
    }

    private static Expr ReadBinary(JsonElement element, Func<Expr, Expr, Expr> create)
    {
        var terms = ReadList(element, 2);
        return terms.Count is 2
            ? create(terms[0], terms[1])
            : throw new JsonException("This opcode takes two operands.");
    }

    private static Format ReadFormat(JsonElement element)
    {
        var terms = ReadList(element, 2);
        if (terms[1] is not Literal literal || literal is not Text { Value: { Length: > 0 } style })
        {
            throw new JsonException("format needs a style.");
        }

        var args = new Expr[terms.Count - 2];
        for (var index = 0; index < args.Length; index++)
        {
            args[index] = terms[index + 2];
        }

        if (!Formats.TryRead(style, out var known))
        {
            throw new JsonException($"Unknown format style '{style}'.");
        }

        try
        {
            Formats.Require(known, args.Length);
        }
        catch (FormatException error)
        {
            throw new JsonException(error.Message, error);
        }

        return new Format(terms[0], known, args);
    }

    private static Choose ReadChoose(JsonElement element)
    {
        var terms = ReadList(element, 3);
        return terms.Count is 3
            ? new Choose(terms[0], terms[1], terms[2])
            : throw new JsonException("if takes a condition, a true result, and a false result.");
    }

    private static List<Expr> ReadList(JsonElement element, int minimum)
    {
        if (element.ValueKind is not JsonValueKind.Array)
        {
            throw new JsonException("This opcode takes a JSON array.");
        }

        var terms = new List<Expr>();
        foreach (var term in element.EnumerateArray())
        {
            terms.Add(Read(term));
        }

        return terms.Count < minimum
            ? throw new JsonException("This opcode needs more operands.")
            : terms;
    }

    private static string RequiredString(JsonElement element)
    {
        return element.ValueKind is JsonValueKind.String && element.GetString() is { Length: > 0 } value
            ? value
            : throw new JsonException("Expected a non-empty string.");
    }

    private static void WriteLiteral(Utf8JsonWriter writer, Literal literal)
    {
        switch (literal)
        {
            case Text text:
                writer.WriteStringValue(text.Value);
                break;
            case Number number:
                writer.WriteNumberValue(number.Value);
                break;
            case Flag flag:
                writer.WriteBooleanValue(flag.Value);
                break;
            case null:
                throw new JsonException("A literal has no value.");
        }
    }

    private static void WritePath(Utf8JsonWriter writer, Path path)
    {
        writer.WriteStartObject();
        writer.WriteString(Opcode.Path.Name, path.Key);
        writer.WriteEndObject();
    }

    private static void WriteToken(Utf8JsonWriter writer, Token token)
    {
        writer.WriteStartObject();
        writer.WriteString(Opcode.Token.Name, token.Name);
        writer.WriteEndObject();
    }

    private static void WriteUnary(Utf8JsonWriter writer, Opcode opcode, Expr operand)
    {
        writer.WriteStartObject();
        writer.WritePropertyName(opcode.Name);
        Write(writer, operand);
        writer.WriteEndObject();
    }

    private static void WriteBinary(Utf8JsonWriter writer, Opcode opcode, Expr left, Expr right) => WriteList(writer, opcode, [left, right]);

    private static void WriteFormat(Utf8JsonWriter writer, Format format)
    {
        var terms = new Expr[format.Args.Count + 2];
        terms[0] = format.Value;
        terms[1] = new Literal(new Text(Formats.Name(format.Style)));
        for (var index = 0; index < format.Args.Count; index++)
        {
            terms[index + 2] = format.Args[index];
        }

        WriteList(writer, Opcode.Format, terms);
    }

    private static void WriteChoose(Utf8JsonWriter writer, Choose choice) => WriteList(writer, Opcode.If, [choice.Condition, choice.WhenTrue, choice.WhenFalse]);

    private static void WriteList(Utf8JsonWriter writer, Opcode opcode, IReadOnlyList<Expr> terms)
    {
        writer.WriteStartObject();
        writer.WritePropertyName(opcode.Name);
        writer.WriteStartArray();
        foreach (var term in terms)
        {
            Write(writer, term);
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
    }
}
