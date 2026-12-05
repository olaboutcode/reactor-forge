using System.Text.Json;

namespace ReactorForge.DSL;

/// <summary>Reads and writes the document form of an expression. A formula is not run.</summary>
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
                WriteBinary(writer, "eq", eq.Left, eq.Right);
                break;
            case Ne ne:
                WriteBinary(writer, "ne", ne.Left, ne.Right);
                break;
            case Lt lt:
                WriteBinary(writer, "lt", lt.Left, lt.Right);
                break;
            case Gt gt:
                WriteBinary(writer, "gt", gt.Left, gt.Right);
                break;
            case All all:
                WriteList(writer, "and", all.Terms);
                break;
            case Any any:
                WriteList(writer, "or", any.Terms);
                break;
            case Negate negate:
                WriteUnary(writer, "not", negate.Operand);
                break;
            case Add add:
                WriteBinary(writer, "add", add.Left, add.Right);
                break;
            case Subtract subtract:
                WriteBinary(writer, "sub", subtract.Left, subtract.Right);
                break;
            case Mul mul:
                WriteBinary(writer, "mul", mul.Left, mul.Right);
                break;
            case Div div:
                WriteBinary(writer, "div", div.Left, div.Right);
                break;
            case Concat concat:
                WriteList(writer, "concat", concat.Parts);
                break;
            case Choose choice:
                WriteChoose(writer, choice);
                break;
            case Coalesce coalesce:
                WriteBinary(writer, "coalesce", coalesce.Left, coalesce.Right);
                break;
            case null:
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

        var opcode = properties.Current;
        return properties.MoveNext()
            ? throw new JsonException("An expression object has one opcode.")
            : ReadOpcode(opcode.Name, opcode.Value);
    }

    private static Expr ReadOpcode(string name, JsonElement element)
    {
        return name switch
        {
            "path" => new Path(RequiredString(element)),
            "lit" => Read(element) is Literal literal
                ? literal
                : throw new JsonException("lit takes a literal."),
            "eq" => ReadBinary(element, static (left, right) => new Eq(left, right)),
            "ne" => ReadBinary(element, static (left, right) => new Ne(left, right)),
            "lt" => ReadBinary(element, static (left, right) => new Lt(left, right)),
            "gt" => ReadBinary(element, static (left, right) => new Gt(left, right)),
            "and" => new All(ReadList(element, 2)),
            "or" => new Any(ReadList(element, 2)),
            "not" => new Negate(Read(element)),
            "add" => ReadBinary(element, static (left, right) => new Add(left, right)),
            "sub" => ReadBinary(element, static (left, right) => new Subtract(left, right)),
            "mul" => ReadBinary(element, static (left, right) => new Mul(left, right)),
            "div" => ReadBinary(element, static (left, right) => new Div(left, right)),
            "concat" => new Concat(ReadList(element, 1)),
            "if" => ReadChoose(element),
            "coalesce" => ReadBinary(element, static (left, right) => new Coalesce(left, right)),
            _ => throw new JsonException($"Unknown opcode '{name}'."),
        };
    }

    private static Expr ReadBinary(JsonElement element, Func<Expr, Expr, Expr> create)
    {
        var terms = ReadList(element, 2);
        return terms.Count is 2
            ? create(terms[0], terms[1])
            : throw new JsonException("This opcode takes two operands.");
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
        writer.WriteString("path", path.Key);
        writer.WriteEndObject();
    }

    private static void WriteUnary(Utf8JsonWriter writer, string opcode, Expr operand)
    {
        writer.WriteStartObject();
        writer.WritePropertyName(opcode);
        Write(writer, operand);
        writer.WriteEndObject();
    }

    private static void WriteBinary(Utf8JsonWriter writer, string opcode, Expr left, Expr right) => WriteList(writer, opcode, [left, right]);

    private static void WriteChoose(Utf8JsonWriter writer, Choose choice) => WriteList(writer, "if", [choice.Condition, choice.WhenTrue, choice.WhenFalse]);

    private static void WriteList(Utf8JsonWriter writer, string opcode, IReadOnlyList<Expr> terms)
    {
        writer.WriteStartObject();
        writer.WritePropertyName(opcode);
        writer.WriteStartArray();
        foreach (var term in terms)
        {
            Write(writer, term);
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
    }
}
