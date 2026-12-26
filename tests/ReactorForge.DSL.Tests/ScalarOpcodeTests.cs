using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class ScalarOpcodeTests
{
    [Fact]
    public void String_scalar_opcodes_round_trip()
    {
        var stack = ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.ToLower(ForgeDsl.Path("title"))),
            ForgeDsl.Label(ForgeDsl.ToUpper(ForgeDsl.Path("title"))),
            ForgeDsl.Label(ForgeDsl.Trim(ForgeDsl.Path("title"))),
            ForgeDsl.Label(ForgeDsl.Substring(ForgeDsl.Path("title"), ForgeDsl.Lit(2), ForgeDsl.Lit(5))),
            ForgeDsl.Label(ForgeDsl.Substring(ForgeDsl.Path("title"), ForgeDsl.Lit(2))),
            ForgeDsl.Label(ForgeDsl.Replace(ForgeDsl.Path("title"), ForgeDsl.Lit("l"), ForgeDsl.Lit("L"))),
            ForgeDsl.Label(ForgeDsl.Length(ForgeDsl.Path("title"))));

        var json = JsonSerializer.Serialize(stack, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("""{"toLower":[{"path":"title"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"toUpper":[{"path":"title"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"trim":[{"path":"title"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"substring":[{"path":"title"},2,5]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"substring":[{"path":"title"},2]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"replace":[{"path":"title"},"l","L"]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"length":[{"path":"title"}]}""", json, StringComparison.Ordinal);
        Assert.NotNull(restored);
        Assert.True(restored.Children[0].Value is ToLower { Text: Path { Key: "title" } });
        Assert.True(restored.Children[1].Value is ToUpper { Text: Path { Key: "title" } });
        Assert.True(restored.Children[2].Value is Trim { Text: Path { Key: "title" } });
        Assert.True(
            restored.Children[3].Value is Substring { Text: Path { Key: "title" }, Start: Literal start, Length: Literal length }
            && start is Number { Value: 2 }
            && length is Number { Value: 5 });
        Assert.True(restored.Children[4].Value is Substring { Start: Literal only, Length: null } && only is Number { Value: 2 });
        Assert.True(
            restored.Children[5].Value is Replace { Text: Path { Key: "title" }, Part: Literal part, Replacement: Literal next }
            && part is Text { Value: "l" }
            && next is Text { Value: "L" });
        Assert.True(restored.Children[6].Value is Length { Text: Path { Key: "title" } });
    }

    [Fact]
    public void Array_and_math_opcodes_round_trip()
    {
        var stack = ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.First(ForgeDsl.Path("amounts"))),
            ForgeDsl.Label(ForgeDsl.Last(ForgeDsl.Path("amounts"))),
            ForgeDsl.Label(ForgeDsl.Slice(ForgeDsl.Path("rows"), ForgeDsl.Lit(1))),
            ForgeDsl.Label(ForgeDsl.Slice(ForgeDsl.Path("rows"), ForgeDsl.Lit(1), ForgeDsl.Lit(2))),
            ForgeDsl.Label(ForgeDsl.IndexOf(ForgeDsl.Path("amounts"), ForgeDsl.Lit(2))),
            ForgeDsl.Label(ForgeDsl.Abs(ForgeDsl.Path("delta"))),
            ForgeDsl.Label(ForgeDsl.Round(ForgeDsl.Path("delta"))),
            ForgeDsl.Label(ForgeDsl.Clamp(ForgeDsl.Path("score"), ForgeDsl.Lit(0), ForgeDsl.Lit(5))));

        var json = JsonSerializer.Serialize(stack, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("""{"first":[{"path":"amounts"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"last":[{"path":"amounts"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"slice":[{"path":"rows"},1]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"slice":[{"path":"rows"},1,2]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"indexOf":[{"path":"amounts"},2]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"abs":[{"path":"delta"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"round":[{"path":"delta"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"clamp":[{"path":"score"},0,5]}""", json, StringComparison.Ordinal);
        Assert.NotNull(restored);
        Assert.True(restored.Children[0].Value is First { Items: Path { Key: "amounts" } });
        Assert.True(restored.Children[1].Value is Last { Items: Path { Key: "amounts" } });
        Assert.True(restored.Children[2].Value is Slice { Items: Path { Key: "rows" }, Start: Literal start, Count: null } && start is Number { Value: 1 });
        Assert.True(
            restored.Children[3].Value is Slice { Count: Literal count }
            && count is Number { Value: 2 });
        Assert.True(
            restored.Children[4].Value is IndexOf { Items: Path { Key: "amounts" }, Value: Literal sought }
            && sought is Number { Value: 2 });
        Assert.True(restored.Children[5].Value is Abs { Value: Path { Key: "delta" } });
        Assert.True(restored.Children[6].Value is Round { Value: Path { Key: "delta" } });
        Assert.True(
            restored.Children[7].Value is Clamp { Value: Path { Key: "score" }, Low: Literal low, High: Literal high }
            && low is Number { Value: 0 }
            && high is Number { Value: 5 });
    }

    [Fact]
    public void Scalar_opcodes_reject_a_bad_shape()
    {
        Reject("""{"toLower":"title"}""", "This opcode takes a JSON array.");
        Reject("""{"toLower":[{"path":"title"},1]}""", "toLower takes an array.");
        Reject("""{"substring":[{"path":"title"}]}""", "This opcode needs more operands.");
        Reject("""{"substring":[{"path":"title"},0,1,2]}""", "substring takes text, a start, and an optional length.");
        Reject("""{"replace":[{"path":"title"},"l"]}""", "This opcode needs more operands.");
        Reject("""{"replace":[{"path":"title"},"l","L",1]}""", "replace takes three operands.");
        Reject("""{"slice":[{"path":"rows"}]}""", "This opcode needs more operands.");
        Reject("""{"slice":[{"path":"rows"},0,1,2]}""", "slice takes an array, a start, and an optional count.");
        Reject("""{"indexOf":[{"path":"amounts"}]}""", "This opcode needs more operands.");
        Reject("""{"indexOf":[{"path":"amounts"},2,3]}""", "This opcode takes two operands.");
        Reject("""{"clamp":[{"path":"score"},0]}""", "This opcode needs more operands.");
        Reject("""{"clamp":[{"path":"score"},0,5,1]}""", "clamp takes three operands.");
        Reject("""{"abs":1}""", "This opcode takes a JSON array.");
    }

    [Fact]
    public void Check_rejects_a_scalar_opcode()
    {
        Reject(ForgeDsl.ToLower(ForgeDsl.Lit(1)), "toLower needs text.");
        Reject(ForgeDsl.Replace(ForgeDsl.Lit("a"), ForgeDsl.Lit(""), ForgeDsl.Lit("b")), "replace needs a part.");
        Reject(ForgeDsl.Replace(ForgeDsl.Path("title"), ForgeDsl.Lit(""), ForgeDsl.Lit("b")), "replace needs a part.");
        Reject(ForgeDsl.Clamp(ForgeDsl.Lit(1), ForgeDsl.Lit(3), ForgeDsl.Lit(2)), "clamp needs a range.");
        Reject(ForgeDsl.Slice(ForgeDsl.Lit(1), ForgeDsl.Lit(0)), "slice needs an array.");
        Reject(ForgeDsl.Slice(ForgeDsl.Path("rows"), ForgeDsl.Lit(0), ForgeDsl.Lit(1001)), "slice accepts at most 1000 elements.");
        Reject(ForgeDsl.Substring(ForgeDsl.Lit("ab"), ForgeDsl.Lit(1.5)), "substring needs a whole number.");
        Reject(ForgeDsl.Substring(ForgeDsl.Lit("ab"), ForgeDsl.Lit(-1)), "substring needs a whole number.");
        Reject(ForgeDsl.Substring(ForgeDsl.Lit("ab"), ForgeDsl.Lit(3)), "substring is outside the text.");
        Reject(ForgeDsl.Abs(ForgeDsl.Lit("a")), "abs needs numbers.");
    }

    [Fact]
    public void Check_accepts_a_constant_scalar()
    {
        ForgeDsl.Check(Page(ForgeDsl.Label(ForgeDsl.ToLower(ForgeDsl.Lit("Hello")))));
        ForgeDsl.Check(Page(ForgeDsl.Label(ForgeDsl.Clamp(ForgeDsl.Lit(7), ForgeDsl.Lit(0), ForgeDsl.Lit(5)))));
        ForgeDsl.Check(Page(ForgeDsl.Label(ForgeDsl.Substring(ForgeDsl.Lit("ab"), ForgeDsl.Lit(2), ForgeDsl.Lit(0)))));
    }

    private static void Reject(string value, string message)
    {
        var json = "{\"version\":\"1\",\"pages\":{\"home\":{\"name\":\"label\",\"value\":" + value + "}}}";
        var error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ForgeDocument>(json, JsonSerializerOptions.Web));
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    private static void Reject(Expr value, string message)
    {
        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(Page(ForgeDsl.Label(value))));
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    private static ForgeDocument Page(ComponentNode body) => ForgeDsl.Document().Page("home", body);
}
