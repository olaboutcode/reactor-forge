using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class ArrayOpcodeTests
{
    [Fact]
    public void Array_opcodes_round_trip()
    {
        var stack = ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Filter(
                ForgeDsl.Path("rows"),
                ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Path("state.query")))),
            ForgeDsl.Label(ForgeDsl.Map(ForgeDsl.Path("rows"), ForgeDsl.Path("title"))),
            ForgeDsl.Label(ForgeDsl.Count(ForgeDsl.Path("rows"))),
            ForgeDsl.Label(ForgeDsl.Count(
                ForgeDsl.Path("rows"),
                ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article")))),
            ForgeDsl.Label(ForgeDsl.Sum(ForgeDsl.Path("amounts"))),
            ForgeDsl.Label(ForgeDsl.Min(ForgeDsl.Path("amounts"))),
            ForgeDsl.Label(ForgeDsl.Max(ForgeDsl.Path("amounts"))));

        var json = JsonSerializer.Serialize(stack, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains(
            """{"filter":[{"path":"rows"},{"eq":[{"path":"kind"},{"path":"state.query"}]}]}""",
            json,
            StringComparison.Ordinal);
        Assert.Contains("""{"map":[{"path":"rows"},{"path":"title"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"count":[{"path":"rows"}]}""", json, StringComparison.Ordinal);
        Assert.Contains(
            """{"count":[{"path":"rows"},{"eq":[{"path":"kind"},"article"]}]}""",
            json,
            StringComparison.Ordinal);
        Assert.Contains("""{"sum":[{"path":"amounts"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"min":[{"path":"amounts"}]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"max":[{"path":"amounts"}]}""", json, StringComparison.Ordinal);
        Assert.NotNull(restored);
        Assert.True(restored.Children[0].Value is Filter { Items: Path { Key: "rows" }, Predicate: Eq });
        Assert.True(restored.Children[1].Value is Map { Items: Path { Key: "rows" }, Projection: Path { Key: "title" } });
        Assert.True(restored.Children[2].Value is Count { Items: Path { Key: "rows" }, Predicate: null });
        Assert.True(
            restored.Children[3].Value is Count { Items: Path { Key: "rows" }, Predicate: Eq matched }
            && matched.Right is Literal article
            && article is Text { Value: "article" });
        Assert.True(restored.Children[4].Value is Sum { Items: Path { Key: "amounts" } });
        Assert.True(restored.Children[5].Value is Min { Items: Path { Key: "amounts" } });
        Assert.True(restored.Children[6].Value is Max { Items: Path { Key: "amounts" } });
    }

    [Fact]
    public void Array_opcodes_reject_a_bad_shape()
    {
        Reject("""{"filter":[{"path":"rows"}]}""", "This opcode needs more operands.");
        Reject("""{"map":[{"path":"rows"},{"path":"title"},1]}""", "This opcode takes two operands.");
        Reject("""{"count":[]}""", "This opcode needs more operands.");
        Reject("""{"count":[1,true,false]}""", "count takes an array and an optional predicate.");
        Reject("""{"sum":[{"path":"amounts"},1]}""", "sum takes an array.");
        Reject("""{"sum":1}""", "This opcode takes a JSON array.");
        Reject("""{"min":[{"path":"amounts"},1]}""", "min takes an array.");
        Reject("""{"max":1}""", "This opcode takes a JSON array.");
    }

    private static void Reject(string value, string message)
    {
        var json = "{\"version\":\"1\",\"pages\":{\"home\":{\"name\":\"label\",\"value\":" + value + "}}}";
        var error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ForgeDocument>(json, JsonSerializerOptions.Web));
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }
}
