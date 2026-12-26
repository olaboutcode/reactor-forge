using System.Text.Json.Nodes;

namespace ReactorForge.Tests;

public sealed class TypedStateTests
{
    public TypedStateTests() => Forge.ClearDocuments();

    [Fact]
    public void Apply_increment_adds_one()
    {
        var state = Run(
            "bag-increment",
            """{ "name": "button", "state": { "count": { "type": "number", "value": 0 } }, "actions": [ { "increment": "count" } ] }""");

        Assert.True(state.Read("count") is JsonValue count && count.TryGetValue(out double number) && number == 1);
    }

    [Fact]
    public void Apply_toggle_flips_a_bool()
    {
        var (document, state) = Open(
            "bag-toggle",
            """{ "name": "button", "state": { "open": { "type": "bool", "value": false } }, "actions": [ { "toggle": "open" } ] }""");

        Tap(document, state);
        Assert.True(state.Read("open") is JsonValue opened && opened.TryGetValue(out bool first) && first);

        Tap(document, state);
        Assert.True(state.Read("open") is JsonValue closed && closed.TryGetValue(out bool second) && !second);
    }

    [Fact]
    public void Parse_rejects_a_string_stored_as_a_number()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse(
            """
            {
              "version": "bag-mismatch",
              "pages": { "home": { "name": "label", "state": { "count": { "type": "number", "value": "no" } } } }
            }
            """));

        Assert.Contains("pages.home.state.count: 'count' is a number.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Apply_rejects_a_string_written_into_a_number()
    {
        var document = Forge.Parse(
            """
            {
              "version": "bag-path-type",
              "pages": {
                "home": {
                  "name": "button",
                  "state": { "count": { "type": "number", "value": 0 } },
                  "actions": [ { "set": { "count": { "path": "label" } } } ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");

        var error = Assert.Throws<FormatException>(() => Tap(document, state, """{ "label": "no" }"""));

        Assert.Contains("'count' is a number.", error.Message, StringComparison.Ordinal);
        Assert.True(state.Read("count") is JsonValue count && count.TryGetValue(out double number) && number == 0);
    }

    [Fact]
    public void A_toggle_runs_its_trigger_once()
    {
        var state = Run(
            "bag-trigger-open",
            """
            { "name": "button",
              "state": { "open": { "type": "bool", "value": false }, "count": { "type": "number", "value": 0 } },
              "triggers": { "open": { "increment": "count" }, "count": { "toggle": "open" } },
              "actions": [ { "toggle": "open" } ] }
            """);

        Assert.True(state.Read("open") is JsonValue open && open.TryGetValue(out bool flag) && flag);
        Assert.True(state.Read("count") is JsonValue count && count.TryGetValue(out double number) && number == 1);
    }

    [Fact]
    public void An_increment_runs_its_trigger_once()
    {
        var state = Run(
            "bag-trigger-count",
            """
            { "name": "button",
              "state": { "open": { "type": "bool", "value": false }, "count": { "type": "number", "value": 0 } },
              "triggers": { "open": { "increment": "count" }, "count": { "toggle": "open" } },
              "actions": [ { "increment": "count" } ] }
            """);

        Assert.True(state.Read("count") is JsonValue count && count.TryGetValue(out double number) && number == 1);
        Assert.True(state.Read("open") is JsonValue open && open.TryGetValue(out bool flag) && flag);
    }

    [Fact]
    public void The_initial_copy_does_not_run_a_trigger()
    {
        var (_, state) = Open(
            "bag-seed",
            """
            { "name": "label",
              "state": { "open": false, "count": 0 },
              "triggers": { "open": { "increment": "count" } } }
            """);

        Assert.True(state.Read("open") is JsonValue open && open.TryGetValue(out bool flag) && !flag);
        Assert.True(state.Read("count") is JsonValue count && count.TryGetValue(out double number) && number == 0);
    }

    [Fact]
    public void The_same_value_does_not_run_a_trigger()
    {
        var (document, state) = Open(
            "bag-same",
            """
            { "name": "button",
              "state": { "count": 0, "open": false },
              "triggers": { "count": { "toggle": "open" } },
              "actions": [ { "set": { "count": { "lit": 0 } } } ] }
            """);
        var next = Forge.Parse(
            """
            {
              "version": "bag-same-one",
              "pages": { "home": { "name": "button", "actions": [ { "set": { "count": { "lit": 1 } } } ] } }
            }
            """);

        Tap(document, state);
        Assert.True(state.Read("open") is JsonValue still && still.TryGetValue(out bool closed) && !closed);

        Tap(next, state);
        Assert.True(state.Read("open") is JsonValue opened && opened.TryGetValue(out bool first) && first);
        Assert.True(state.Read("count") is JsonValue count && count.TryGetValue(out double number) && number == 1);

        Tap(next, state);
        Assert.True(state.Read("open") is JsonValue held && held.TryGetValue(out bool second) && second);
    }

    [Fact]
    public void A_missing_bool_starts_false_and_a_missing_number_starts_at_zero()
    {
        var toggled = Run("bag-missing-toggle", """{ "name": "button", "actions": [ { "toggle": "open" } ] }""");
        var stepped = Run(
            "bag-step",
            """{ "name": "button", "actions": [ { "increment": { "key": "count", "by": 2 } } ] }""");

        Assert.True(toggled.Read("open") is JsonValue open && open.TryGetValue(out bool flag) && flag);
        Assert.True(stepped.Read("count") is JsonValue count && count.TryGetValue(out double number) && number == 2);
    }

    [Fact]
    public void Toggle_rejects_text_and_increment_rejects_text()
    {
        var toggle = Assert.Throws<FormatException>(() => Run(
            "bag-text-toggle",
            """{ "name": "button", "state": { "note": "A" }, "actions": [ { "toggle": "note" } ] }"""));
        var step = Assert.Throws<FormatException>(() => Run(
            "bag-text-step",
            """{ "name": "button", "state": { "note": "A" }, "actions": [ { "increment": "note" } ] }"""));

        Assert.Contains("'note' is not a bool.", toggle.Message, StringComparison.Ordinal);
        Assert.Contains("'note' is not a number.", step.Message, StringComparison.Ordinal);
    }

    private static ScreenState Run(string version, string body)
    {
        var (document, state) = Open(version, body);
        Tap(document, state);
        return state;
    }

    private static (ForgeDocument Document, ScreenState State) Open(string version, string body)
    {
        var document = Forge.Parse(
            $$"""
            {
              "version": "{{version}}",
              "pages": { "home": {{body}} }
            }
            """);
        return (document, ScreenState.From(document, "home"));
    }

    private static void Tap(ForgeDocument document, ScreenState state, string? data = null)
    {
        Forge.Apply(
            document,
            "home",
            JsonNode.Parse(data ?? "{}")!,
            state,
            document.Pages["home"].Actions[0].Command);
    }
}
