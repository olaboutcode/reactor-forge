using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class TypedStateTests
{
    [Fact]
    public void Check_accepts_a_typed_number_and_a_path_set()
    {
        var document = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Label(ForgeDsl.Path("title"))
                .State("count", 0)
                .On("tap", ForgeDsl.Set("count", ForgeDsl.Path("label"))));

        ForgeDsl.Check(document);
    }

    [Fact]
    public void Check_rejects_a_string_stored_as_a_number()
    {
        var document = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Label(ForgeDsl.Path("title"))
                .State("count", 0)
                .On("tap", ForgeDsl.Set("count", ForgeDsl.Lit("no"))));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains("pages.home.actions[0]: 'count' is a number.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Check_rejects_an_unknown_type()
    {
        var document = JsonSerializer.Deserialize<ForgeDocument>(
            """
            {
              "version": "typed-date",
              "pages": { "home": { "name": "label", "state": { "count": { "type": "date", "value": 1 } } } }
            }
            """,
            JsonSerializerOptions.Web);

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document!));

        Assert.Contains("pages.home.state.count: 'date' is not a local literal type.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Check_rejects_a_navigate_trigger()
    {
        var document = JsonSerializer.Deserialize<ForgeDocument>(
            """
            {
              "version": "typed-navigate",
              "pages": {
                "home": {
                  "name": "label",
                  "state": { "open": false },
                  "triggers": { "open": { "navigate": { "page": "detail" } } }
                }
              }
            }
            """,
            JsonSerializerOptions.Web);

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document!));

        Assert.Contains("pages.home.triggers.open: A trigger stays in the document.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Check_rejects_a_toggle_of_a_number()
    {
        var document = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Label(ForgeDsl.Path("title"))
                .State("count", 0)
                .Trigger("count", ForgeDsl.Toggle("count")));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains("pages.home.triggers.count: 'count' is a number.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_literal_object_stays_an_untyped_literal()
    {
        var node = JsonSerializer.Deserialize<ComponentNode>(
            """{ "name": "label", "state": { "count": { "lit": 1 }, "open": false } }""",
            JsonSerializerOptions.Web);

        Assert.Null(node!.StateTypes);
        Assert.True(node.State?["count"] is Number { Value: 1 });
        Assert.True(node.State?["open"] is Flag { Value: false });
    }

    [Fact]
    public void Typed_state_toggle_and_increment_round_trip()
    {
        var node = ForgeDsl.Label(ForgeDsl.Path("title"))
            .State("mode", "one")
            .State("count", 0)
            .State("open", false)
            .Trigger("open", ForgeDsl.Increment("count"))
            .On("tap", ForgeDsl.Increment("count", 2))
            .On("tap", ForgeDsl.Toggle("open"));

        var json = JsonSerializer.Serialize(node, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("\"mode\":{\"type\":\"string\",\"value\":\"one\"}", json, StringComparison.Ordinal);
        Assert.Contains("\"count\":{\"type\":\"number\",\"value\":0}", json, StringComparison.Ordinal);
        Assert.Contains("\"open\":{\"type\":\"bool\",\"value\":false}", json, StringComparison.Ordinal);
        Assert.Contains("\"triggers\":{\"open\":{\"increment\":\"count\"}}", json, StringComparison.Ordinal);
        Assert.Contains("\"increment\":{\"key\":\"count\",\"by\":2}", json, StringComparison.Ordinal);
        Assert.Contains("\"toggle\":\"open\"", json, StringComparison.Ordinal);
        Assert.Equal("string", restored!.StateTypes?["mode"]);
        Assert.Equal("number", restored.StateTypes?["count"]);
        Assert.Equal("bool", restored.StateTypes?["open"]);
        Assert.True(restored.Triggers?["open"] is Increment { StateKey: "count", Step: 1 });
        Assert.True(restored.Actions[0].Command is Increment { StateKey: "count", Step: 2 });
        Assert.True(restored.Actions[1].Command is Toggle { StateKey: "open" });
    }

    [Fact]
    public void The_value_sets_the_type()
    {
        var node = ForgeDsl.Label(ForgeDsl.Path("title"))
            .State("count", 0)
            .State("width", 1.5)
            .State("open", false)
            .State("mode", "one");

        Assert.Equal("number", node.StateTypes?["count"]);
        Assert.Equal("number", node.StateTypes?["width"]);
        Assert.Equal("bool", node.StateTypes?["open"]);
        Assert.Equal("string", node.StateTypes?["mode"]);
        Assert.True(node.State?["count"] is Number { Value: 0 });
        Assert.True(node.State?["width"] is Number { Value: 1.5 });
    }

    [Fact]
    public void A_later_value_replaces_the_type()
    {
        var node = ForgeDsl.Label(ForgeDsl.Path("title")).State("count", 0).State("count", "1");

        Assert.Equal("string", node.StateTypes?["count"]);
        Assert.True(node.State?["count"] is Text { Value: "1" });
    }

    [Fact]
    public void The_builder_rejects_a_host_trigger_and_a_step_that_is_not_a_number()
    {
        var step = Assert.Throws<ArgumentException>(() => ForgeDsl.Increment("count", double.NaN));
        var trigger = Assert.Throws<ArgumentException>(() =>
            ForgeDsl.Label(ForgeDsl.Path("title")).Trigger("open", ForgeDsl.Navigate("detail")));

        Assert.Contains("The step is a number.", step.Message, StringComparison.Ordinal);
        Assert.Contains("A trigger stays in the document.", trigger.Message, StringComparison.Ordinal);
    }
}
