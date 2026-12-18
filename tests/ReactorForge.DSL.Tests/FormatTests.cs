using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class FormatTests
{
    [Fact]
    public void Format_round_trips()
    {
        var stack = ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("price"), FormatStyle.Currency, ForgeDsl.Lit("USD"))),
            ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("days"), FormatStyle.Count, ForgeDsl.Lit("day"), ForgeDsl.Lit("days"))));

        var json = JsonSerializer.Serialize(stack, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("""{"format":[{"path":"price"},"currency","USD"]}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"format":[{"path":"days"},"count","day","days"]}""", json, StringComparison.Ordinal);
        Assert.NotNull(restored);
        Assert.True(
            restored.Children[0].Value is Format currency
            && currency.Style is FormatStyle.Currency
            && currency.Value is Path { Key: "price" }
            && currency.Args is [Literal iso]
            && iso is Text { Value: "USD" });
        Assert.True(
            restored.Children[1].Value is Format count
            && count.Style is FormatStyle.Count
            && count.Value is Path { Key: "days" }
            && count.Args is [Literal singular, Literal plural]
            && singular is Text { Value: "day" }
            && plural is Text { Value: "days" });
    }

    [Fact]
    public void Format_rejects_an_unknown_style()
    {
        var read = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ForgeDocument>(
            """{"version":"1","pages":{"home":{"name":"label","value":{"format":[1,"nope"]}}}}""",
            JsonSerializerOptions.Web));
        Assert.Contains("pages.home.value: Unknown format style 'nope'.", read.Message, StringComparison.Ordinal);
    }
}
