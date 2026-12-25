using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class StringOpcodeTests
{
    [Fact]
    public void String_opcodes_round_trip()
    {
        var stack = ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Contains(ForgeDsl.Path("title"), ForgeDsl.Lit("n"))),
            ForgeDsl.Label(ForgeDsl.StartsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("On"))),
            ForgeDsl.Label(ForgeDsl.EndsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("ne"))));

        var json = JsonSerializer.Serialize(stack, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("""{"contains":[{"path":"title"},"n"]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"startsWith":[{"path":"title"},"On"]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"endsWith":[{"path":"title"},"ne"]}""", json, StringComparison.Ordinal);
        Assert.NotNull(restored);
        Assert.True(
            restored.Children[0].Value is Contains { Text: Path { Key: "title" }, Part: Literal part }
            && part is Text { Value: "n" });
        Assert.True(
            restored.Children[1].Value is StartsWith { Text: Path { Key: "title" }, Prefix: Literal prefix }
            && prefix is Text { Value: "On" });
        Assert.True(
            restored.Children[2].Value is EndsWith { Text: Path { Key: "title" }, Suffix: Literal suffix }
            && suffix is Text { Value: "ne" });
    }

    [Fact]
    public void String_opcodes_reject_a_bad_shape()
    {
        Reject("""{"contains":[{"path":"title"}]}""", "This opcode needs more operands.");
        Reject("""{"startsWith":[{"path":"title"},"On",1]}""", "This opcode takes two operands.");
        Reject("""{"endsWith":"ne"}""", "This opcode takes a JSON array.");
    }

    private static void Reject(string value, string message)
    {
        var json = "{\"version\":\"1\",\"pages\":{\"home\":{\"name\":\"label\",\"value\":" + value + "}}}";
        var error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ForgeDocument>(json, JsonSerializerOptions.Web));
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }
}
