using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge.Tests;

public sealed class LocalLiteralTests
{
    public LocalLiteralTests() => Forge.ClearDocuments();

    [Fact]
    public void Parse_rejects_a_dotted_key()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse(
            """
            {
              "version": "literals-key",
              "pages": { "home": { "name": "label", "state": { "user.name": "A" } } }
            }
            """));

        Assert.Contains("pages.home.state: 'user.name' is not an identifier.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Apply_rejects_an_object()
    {
        var document = Forge.Parse(
            """
            {
              "version": "literals-object",
              "pages": {
                "home": {
                  "name": "button",
                  "actions": [ { "set": { "note": { "path": "item" } } } ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");

        var error = Assert.Throws<FormatException>(() => Forge.Apply(
            document,
            "home",
            JsonNode.Parse("""{ "item": { "a": 1 } }""")!,
            state,
            document.Pages["home"].Actions[0].Command));

        Assert.Contains("'note' is not a local literal.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Apply_rejects_a_dotted_key()
    {
        var document = Forge.Parse(
            """
            {
              "version": "literals-set",
              "pages": {
                "home": {
                  "name": "button",
                  "actions": [ { "set": { "user.name": { "lit": "A" } } } ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");

        var error = Assert.Throws<FormatException>(() => Forge.Apply(
            document,
            "home",
            JsonNode.Parse("{}")!,
            state,
            document.Pages["home"].Actions[0].Command));

        Assert.Contains("'user.name' is not an identifier.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_rejects_an_entry_that_copies_an_object()
    {
        var document = Forge.Parse(
            """
            {
              "version": "literals-entry",
              "pages": { "home": { "name": "entry", "id": "note", "value": "item" } }
            }
            """);

        var error = Assert.Throws<FormatException>(() => Forge.Render(
            document,
            "home",
            JsonNode.Parse("""{ "item": { "a": 1 } }""")!));

        Assert.Contains("'note' is not a local literal.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_rejects_a_dotted_entry_id()
    {
        var document = Forge.Parse(
            """
            {
              "version": "literals-id",
              "pages": { "home": { "name": "entry", "id": "user.name", "value": { "lit": "" } } }
            }
            """);

        var error = Assert.Throws<FormatException>(() => Forge.Render(document, "home", JsonNode.Parse("{}")!));

        Assert.Contains("'user.name' is not an identifier.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_null_in_state()
    {
        var error = Assert.Throws<JsonException>(() => Forge.Parse(
            """
            {
              "version": "literals-null",
              "pages": { "home": { "name": "label", "state": { "note": null } } }
            }
            """));

        Assert.Contains("pages.home.state: An expression must be a literal or an opcode object.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_an_expression_in_state()
    {
        var error = Assert.Throws<JsonException>(() => Forge.Parse(
            """
            {
              "version": "literals-json",
              "pages": { "home": { "name": "label", "state": { "note": { "path": "name" } } } }
            }
            """));

        Assert.Contains("pages.home.state: Screen state holds literals.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_an_empty_key()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse(
            """
            {
              "version": "literals-empty",
              "pages": { "home": { "name": "label", "state": { "": "A" } } }
            }
            """));

        Assert.Contains("pages.home.state: '' is not an identifier.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Apply_rejects_a_bag_over_4_kb()
    {
        var text = new string('a', 4095);
        var document = Forge.Parse(
            $$"""
            {
              "version": "literals-budget",
              "pages": {
                "home": {
                  "name": "button",
                  "state": { "n": "{{text}}" },
                  "actions": [ { "set": { "x": { "lit": "a" } } } ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");

        var error = Assert.Throws<FormatException>(() => Forge.Apply(
            document,
            "home",
            JsonNode.Parse("{}")!,
            state,
            document.Pages["home"].Actions[0].Command));

        Assert.Contains("The local literals are over 4 KB.", error.Message, StringComparison.Ordinal);
        Assert.True(state.Read("n") is JsonValue kept && kept.TryGetValue(out string? word) && string.Equals(word, text, StringComparison.Ordinal));
        Assert.False(state.Holds("x"));
    }

    [Fact]
    public void Apply_rejects_null()
    {
        var document = Forge.Parse(
            """
            {
              "version": "literals-missing",
              "pages": {
                "home": {
                  "name": "button",
                  "actions": [ { "set": { "note": { "path": "missing" } } } ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");

        var error = Assert.Throws<FormatException>(() => Forge.Apply(
            document,
            "home",
            JsonNode.Parse("{}")!,
            state,
            document.Pages["home"].Actions[0].Command));

        Assert.Contains("'note' is not a local literal.", error.Message, StringComparison.Ordinal);
        Assert.False(state.Holds("note"));
    }

    [Fact]
    public void Render_skips_an_entry_whose_value_is_missing()
    {
        var document = Forge.Parse(
            """
            {
              "version": "literals-skip",
              "pages": { "home": { "name": "entry", "id": "note", "value": "missing" } }
            }
            """);
        var state = ScreenState.From(document, "home");

        Forge.Render(document, "home", JsonNode.Parse("{}")!, state);

        Assert.False(state.Holds("note"));
    }

    [Fact]
    public void A_cleared_entry_stores_an_empty_string()
    {
        var document = Forge.Parse(
            """
            {
              "version": "literals-clear",
              "pages": { "home": { "name": "entry", "id": "note", "value": { "lit": "A" } } }
            }
            """);
        var state = ScreenState.From(document, "home");
        var entry = Assert.IsType<MauiReactor.Entry>(Forge.Render(document, "home", JsonNode.Parse("{}")!, state));
        var command = ((IInputView)entry).TextChangedEvent;
        Assert.NotNull(command);

        command.Execute(null, new TextChangedEventArgs("A", null!));

        Assert.True(state.Read("note") is JsonValue kept && kept.TryGetValue(out string? word) && string.Equals(word, "", StringComparison.Ordinal));
    }
}
