using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using LayoutOptions = Microsoft.Maui.Controls.LayoutOptions;
using Style = ReactorForge.Internals.Style;
using VisualMarker = Microsoft.Maui.Controls.VisualMarker;

// The registry and the document cache are process-wide.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace ReactorForge.Tests;

public sealed class ForgeTests
{
    public ForgeTests()
    {
        Forge.ClearDocuments();
        Tokens.Clear();
    }

    [Fact]
    public void Parse_reads_a_document()
    {
        var document = Forge.Parse("""
            {
              "version": "2026-12-04.1",
              "pages": { "home": { "name": "label" } }
            }
            """);

        Assert.Equal("2026-12-04.1", document.Version);
        Assert.Empty(document.Components);
        Assert.Equal("label", document.Pages["home"].Name);
    }

    [Fact]
    public void Parse_rejects_a_document_without_a_version()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""{"pages":{}}"""));

        Assert.Contains("version", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_an_unnamed_document_entry()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""
            { "version": "1", "pages": { "home": {} } }
            """));

        Assert.Contains("pages.home: A page needs a body.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_a_document_that_is_not_an_object()
    {
        var error = Assert.Throws<JsonException>(() => Forge.Parse("[]"));

        Assert.Contains("JSON object", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_returns_the_cached_document_when_the_version_is_unchanged()
    {
        const string payload = """
            {
              "version": "2026-12-05.1",
              "pages": {
                "home": {
                  "name": "label",
                  "value": { "concat": [ { "path": "author.city" }, "!" ] },
                  "properties": { "textColor": "#112233" }
                }
              }
            }
            """;

        var first = Forge.Parse(payload);
        var second = Forge.Parse(payload);

        Assert.Same(first, second);
        var screen = first.Pages["home"];
        Assert.Same(screen.ValueFormula, second.Pages["home"].ValueFormula);
        Assert.Same(screen.Packed, second.Pages["home"].Packed);
        var formula = screen.ValueFormula;
        Assert.NotNull(formula);
        Assert.Equal(Opcode.Concat, formula.Steps[^1].Code);
        var style = Style.For(screen);
        Assert.False(style.IsEmpty);
        Assert.Equal(Color.FromArgb("#112233"), style.Colors[0]);
    }

    [Fact]
    public void Parse_reads_again_when_the_version_changes()
    {
        var first = Forge.Parse("""
            { "version": "2026-12-05.2", "pages": { "home": { "name": "label" } } }
            """);
        var second = Forge.Parse("""
            { "version": "2026-12-05.3", "pages": { "home": { "name": "button" } } }
            """);
        var again = Forge.Parse("""
            { "version": "2026-12-05.2", "pages": { "home": { "name": "label" } } }
            """);

        Assert.NotSame(first, second);
        Assert.Same(first, again);
        Assert.Equal("label", again.Pages["home"].Name);
        Assert.Equal("button", second.Pages["home"].Name);
    }

    [Fact]
    public void Parse_keeps_the_cached_document_when_a_later_payload_reuses_the_version()
    {
        var first = Forge.Parse("""
            { "version": "2026-12-05.4", "pages": { "home": { "name": "label" } } }
            """);
        var second = Forge.Parse("""
            { "version": "2026-12-05.4", "pages": { "home": { "name": "button" } } }
            """);

        Assert.Same(first, second);
        Assert.Equal("label", second.Pages["home"].Name);
    }

    [Fact]
    public void Parse_does_not_cache_a_rejected_document()
    {
        Assert.Throws<FormatException>(() => Forge.Parse("""
            { "version": "2026-12-05.5", "pages": { "home": {} } }
            """));

        var document = Forge.Parse("""
            { "version": "2026-12-05.5", "pages": { "home": { "name": "label" } } }
            """);

        Assert.Equal("label", document.Pages["home"].Name);
    }

    [Fact]
    public void A_cached_document_does_not_keep_screen_state()
    {
        const string payload = """
            {
              "version": "2026-12-05.6",
              "pages": {
                "home": {
                  "name": "label",
                  "value": "state.title",
                  "state": { "title": "One" }
                }
              }
            }
            """;

        var document = Forge.Parse(payload);
        var state = ScreenState.From(document, "home");
        state.Write("title", JsonValue.Create("Two"));

        var cached = Forge.Parse(payload);

        Assert.Same(document, cached);
        Assert.Equal("Two", Text(state.Read("title")));
        Assert.Equal("One", Text(ScreenState.From(cached, "home").Read("title")));
    }

    [Fact]
    public void Parse_splits_a_key_path_into_segments()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "prayers",
                  "children": [ { "name": "label", "value": "author.city" } ]
                }
              }
            }
            """);

        var home = document.Pages["home"];
        if (home.Items is not ReactorForge.Document.Path prayers)
        {
            throw new InvalidOperationException("Expected a path.");
        }

        Assert.Equal("prayers", prayers.Key);
        Assert.Equal("prayers", Assert.Single(prayers.Segments));
        var label = Assert.Single(home.Children);
        if (label.Value is not ReactorForge.Document.Path value)
        {
            throw new InvalidOperationException("Expected a path.");
        }

        Assert.Equal("author.city", value.Key);
        Assert.Equal("author", value.Segments[0]);
        Assert.Equal("city", value.Segments[1]);
        Assert.Equal(2, value.Segments.Length);
        var formula = label.ValueFormula;
        Assert.NotNull(formula);
        var step = Assert.Single(formula.Steps);
        Assert.Equal(Opcode.Path, step.Code);
        Assert.Equal("author", formula.Paths[step.Arg][0]);
        Assert.Equal("city", formula.Paths[step.Arg][1]);
    }

    [Fact]
    public void Render_shows_a_lit_value()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "lit-caption",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": { "lit": "Home" } },
                    { "name": "button", "value": { "lit": "Layout" } }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(stack);
        Assert.Equal("Home", Assigned(Assert.IsType<MauiReactor.Label>(children[0]), Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Layout", Assigned(Assert.IsType<MauiReactor.Button>(children[1]), Microsoft.Maui.Controls.Button.TextProperty));
    }

    [Fact]
    public void Parse_folds_a_constant_concat_to_a_literal()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "label",
                  "value": { "concat": ["Hello", " ", "there"] },
                  "when": { "eq": [1, 1] }
                }
              }
            }
            """);

        var home = document.Pages["home"];
        Assert.Equal("label", home.Name);
        var value = home.ValueFormula;
        Assert.NotNull(value);
        var step = Assert.Single(value.Steps);
        Assert.Equal(Opcode.Lit, step.Code);
        Assert.True(value.Literals[step.Arg] is Text { Value: "Hello there" });
        Assert.Empty(value.Paths);
        var when = home.WhenFormula;
        Assert.NotNull(when);
        var whenStep = Assert.Single(when.Steps);
        Assert.Equal(Opcode.Lit, whenStep.Code);
        Assert.True(when.Literals[whenStep.Arg] is Flag { Value: true });
    }

    [Fact]
    public void Parse_folds_a_constant_format_to_a_literal()
    {
        var document = InEnglish(() => Forge.Parse("""
            {
              "version": "format-fold",
              "pages": {
                "home": {
                  "name": "label",
                  "value": { "format": [1234.5, "number"] }
                }
              }
            }
            """));

        var formula = document.Pages["home"].ValueFormula;
        Assert.NotNull(formula);
        var step = Assert.Single(formula.Steps);
        Assert.Equal(Opcode.Lit, step.Code);
        Assert.True(formula.Literals[step.Arg] is Text { Value: "1,234.50" });
        Assert.Empty(formula.Paths);
    }

    [Fact]
    public void Render_formats_a_date_a_currency_a_percent_and_a_count()
    {
        var stack = InEnglish(() =>
        {
            Forge.ClearComponents();
            var document = Forge.Parse("""
                {
                  "version": "format-render",
                  "pages": {
                    "home": {
                      "name": "vStack",
                      "children": [
                        { "name": "label", "value": { "format": [ { "path": "when" }, "date" ] } },
                        { "name": "label", "value": { "format": [ { "path": "clock" }, "time" ] } },
                        { "name": "label", "value": { "format": [ { "path": "price" }, "currency", "USD" ] } },
                        { "name": "label", "value": { "format": [ { "path": "ratio" }, "percent" ] } },
                        { "name": "label", "value": { "format": [ { "path": "one" }, "count", "day", "days" ] } },
                        { "name": "label", "value": { "format": [ { "path": "many" }, "count", "day", "days" ] } }
                      ]
                    }
                  }
                }
                """);
            return Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""
                {
                  "when": "2024-03-15",
                  "clock": "13:45:00",
                  "price": 12.5,
                  "ratio": 0.5,
                  "one": 1,
                  "many": 5
                }
                """)));
        });

        var labels = Nodes(stack);
        Assert.Equal("3/15/2024", Value(labels[0]));
        Assert.Equal("1:45 PM", Spaces(Value(labels[1])));
        Assert.Equal("USD12.50", Value(labels[2]));
        Assert.Equal("50.00%", Value(labels[3]));
        Assert.Equal("day", Value(labels[4]));
        Assert.Equal("days", Value(labels[5]));
    }

    [Fact]
    public void Render_filters_maps_counts_and_sums()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "array-ops",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "query": "article" },
                  "children": [
                    { "name": "label", "value": { "filter": [ { "path": "rows" }, { "eq": [ { "path": "kind" }, { "path": "state.query" } ] } ] } },
                    { "name": "label", "value": { "map": [ { "path": "rows" }, { "path": "title" } ] } },
                    { "name": "label", "value": { "count": [ { "path": "rows" }, { "eq": [ { "path": "kind" }, { "path": "state.query" } ] } ] } },
                    { "name": "label", "value": { "count": [ { "path": "rows" } ] } },
                    { "name": "label", "value": { "sum": [ { "path": "amounts" } ] } }
                  ]
                }
              }
            }
            """);
        var data = Data("""
            {
              "rows": [
                { "kind": "article", "title": "One", "query": "other" },
                { "kind": "audio", "title": "Two", "query": "article" }
              ],
              "amounts": [ 1, 2, 3 ]
            }
            """);
        var state = ScreenState.From(document, "home");
        var labels = document.Pages["home"].Children;
        Assert.Equal("query", Assert.Single(labels[0].ValueFormula!.StateReads));

        var kept = Assert.IsType<JsonArray>(Evaluation.Run(labels[0].ValueFormula!, data, state));
        var titles = Assert.IsType<JsonArray>(Evaluation.Run(labels[1].ValueFormula!, data, state));
        var shown = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state)));

        Assert.Equal("One", kept[0]?["title"]?.GetValue<string>());
        Assert.Single(kept);
        Assert.Equal("One", titles[0]?.GetValue<string>());
        Assert.Equal("Two", titles[1]?.GetValue<string>());
        Assert.Equal("1", Value(shown[2]));
        Assert.Equal("2", Value(shown[3]));
        Assert.Equal("6", Value(shown[4]));
    }

    [Fact]
    public void Render_rejects_a_walk_past_1000_elements()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "array-cap",
              "pages": {
                "home": { "name": "label", "value": { "count": [ { "path": "amounts" } ] } }
              }
            }
            """);

        Assert.Equal("1000", Value(Assert.IsType<MauiReactor.Label>(Forge.Render(document, "home", Amounts(1000)))));
        var error = Assert.Throws<FormatException>(() => Forge.Render(document, "home", Amounts(1001)));
        Assert.Contains("count accepts at most 1000 elements.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_rejects_a_sum_that_is_not_numbers()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "array-sum",
              "pages": {
                "home": { "name": "label", "value": { "sum": [ { "path": "amounts" } ] } }
              }
            }
            """);

        var error = Assert.Throws<FormatException>(() => Forge.Render(document, "home", Data("""{ "amounts": [ 1, "a" ] }""")));
        Assert.Contains("sum needs numbers.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_a_constant_that_is_not_an_array()
    {
        var count = Assert.Throws<FormatException>(() => Forge.Parse("""
            {
              "version": "array-constant",
              "pages": { "home": { "name": "label", "value": { "count": [ 1 ] } } }
            }
            """));
        var filter = Assert.Throws<FormatException>(() => Forge.Parse("""
            {
              "version": "array-flag",
              "pages": { "home": { "name": "label", "value": { "filter": [ { "path": "rows" }, "no" ] } } }
            }
            """));

        Assert.Contains("count needs an array.", count.Message, StringComparison.Ordinal);
        Assert.Contains("filter needs a boolean.", filter.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_reads_min_and_max()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "array-bounds",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": { "min": [ { "path": "amounts" } ] } },
                    { "name": "label", "value": { "max": [ { "path": "amounts" } ] } }
                  ]
                }
              }
            }
            """);

        var shown = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(
            document,
            "home",
            Data("""{ "amounts": [ -2, 4, 0 ] }"""))));
        Assert.Equal("-2", Value(shown[0]));
        Assert.Equal("4", Value(shown[1]));
    }

    [Fact]
    public void Render_rejects_an_empty_min_and_a_value_that_is_not_a_number()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "array-min",
              "pages": { "home": { "name": "label", "value": { "min": [ { "path": "amounts" } ] } } }
            }
            """);

        var empty = Assert.Throws<FormatException>(() => Forge.Render(document, "home", Data("""{ "amounts": [] }""")));
        var text = Assert.Throws<FormatException>(() => Forge.Render(document, "home", Data("""{ "amounts": [ 1, "a" ] }""")));
        var over = Assert.Throws<FormatException>(() => Forge.Render(document, "home", Amounts(1001)));
        Assert.Contains("min needs an element.", empty.Message, StringComparison.Ordinal);
        Assert.Contains("min needs numbers.", text.Message, StringComparison.Ordinal);
        Assert.Contains("min accepts at most 1000 elements.", over.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_filters_with_and_or_and_not()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "array-logic",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": { "filter": [ { "path": "rows" }, { "and": [ { "eq": [ { "path": "kind" }, "article" ] }, { "path": "posted" } ] } ] } },
                    { "name": "label", "value": { "count": [ { "path": "rows" }, { "or": [ { "eq": [ { "path": "kind" }, "audio" ] }, { "gt": [ { "path": "score" }, 30 ] } ] } ] } },
                    { "name": "label", "value": { "min": [ { "map": [ { "filter": [ { "path": "rows" }, { "not": { "path": "posted" } } ] }, { "path": "score" } ] } ] } }
                  ]
                }
              }
            }
            """);
        var data = Data("""
            {
              "rows": [
                { "kind": "article", "title": "One", "score": 40, "posted": true },
                { "kind": "audio", "title": "Two", "score": 10, "posted": false },
                { "kind": "article", "title": "Three", "score": 25, "posted": true }
              ]
            }
            """);
        var labels = document.Pages["home"].Children;
        var kept = Assert.IsType<JsonArray>(Evaluation.Run(labels[0].ValueFormula!, data, null));
        var shown = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data)));

        Assert.Equal("One", kept[0]?["title"]?.GetValue<string>());
        Assert.Equal("Three", kept[1]?["title"]?.GetValue<string>());
        Assert.Equal("2", Value(shown[1]));
        Assert.Equal("10", Value(shown[2]));
    }

    [Fact]
    public void Render_matches_text()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "text-match",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": { "contains": [ { "path": "title" }, "n" ] } },
                    { "name": "label", "value": { "startsWith": [ { "path": "title" }, "On" ] } },
                    { "name": "label", "value": { "endsWith": [ { "path": "title" }, "ne" ] } },
                    { "name": "label", "value": { "contains": [ { "path": "title" }, "one" ] } },
                    { "name": "label", "value": { "contains": [ { "path": "title" }, "" ] } }
                  ]
                }
              }
            }
            """);

        var shown = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(
            document,
            "home",
            Data("""{ "title": "One" }"""))));
        Assert.Equal("true", Value(shown[0]));
        Assert.Equal("true", Value(shown[1]));
        Assert.Equal("true", Value(shown[2]));
        Assert.Equal("false", Value(shown[3]));
        Assert.Equal("true", Value(shown[4]));
    }

    [Fact]
    public void Render_rejects_text_that_is_not_a_string()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "text-number",
              "pages": { "home": { "name": "label", "value": { "contains": [ { "path": "count" }, "4" ] } } }
            }
            """);

        var error = Assert.Throws<FormatException>(() => Forge.Render(document, "home", Data("""{ "count": 4 }""")));
        Assert.Contains("contains needs text.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_folds_a_constant_text_match()
    {
        var contains = Forge.Parse("""
            {
              "version": "text-fold",
              "pages": { "home": { "name": "label", "value": { "contains": [ "Hello", "ell" ] } } }
            }
            """);
        var starts = Forge.Parse("""
            {
              "version": "text-fold-start",
              "pages": { "home": { "name": "label", "value": { "startsWith": [ "Hello", "He" ] } } }
            }
            """);
        var ends = Assert.Throws<FormatException>(() => Forge.Parse("""
            {
              "version": "text-fold-end",
              "pages": { "home": { "name": "label", "value": { "endsWith": [ "Hello", 1 ] } } }
            }
            """));

        Assert.True(FoldedTrue(contains));
        Assert.True(FoldedTrue(starts));
        Assert.Contains("endsWith needs text.", ends.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_filters_text_with_and_or_and_not()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "text-logic",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": { "filter": [ { "path": "rows" }, { "and": [ { "startsWith": [ { "path": "title" }, "T" ] }, { "contains": [ { "path": "title" }, "h" ] } ] } ] } },
                    { "name": "label", "value": { "filter": [ { "path": "rows" }, { "or": [ { "endsWith": [ { "path": "title" }, "o" ] }, { "startsWith": [ { "path": "title" }, "O" ] } ] } ] } },
                    { "name": "label", "value": { "count": [ { "path": "rows" }, { "not": { "contains": [ { "path": "title" }, "e" ] } } ] } }
                  ]
                }
              }
            }
            """);
        var data = Data("""
            {
              "rows": [
                { "title": "One" },
                { "title": "Two" },
                { "title": "Three" }
              ]
            }
            """);
        var labels = document.Pages["home"].Children;
        var and = Assert.IsType<JsonArray>(Evaluation.Run(labels[0].ValueFormula!, data, null));
        var or = Assert.IsType<JsonArray>(Evaluation.Run(labels[1].ValueFormula!, data, null));
        var shown = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data)));

        Assert.Equal("Three", and[0]?["title"]?.GetValue<string>());
        Assert.Equal("One", or[0]?["title"]?.GetValue<string>());
        Assert.Equal("Two", or[1]?["title"]?.GetValue<string>());
        Assert.Equal("1", Value(shown[2]));
    }

    [Fact]
    public void Render_reads_text_functions()
    {
        Forge.ClearComponents();
        var document = ParseLabel("scalar-text", """
            {
              "name": "vStack",
              "children": [
                { "name": "label", "value": { "toLower": [ { "path": "title" } ] } },
                { "name": "label", "value": { "toUpper": [ { "path": "title" } ] } },
                { "name": "label", "value": { "trim": [ { "path": "title" } ] } },
                { "name": "label", "value": { "length": [ { "path": "title" } ] } },
                { "name": "label", "value": { "substring": [ { "path": "title" }, 2, 5 ] } },
                { "name": "label", "value": { "substring": [ { "path": "title" }, 9, 0 ] } },
                { "name": "label", "value": { "replace": [ { "path": "title" }, "l", "L" ] } },
                { "name": "label", "value": { "replace": [ { "path": "title" }, "l", "" ] } }
              ]
            }
            """);
        var shown = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(
            document,
            "home",
            Data("""{ "title": "  Hello  " }"""))));

        Assert.Equal("  hello  ", Value(shown[0]));
        Assert.Equal("  HELLO  ", Value(shown[1]));
        Assert.Equal("Hello", Value(shown[2]));
        Assert.Equal("9", Value(shown[3]));
        Assert.Equal("Hello", Value(shown[4]));
        Assert.Equal("", Value(shown[5]));
        Assert.Equal("  HeLLo  ", Value(shown[6]));
        Assert.Equal("  Heo  ", Value(shown[7]));
    }

    [Fact]
    public void Render_reads_math_functions()
    {
        Forge.ClearComponents();
        var document = ParseLabel("scalar-math", """
            {
              "name": "vStack",
              "children": [
                { "name": "label", "value": { "abs": [ { "path": "delta" } ] } },
                { "name": "label", "value": { "round": [ { "path": "delta" } ] } },
                { "name": "label", "value": { "round": [ { "path": "half" } ] } },
                { "name": "label", "value": { "round": [ { "path": "tie" } ] } },
                { "name": "label", "value": { "clamp": [ { "path": "score" }, 0, 5 ] } },
                { "name": "label", "value": { "clamp": [ { "path": "score" }, 7, 7 ] } }
              ]
            }
            """);
        var shown = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(
            document,
            "home",
            Data("""{ "delta": -2.5, "half": 1.5, "tie": -1.5, "score": 7 }"""))));

        Assert.Equal("2.5", Value(shown[0]));
        Assert.Equal("-3", Value(shown[1]));
        Assert.Equal("2", Value(shown[2]));
        Assert.Equal("-2", Value(shown[3]));
        Assert.Equal("5", Value(shown[4]));
        Assert.Equal("7", Value(shown[5]));
    }

    [Fact]
    public void Parse_folds_constant_scalar_opcodes()
    {
        Assert.Equal(new Literal(new Text("hello")), Folded(ParseLabel("scalar-fold-lower", """{"name":"label","value":{"toLower":["Hello"]}}""")));
        Assert.Equal(new Literal(new Text("Hello")), Folded(ParseLabel("scalar-fold-trim", """{"name":"label","value":{"trim":["  Hello  "]}}""")));
        Assert.Equal(new Literal(new Number(9)), Folded(ParseLabel("scalar-fold-length", """{"name":"label","value":{"length":["  Hello  "]}}""")));
        Assert.Equal(new Literal(new Text("Hello")), Folded(ParseLabel("scalar-fold-cut", """{"name":"label","value":{"substring":["  Hello  ",2,5]}}""")));
        Assert.Equal(new Literal(new Text("")), Folded(ParseLabel("scalar-fold-empty", """{"name":"label","value":{"substring":["ab",2,0]}}""")));
        Assert.Equal(new Literal(new Text("Heo")), Folded(ParseLabel("scalar-fold-replace", """{"name":"label","value":{"replace":["Hello","l",""]}}""")));
        Assert.Equal(new Literal(new Number(2.5)), Folded(ParseLabel("scalar-fold-abs", """{"name":"label","value":{"abs":[-2.5]}}""")));
        Assert.Equal(new Literal(new Number(-3)), Folded(ParseLabel("scalar-fold-round", """{"name":"label","value":{"round":[-2.5]}}""")));
        Assert.Equal(new Literal(new Number(2)), Folded(ParseLabel("scalar-fold-half", """{"name":"label","value":{"round":[1.5]}}""")));
        Assert.Equal(new Literal(new Number(-2)), Folded(ParseLabel("scalar-fold-tie", """{"name":"label","value":{"round":[-1.5]}}""")));
        Assert.Equal(new Literal(new Number(5)), Folded(ParseLabel("scalar-fold-clamp", """{"name":"label","value":{"clamp":[7,0,5]}}""")));

        var error = Assert.Throws<FormatException>(() => ParseLabel("scalar-fold-bad", """{"name":"label","value":{"toLower":[1]}}"""));
        Assert.Contains("toLower needs text.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_reads_first_last_and_index()
    {
        Forge.ClearComponents();
        var document = ParseLabel("scalar-ends", """
            {
              "name": "vStack",
              "children": [
                { "name": "label", "value": { "first": [ { "path": "amounts" } ] } },
                { "name": "label", "value": { "last": [ { "path": "amounts" } ] } },
                { "name": "label", "value": { "indexOf": [ { "path": "amounts" }, 2 ] } },
                { "name": "label", "value": { "indexOf": [ { "path": "amounts" }, 9 ] } }
              ]
            }
            """);
        var shown = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(
            document,
            "home",
            Data("""{ "amounts": [ 1, 2, 3 ] }"""))));

        Assert.Equal("1", Value(shown[0]));
        Assert.Equal("3", Value(shown[1]));
        Assert.Equal("1", Value(shown[2]));
        Assert.Equal("-1", Value(shown[3]));
    }

    [Fact]
    public void Render_slices_rows_and_copies_them()
    {
        Forge.ClearComponents();
        var document = ParseLabel("scalar-slice", """
            {
              "name": "collectionView",
              "items": { "slice": [ { "path": "rows" }, 1 ] },
              "children": [ { "name": "label", "value": "title" } ]
            }
            """);
        var data = Data("""
            { "rows": [ { "title": "One" }, { "title": "Two" }, { "title": "Three" } ] }
            """);
        var list = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", data));
        Assert.Equal(["Two", "Three"], Titles(list));

        var items = document.Pages["home"].ItemsFormula;
        Assert.NotNull(items);
        var copied = Assert.IsType<JsonArray>(Evaluation.Run(items, data, null));
        data["rows"]![1]!["title"] = "Changed";
        Assert.Equal("Two", copied[0]!["title"]!.GetValue<string>());
        Assert.NotSame(data["rows"]![1], copied[0]);

        var past = ParseLabel("scalar-slice-past", """{"name":"label","value":{"slice":[{"path":"amounts"},10]}}""");
        var emptyFormula = past.Pages["home"].ValueFormula;
        Assert.NotNull(emptyFormula);
        var empty = Assert.IsType<JsonArray>(Evaluation.Run(emptyFormula, Data("""{"amounts":[1,2,3]}"""), null));
        Assert.Empty(empty);

        var hole = ParseLabel("scalar-slice-null", """{"name":"label","value":{"slice":[{"path":"rows"},1]}}""");
        var holeFormula = hole.Pages["home"].ValueFormula;
        Assert.NotNull(holeFormula);
        var kept = Assert.IsType<JsonArray>(Evaluation.Run(
            holeFormula,
            Data("""{"rows":[{"title":"One"},null,{"title":"Three"}]}"""),
            null));
        Assert.Null(kept[0]);
        Assert.Equal("Three", kept[1]!["title"]!.GetValue<string>());
    }

    [Fact]
    public void Render_rejects_a_scalar_operand()
    {
        RejectScalar("scalar-bad-text", """{"toLower":[{"path":"count"}]}""", """{"count":4}""", "toLower needs text.");
        RejectScalar("scalar-bad-range", """{"substring":[{"path":"title"},3]}""", """{"title":"ab"}""", "substring is outside the text.");
        RejectScalar("scalar-bad-part", """{"replace":[{"path":"title"},{"path":"part"},"x"]}""", """{"title":"ab","part":""}""", "replace needs a part.");
        RejectScalar("scalar-bad-clamp", """{"clamp":[{"path":"score"},{"path":"low"},{"path":"high"}]}""", """{"score":1,"low":3,"high":2}""", "clamp needs a range.");
        RejectScalar("scalar-bad-empty", """{"first":[{"path":"amounts"}]}""", """{"amounts":[]}""", "first needs an element.");
        RejectScalar("scalar-bad-array", """{"slice":[{"path":"title"},0]}""", """{"title":"ab"}""", "slice needs an array.");
        RejectScalar("scalar-bad-number", """{"abs":[{"path":"title"}]}""", """{"title":"ab"}""", "abs needs numbers.");
        RejectScalar("scalar-bad-whole", """{"substring":[{"path":"title"},{"path":"start"}]}""", """{"title":"ab","start":1.5}""", "substring needs a whole number.");
        RejectScalar("scalar-bad-slice-count", """{"slice":[{"path":"amounts"},0,{"path":"count"}]}""", """{"amounts":[1],"count":1001}""", "slice accepts at most 1000 elements.");

        var document = ParseLabel("scalar-bad-cap", """{"name":"label","value":{"first":[{"path":"amounts"}]}}""");
        var error = Assert.Throws<FormatException>(() => Forge.Render(document, "home", Amounts(1001)));
        Assert.Contains("first accepts at most 1000 elements.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_stores_path_segments_in_the_opcodes()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "label",
                  "value": { "concat": [ { "path": "author.city" }, ", ", { "path": "author.country" } ] },
                  "when": { "eq": [ { "path": "kind" }, "article" ] }
                }
              }
            }
            """);

        var home = document.Pages["home"];
        var value = home.ValueFormula;
        Assert.NotNull(value);
        Assert.Equal(4, value.Steps.Length);
        Assert.Equal(Opcode.Path, value.Steps[0].Code);
        Assert.Equal("author", value.Paths[value.Steps[0].Arg][0]);
        Assert.Equal("city", value.Paths[value.Steps[0].Arg][1]);
        Assert.Equal(Opcode.Lit, value.Steps[1].Code);
        Assert.True(value.Literals[value.Steps[1].Arg] is Text { Value: ", " });
        Assert.Equal(Opcode.Path, value.Steps[2].Code);
        Assert.Equal("country", value.Paths[value.Steps[2].Arg][1]);
        Assert.Equal(Opcode.Concat, value.Steps[3].Code);
        Assert.Equal(3, value.Steps[3].Arg);

        var when = home.WhenFormula;
        Assert.NotNull(when);
        Assert.Equal(Opcode.Path, when.Steps[0].Code);
        Assert.Equal("kind", when.Paths[when.Steps[0].Arg][0]);
        Assert.Equal(Opcode.Eq, when.Steps[2].Code);
        Assert.Equal("label", home.Name);
    }

    [Fact]
    public void Render_invokes_the_factory_for_the_component_name()
    {
        VisualNode? rendered = null;
        Forge.Component("mark", (_, children) =>
        {
            rendered = new ProbeNode("mark", children.Count);
            return rendered;
        });

        var result = Forge.Render(Home("mark"), "home", Data("{}"));

        Assert.Same(rendered, result);
        var probe = Assert.IsType<ProbeNode>(result);
        Assert.Equal("mark", probe.ComponentName);
        Assert.Equal(0, probe.ChildCount);
    }

    [Fact]
    public void Component_registers_a_label_and_replaces_it()
    {
        var seen = "none";
        Forge.Component("label", (_, _) =>
        {
            seen = "first";
            return new ProbeNode("label", 0);
        });

        Forge.Render(Home("label"), "home", Data("{}"));
        Assert.Equal("first", seen);

        Forge.Component("label", (_, _) =>
        {
            seen = "second";
            return new ProbeNode("label", 0);
        });

        var result = Forge.Render(Home("label"), "home", Data("{}"));
        Assert.Equal("second", seen);
        var probe = Assert.IsType<ProbeNode>(result);
        Assert.Equal("label", probe.ComponentName);
    }

    [Fact]
    public void Render_passes_the_resolved_value_and_the_child_nodes()
    {
        JsonNode? labelValue = null;
        IReadOnlyList<VisualNode>? pageChildren = null;
        Forge.Component("label", (value, _) =>
        {
            labelValue = value;
            return new ProbeNode("label", 0);
        });
        Forge.Component("column", (_, children) =>
        {
            pageChildren = children;
            return new ProbeNode("column", children.Count);
        });

        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "column",
                  "children": [
                    {
                      "name": "label",
                      "value": { "concat": [ { "path": "author.city" }, ", ", { "path": "author.country" } ] }
                    }
                  ]
                }
              }
            }
            """);

        var result = Forge.Render(document, "home", Data("""
            { "author": { "city": "Kigali", "country": "Rwanda" } }
            """));

        Assert.Equal("Kigali, Rwanda", labelValue?.GetValue<string>());
        var child = Assert.Single(pageChildren!);
        Assert.IsType<ProbeNode>(child);
        var page = Assert.IsType<ProbeNode>(result);
        Assert.Equal(1, page.ChildCount);
    }

    [Fact]
    public void Render_skips_a_node_whose_when_is_false()
    {
        var labels = 0;
        var stacks = 0;
        Forge.Component("label", (_, _) =>
        {
            labels++;
            return new ProbeNode("label", 0);
        });
        Forge.Component("vStack", (_, children) =>
        {
            stacks++;
            return new ProbeNode("vStack", children.Count);
        });
        Forge.Component("column", (_, children) => new ProbeNode("column", children.Count));

        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "column",
                  "children": [
                    {
                      "name": "vStack",
                      "when": { "eq": [ { "path": "kind" }, "audio" ] },
                      "children": [ { "name": "label", "value": "title" } ]
                    },
                    {
                      "name": "label",
                      "value": "title",
                      "when": { "eq": [ { "path": "kind" }, "article" ] }
                    }
                  ]
                }
              }
            }
            """);

        var result = Forge.Render(document, "home", Data("""
            { "title": "Morning Prayer", "kind": "article" }
            """));

        Assert.Equal(0, stacks);
        Assert.Equal(1, labels);
        var page = Assert.IsType<ProbeNode>(result);
        Assert.Equal(1, page.ChildCount);
    }

    [Fact]
    public void Render_expands_a_template_with_no_factory()
    {
        var labels = new List<string>();
        VisualNode? card = null;
        Forge.Component("label", (value, _) =>
        {
            labels.Add(value?.GetValue<string>() ?? "");
            return new ProbeNode("label", 0);
        });
        Forge.Component("vStack", (_, children) =>
        {
            card = new ProbeNode("vStack", children.Count);
            return card;
        });
        Forge.Component("column", (_, children) => new ProbeNode("column", children.Count));

        var document = Forge.Parse("""
            {
              "version": "1",
              "components": {
                "prayer-card": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": "title" },
                    { "name": "label", "value": "author.city" }
                  ]
                }
              },
              "pages": {
                "home": {
                  "name": "column",
                  "children": [ { "name": "prayer-card" } ]
                }
              }
            }
            """);

        var result = Forge.Render(document, "home", Data("""
            { "title": "Morning Prayer", "author": { "city": "Kigali" } }
            """));

        Assert.Equal(["Morning Prayer", "Kigali"], labels);
        var stack = Assert.IsType<ProbeNode>(card);
        Assert.Equal(2, stack.ChildCount);
        var page = Assert.IsType<ProbeNode>(result);
        Assert.Equal(1, page.ChildCount);
    }

    [Fact]
    public void Render_does_not_let_a_template_replace_label()
    {
        var seen = "";
        Forge.Component("label", (value, _) =>
        {
            seen = value?.GetValue<string>() ?? "";
            return new ProbeNode("label", 0);
        });
        var document = Forge.Parse("""
            {
              "version": "1",
              "components": {
                "label": {
                  "name": "vStack",
                  "children": [ { "name": "label", "value": "other" } ]
                }
              },
              "pages": {
                "home": { "name": "label", "value": "title" }
              }
            }
            """);

        Forge.Render(document, "home", Data("""{ "title": "Morning Prayer", "other": "nope" }"""));

        Assert.Equal("Morning Prayer", seen);
    }

    [Fact]
    public void Render_rejects_a_template_that_expands_itself()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "components": { "prayer-card": { "name": "prayer-card" } },
              "pages": { "home": { "name": "vStack", "children": [ { "name": "prayer-card" } ] } }
            }
            """);

        var error = Assert.Throws<InvalidOperationException>(() => Forge.Render(document, "home", Data("{}")));

        Assert.Contains("prayer-card", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_repeats_one_child_for_each_item()
    {
        var titles = new List<string>();
        Forge.Component("label", (value, _) =>
        {
            titles.Add(value?.GetValue<string>() ?? "");
            return new ProbeNode("label", 0);
        });
        Forge.Component("collectionView", (_, children) => new ProbeNode("collectionView", children.Count));

        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        var result = Forge.Render(document, "home", Data("""
            {
              "title": "Outside",
              "rows": [
                { "title": "One" },
                { "title": "Two" }
              ]
            }
            """));

        Assert.Equal(["One", "Two"], titles);
        var list = Assert.IsType<ProbeNode>(result);
        Assert.Equal(2, list.ChildCount);
    }

    [Fact]
    public void Render_rejects_items_that_are_not_an_array()
    {
        Forge.Component("label", (_, _) => new ProbeNode("label", 0));
        Forge.Component("collectionView", (_, children) => new ProbeNode("collectionView", children.Count));
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        var error = Assert.Throws<FormatException>(() =>
            Forge.Render(document, "home", Data("""{ "rows": { "title": "One" } }""")));

        Assert.Contains("rows", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_reads_screen_state_and_set_renders_again()
    {
        var values = new List<string>();
        Forge.Component("label", (value, _) =>
        {
            values.Add(Text(value));
            return new ProbeNode("label", 0);
        });
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "expanded": false },
                  "actions": [
                    { "source": "tap", "set": { "expanded": { "not": { "path": "state.expanded" } } } }
                  ],
                  "children": [
                    { "name": "label", "value": "state.expanded" },
                    { "name": "label", "value": "title" }
                  ]
                }
              }
            }
            """);
        var screen = document.Pages["home"];
        Assert.Equal("expanded", Assert.Single(screen.Children[0].ValueFormula!.StateReads));
        Assert.Empty(screen.Children[1].ValueFormula!.StateReads);
        var store = screen.Actions[0].Command is Store set
            ? set
            : throw new InvalidOperationException("Expected a set action.");
        Assert.Equal("expanded", Assert.Single(store.Assignments[0].Formula!.StateReads));

        var state = ScreenState.From(document, "home");
        var data = Data("""{ "title": "One", "expanded": true }""");
        var first = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var again = Assert.IsType<MauiReactor.VStack>(Forge.Apply(document, "home", data, state, screen.Actions[0].Command));
        var laid = Nodes(first);
        var next = Nodes(again);

        Assert.Equal(["false", "One", "true"], values);
        Assert.Same(laid[1], next[1]);
        Assert.True(screen.State?["expanded"] is Flag { Value: false });
    }

    [Fact]
    public void Tap_set_writes_state_and_asks_the_host_to_render()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "ready": "Off" },
                  "children": [
                    { "name": "label", "value": "state.ready" },
                    {
                      "name": "button",
                      "value": "action",
                      "actions": [ { "source": "tap", "set": { "ready": "On" } } ]
                    }
                  ]
                }
              }
            }
            """);
        var data = Data("{}");
        var state = ScreenState.From(document, "home");
        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var laid = Nodes(stack);
        Assert.Equal("Off", Assigned(laid[0], Microsoft.Maui.Controls.Label.TextProperty));
        var host = new Host();
        Mount(laid[1], host);

        Click(laid[1]);

        Assert.Equal("On", Text(state.Read("ready")));
        Assert.True(host.AskedToRender());
        var again = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        Assert.Equal("On", Assigned(Nodes(again)[0], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_keeps_the_row_as_the_scope()
    {
        string? title = null;
        Forge.Component("label", (value, _) =>
        {
            title = value?.GetValue<string>();
            return new ProbeNode("label", 0);
        });
        Forge.Component("collectionView", (_, children) => new ProbeNode("collectionView", children.Count));
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "state": { "title": "From state" },
                  "items": "rows",
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        Forge.Render(document, "home", Data("""{ "rows": [ { "title": "From row" } ] }"""));

        Assert.Equal("From row", title);
    }

    private static string Text(JsonNode? value)
    {
        return value is JsonValue json && json.TryGetValue(out bool flag)
            ? flag ? "true" : "false"
            : value is JsonValue text && text.TryGetValue(out string? word) ? word ?? "" : "";
    }

    [Fact]
    public void Render_builds_the_matching_case_and_uses_the_default()
    {
        var built = new List<string>();
        Forge.Component("article", (value, _) =>
        {
            built.Add("article:" + value?.GetValue<string>());
            return new ProbeNode("article", 0);
        });
        Forge.Component("audio", (value, _) =>
        {
            built.Add("audio:" + value?.GetValue<string>());
            return new ProbeNode("audio", 0);
        });
        Forge.Component("rest", (value, _) =>
        {
            built.Add("rest:" + value?.GetValue<string>());
            return new ProbeNode("rest", 0);
        });
        Forge.Component("collectionView", (_, children) => new ProbeNode("collectionView", children.Count));

        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [
                    {
                      "name": "article",
                      "value": "title",
                      "case": { "eq": [ { "path": "kind" }, "article" ] }
                    },
                    {
                      "name": "audio",
                      "value": "title",
                      "case": { "eq": [ { "path": "kind" }, "audio" ] }
                    },
                    { "name": "rest", "value": "title", "default": true }
                  ]
                }
              }
            }
            """);

        var result = Forge.Render(document, "home", Data("""
            {
              "rows": [
                { "kind": "audio", "title": "Two" },
                { "kind": "article", "title": "One" },
                { "kind": "other", "title": "Three" }
              ]
            }
            """));

        Assert.Equal(["audio:Two", "article:One", "rest:Three"], built);
        var list = Assert.IsType<ProbeNode>(result);
        Assert.Equal(3, list.ChildCount);
    }

    [Fact]
    public void Render_fails_when_a_row_matches_no_case()
    {
        var choice = new Eq(new ReactorForge.Document.Path("kind"), new Literal(new Text("article")));
        var row = new ComponentNode
        {
            Name = "label",
            Value = new ReactorForge.Document.Path("title"),
            ValueFormula = Formula.Lower(new ReactorForge.Document.Path("title")),
            Case = choice,
            CaseFormula = Formula.Lower(choice),
        };
        var document = new ForgeDocument(
            new Dictionary<string, ComponentNode>(StringComparer.Ordinal),
            new Dictionary<string, ComponentNode>(StringComparer.Ordinal)
            {
                ["home"] = new ComponentNode
                {
                    Name = "vStack",
                    Items = new ReactorForge.Document.Path("rows"),
                    Children = [row],
                },
            });

        var error = Assert.Throws<FormatException>(() => Forge.Render(
            document,
            "home",
            Data("""{ "rows": [ { "kind": "audio", "title": "Two" } ] }""")));

        Assert.Equal("rows[0] matched no case.", error.Message);
    }

    [Fact]
    public void Render_fails_when_an_item_is_null()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [
                    {
                      "name": "label",
                      "value": "title",
                      "case": { "eq": [ { "path": "kind" }, "article" ] }
                    },
                    { "name": "label", "value": "title", "default": true }
                  ]
                }
              }
            }
            """);

        var error = Assert.Throws<FormatException>(() => Forge.Render(
            document,
            "home",
            Data("""{ "rows": [ { "kind": "article", "title": "One" }, { "kind": "audio", "title": "Two" }, null ] }""")));

        Assert.Equal("rows[2] is null.", error.Message);
    }

    [Fact]
    public void Parse_rejects_an_unknown_property()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "label",
                  "properties": { "notAProperty": "#FFFFFF" }
                }
              }
            }
            """));

        Assert.Contains(
            "pages.home.properties.notAProperty: Unknown property 'notAProperty' on 'label'.",
            error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_names_the_node_for_an_unknown_property()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label" },
                    { "name": "label" },
                    { "name": "label", "properties": { "fontSizee": 12 } }
                  ]
                }
              }
            }
            """));

        Assert.Contains(
            "pages.home.children[2].properties.fontSizee: Unknown property 'fontSizee' on 'label'.",
            error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_a_property_the_primitive_does_not_have()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "boxView",
                  "properties": { "fontSize": 22 }
                }
              }
            }
            """));

        Assert.Contains("fontSize", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_passes_evaluated_properties_to_a_custom_component()
    {
        Forge.ClearComponents();
        IReadOnlyDictionary<string, JsonNode?>? seen = null;
        var children = 0;
        Forge.Component("badge", (value, nodes, properties) =>
        {
            seen = properties;
            children = nodes.Count;
            Assert.Equal("New", value?.GetValue<string>());
            return new MauiReactor.Label();
        });
        var document = Forge.Parse("""
            {
              "version": "badge-properties",
              "pages": {
                "home": {
                  "name": "badge",
                  "value": "item.tag",
                  "properties": {
                    "featured": true,
                    "count": 2,
                    "note": "Pinned",
                    "caption": { "path": "item.caption" },
                    "margin": { "left": 1, "top": 2, "right": 3, "bottom": 4 }
                  },
                  "children": [ { "name": "label", "value": { "lit": "Morning" } } ]
                }
              }
            }
            """);

        Forge.Render(document, "home", Data("""{ "item": { "tag": "New", "caption": "Hello" } }"""));

        Assert.NotNull(seen);
        Assert.Equal(1, children);
        Assert.True(seen["featured"]?.GetValue<bool>());
        Assert.Equal(2, seen["count"]?.GetValue<double>());
        Assert.Equal("Pinned", seen["note"]?.GetValue<string>());
        Assert.Equal("Hello", seen["caption"]?.GetValue<string>());
        var margin = Assert.IsAssignableFrom<JsonObject>(seen["margin"]);
        Assert.Equal(1, margin["left"]?.GetValue<double>());
        Assert.Equal(2, margin["top"]?.GetValue<double>());
        Assert.Equal(3, margin["right"]?.GetValue<double>());
        Assert.Equal(4, margin["bottom"]?.GetValue<double>());
    }

    [Fact]
    public void Render_passes_a_description_and_a_heading_to_a_custom_component()
    {
        Forge.ClearComponents();
        IReadOnlyDictionary<string, JsonNode?>? seen = null;
        Forge.Component("badge", (_, _, properties) =>
        {
            seen = properties;
            return new MauiReactor.Label();
        });
        var document = Forge.Parse("""
            {
              "version": "badge-semantics",
              "pages": {
                "home": {
                  "name": "badge",
                  "properties": {
                    "semanticDescription": { "path": "hint" },
                    "headingLevel": "level1"
                  }
                }
              }
            }
            """);

        Forge.Render(document, "home", Data("""{ "hint": "Closes this page" }"""));

        Assert.Equal("Closes this page", seen?["semanticDescription"]?.GetValue<string>());
        Assert.Equal("level1", seen?["headingLevel"]?.GetValue<string>());
    }

    [Fact]
    public void Render_passes_an_object_property_to_a_custom_component()
    {
        Forge.ClearComponents();
        IReadOnlyDictionary<string, JsonNode?>? seen = null;
        Forge.Component("badge", (_, _, properties) =>
        {
            seen = properties;
            return new MauiReactor.Label();
        });
        var document = Forge.Parse("""
            {
              "version": "shadow",
              "pages": {
                "home": {
                  "name": "badge",
                  "properties": {
                    "shadow": {
                      "brush": { "path": "item.color" },
                      "offset": { "x": 0, "y": 6 },
                      "radius": 16,
                      "opacity": 0.16
                    }
                  }
                }
              }
            }
            """);

        Forge.Render(document, "home", Data("""{ "item": { "color": "#000000" } }"""));

        var shadow = Assert.IsAssignableFrom<JsonObject>(seen?["shadow"]);
        Assert.Equal("#000000", shadow["brush"]?.GetValue<string>());
        Assert.Equal(16, shadow["radius"]?.GetValue<double>());
        Assert.Equal(0.16, shadow["opacity"]?.GetValue<double>());
        var offset = Assert.IsAssignableFrom<JsonObject>(shadow["offset"]);
        Assert.Equal(0, offset["x"]?.GetValue<double>());
        Assert.Equal(6, offset["y"]?.GetValue<double>());
    }

    [Fact]
    public void Render_asks_the_host_to_render_when_a_custom_property_reads_the_keystroke()
    {
        Forge.ClearComponents();
        var seen = "";
        Forge.Component("badge", (_, _, properties) =>
        {
            seen = properties["caption"]?.GetValue<string>() ?? "";
            return new MauiReactor.Label();
        });
        var document = Forge.Parse("""
            {
              "version": "badge-state",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "badge", "properties": { "caption": { "path": "state.title" } } },
                    { "name": "entry", "id": "title", "value": "draft.title" }
                  ]
                }
              }
            }
            """);
        var data = Data("""{ "draft": { "title": "Hello" } }""");
        var state = ScreenState.From(document, "home");
        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var entry = Assert.IsType<MauiReactor.Entry>(Nodes(stack)[1]);
        Assert.Equal("Hello", seen);
        var host = new Host();
        Mount(entry, host);

        Type(entry, "Next");

        Assert.True(host.AskedToRender());
        Assert.Equal("Next", Text(state.Read("title")));
        Forge.Render(document, "home", data, state);
        Assert.Equal("Next", seen);
    }

    [Fact]
    public void Render_passes_an_empty_property_map_when_a_catalog_name_is_replaced()
    {
        Forge.ClearComponents();
        IReadOnlyDictionary<string, JsonNode?>? seen = null;
        Forge.Component("label", (_, _, properties) =>
        {
            seen = properties;
            return new MauiReactor.Label();
        });
        var document = Forge.Parse("""
            {
              "version": "label-replacement",
              "pages": {
                "home": {
                  "name": "label",
                  "properties": { "fontSize": 22 }
                }
              }
            }
            """);

        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(document, "home", Data("{}")));

        Assert.NotNull(seen);
        Assert.Empty(seen);
        Assert.Equal(22d, Assigned(label, Microsoft.Maui.Controls.Label.FontSizeProperty));
    }

    [Fact]
    public void Render_applies_literal_properties_once()
    {
        Forge.Component("label", (_, _) => new MauiReactor.Label());
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "label",
                  "properties": {
                    "textColor": "#FFFFFF",
                    "fontSize": 22,
                    "padding": { "left": 16, "top": 8, "right": 16, "bottom": 8 },
                    "fontAttributes": "Bold, Italic",
                    "horizontalOptions": "Center"
                  }
                }
              }
            }
            """);

        var style = Style.For(document.Pages["home"]);
        Assert.Empty(style.Formulas);
        Assert.All(style.Slots, slot => Assert.False(slot.Expression));
        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(document, "home", Data("{}")));
        Assert.Equal(Color.FromArgb("#FFFFFF"), Assigned(label, Microsoft.Maui.Controls.Label.TextColorProperty));
        Assert.Equal(22d, Assigned(label, Microsoft.Maui.Controls.Label.FontSizeProperty));
        Assert.Equal(new Microsoft.Maui.Thickness(16, 8, 16, 8), Assigned(label, Microsoft.Maui.Controls.Label.PaddingProperty));
        Assert.Equal(Microsoft.Maui.Controls.FontAttributes.Bold | Microsoft.Maui.Controls.FontAttributes.Italic, Assigned(label, Microsoft.Maui.Controls.Label.FontAttributesProperty));
        Assert.Equal(LayoutOptions.Center, Assigned(label, View.HorizontalOptionsProperty));
        Assert.False(label.HasPropertySet(VisualElement.OpacityProperty));
    }

    [Fact]
    public void Render_evaluates_a_property_expression_per_row_from_the_shared_list()
    {
        var labels = new List<MauiReactor.Label>();
        Forge.Component("label", (_, _) =>
        {
            var label = new MauiReactor.Label();
            labels.Add(label);
            return label;
        });
        Forge.Component("collectionView", (_, children) => new ProbeNode("collectionView", children.Count));
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [
                    {
                      "name": "label",
                      "properties": {
                        "backgroundColor": { "path": "theme.card" },
                        "fontSize": 14
                      }
                    }
                  ]
                }
              }
            }
            """);

        var style = Style.For(document.Pages["home"].Children[0]);
        var slots = style.Slots;
        Assert.Same(style, Style.For(document.Pages["home"].Children[0]));
        var color = Assert.Single(style.Slots, slot => slot.Kind == ValueKind.Color);
        var size = Assert.Single(style.Slots, slot => slot.Kind == ValueKind.Double);
        Assert.True(color.Expression);
        Assert.False(size.Expression);
        Assert.Single(style.Formulas);

        Forge.Render(document, "home", Data("""
            {
              "rows": [
                { "theme": { "card": "#FFFFFF" } },
                { "theme": { "card": "#000000" } }
              ]
            }
            """));

        Assert.Same(style, Style.For(document.Pages["home"].Children[0]));
        Assert.Same(slots, Style.For(document.Pages["home"].Children[0]).Slots);
        Assert.Equal(Color.FromArgb("#FFFFFF"), Assigned(labels[0], VisualElement.BackgroundColorProperty));
        Assert.Equal(Color.FromArgb("#000000"), Assigned(labels[1], VisualElement.BackgroundColorProperty));
        Assert.Equal(14d, Assigned(labels[0], Microsoft.Maui.Controls.Label.FontSizeProperty));
        Assert.Equal(14d, Assigned(labels[1], Microsoft.Maui.Controls.Label.FontSizeProperty));
    }

    [Fact]
    public void Render_resolves_a_token_and_a_replaced_map()
    {
        Tokens.Clear();
        try
        {
            var document = Forge.Parse("""
                {
                  "version": "token-map",
                  "pages": {
                    "home": {
                      "name": "vStack",
                      "children": [
                        {
                          "name": "label",
                          "value": "title",
                          "properties": {
                            "textColor": { "token": "color.ink" },
                            "fontSize": { "token": "type.body" }
                          }
                        },
                        {
                          "name": "boxView",
                          "properties": { "cornerRadius": { "token": "radius.card" } }
                        }
                      ]
                    }
                  }
                }
                """);
            var label = Style.For(document.Pages["home"].Children[0]);
            var box = Style.For(document.Pages["home"].Children[1]);
            Assert.All(label.Slots, slot => Assert.True(slot.Expression));
            Assert.All(box.Slots, slot => Assert.True(slot.Expression));
            Assert.All(label.Formulas, formula => Assert.Contains(formula.Steps, step => step.Code == Opcode.Token));
            Assert.All(box.Formulas, formula => Assert.Contains(formula.Steps, step => step.Code == Opcode.Token));

            new ForgeBuilder().ConfigureTokens(dict => Appearance(dict, "#1C1C1E", "17", "12"));
            var first = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}"))));
            Assert.Equal(Color.FromArgb("#1C1C1E"), Assigned(first[0], Microsoft.Maui.Controls.Label.TextColorProperty));
            Assert.Equal(17d, Assigned(first[0], Microsoft.Maui.Controls.Label.FontSizeProperty));
            Assert.Equal(new CornerRadius(12), Assigned<CornerRadius>(first[1]));

            new ForgeBuilder().ConfigureTokens(dict => Appearance(dict, "#FFFFFF", "22", "4"));
            var second = Nodes(Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}"))));
            Assert.Equal(Color.FromArgb("#FFFFFF"), Assigned(second[0], Microsoft.Maui.Controls.Label.TextColorProperty));
            Assert.Equal(22d, Assigned(second[0], Microsoft.Maui.Controls.Label.FontSizeProperty));
            Assert.Equal(new CornerRadius(4), Assigned<CornerRadius>(second[1]));
        }
        finally
        {
            Tokens.Clear();
        }
    }

    [Fact]
    public void Render_rejects_a_missing_token()
    {
        Tokens.Clear();
        try
        {
            var document = Forge.Parse("""
                {
                  "version": "token-missing",
                  "pages": {
                    "home": {
                      "name": "label",
                      "value": "title",
                      "properties": { "textColor": { "token": "color.missing" } }
                    }
                  }
                }
                """);
            new ForgeBuilder().ConfigureTokens(dict =>
            {
                dict["color.ink"] = "#1C1C1E";
                return dict;
            });

            var error = Assert.Throws<FormatException>(() => Forge.Render(document, "home", Data("{}")));
            Assert.Contains("color.missing", error.Message, StringComparison.Ordinal);
        }
        finally
        {
            Tokens.Clear();
        }
    }

    [Fact]
    public void Parse_folds_a_property_expression_to_a_literal()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "label",
                  "properties": { "fontSize": { "add": [20, 2] } }
                }
              }
            }
            """);

        var style = Style.For(document.Pages["home"]);
        var slot = Assert.Single(style.Slots);
        Assert.Equal(ValueKind.Double, slot.Kind);
        Assert.False(slot.Expression);
        Assert.Empty(style.Formulas);
        Assert.Equal(22d, style.Numbers[slot.Index]);
    }

    [Fact]
    public void Parse_packs_a_uniform_corner_radius()
    {
        Forge.Component("boxView", (_, _) => new MauiReactor.BoxView());
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "boxView",
                  "properties": { "cornerRadius": 12 }
                }
              }
            }
            """);

        var style = Style.For(document.Pages["home"]);
        var slot = Assert.Single(style.Slots);
        Assert.Equal(ValueKind.Radius, slot.Kind);
        Assert.False(slot.Expression);
        Assert.Equal(new CornerRadius(12), style.Radii[slot.Index]);
        var box = Assert.IsType<MauiReactor.BoxView>(Forge.Render(document, "home", Data("{}")));
        Assert.Equal(new CornerRadius(12), Assigned<CornerRadius>(box));
    }

    [Fact]
    public void Parse_packs_a_distinct_corner_radius()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "boxView",
                  "properties": {
                    "cornerRadius": { "topLeft": 8, "topRight": 4, "bottomLeft": 2, "bottomRight": 0 }
                  }
                }
              }
            }
            """);

        var box = Assert.IsType<MauiReactor.BoxView>(Forge.Render(document, "home", Data("{}")));
        Assert.Equal(new CornerRadius(8, 4, 2, 0), Assigned<CornerRadius>(box));
    }

    [Fact]
    public void Render_applies_a_visual_and_an_item_display_binding()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "properties": { "visual": "MatchParent" } },
                    { "name": "picker", "properties": { "itemDisplayBinding": "name" } }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(stack);
        Assert.Same(VisualMarker.MatchParent, Assigned(children[0], VisualElement.VisualProperty));
        var binding = Assert.IsType<Binding>(((MauiReactor.IPicker)children[1]).ItemDisplayBinding);
        Assert.Equal("name", binding.Path);
    }

    [Fact]
    public void Render_places_a_header_footer_empty_view_and_indicator_template()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    {
                      "name": "collectionView",
                      "properties": {
                        "header": { "name": "label", "value": { "lit": "Cities" } },
                        "footer": { "name": "label", "value": { "lit": "End" } },
                        "emptyView": { "name": "label", "value": { "lit": "None" } }
                      }
                    },
                    {
                      "name": "indicatorView",
                      "properties": {
                        "indicatorTemplate": { "name": "boxView" }
                      }
                    }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(stack);
        var list = Assert.IsType<MauiReactor.CollectionView>(children[0]);
        var structured = (IStructuredItemsView)list;
        Assert.Equal("Cities", Assigned(Assert.IsType<MauiReactor.Label>(structured.Header), Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("End", Assigned(Assert.IsType<MauiReactor.Label>(structured.Footer), Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("None", Assigned(Assert.IsType<MauiReactor.Label>(((IItemsView)list).EmptyView), Microsoft.Maui.Controls.Label.TextProperty));
        var indicator = Assert.IsType<MauiReactor.IndicatorView>(children[1]);
        Assert.NotNull(((MauiReactor.IIndicatorView)indicator).IndicatorTemplate);
    }

    [Fact]
    public void Render_maps_layout_primitives_and_applies_the_packed_style()
    {
        Forge.ClearComponents();
        Forge.Component("mark", (_, _) => new ProbeNode("mark", 0));
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "properties": { "spacing": 12, "padding": 8 },
                  "children": [
                    { "name": "mark" },
                    {
                      "name": "hStack",
                      "children": [ { "name": "mark" }, { "name": "mark" } ]
                    },
                    {
                      "name": "grid",
                      "children": [
                        {
                          "name": "vStack",
                          "properties": { "gridRow": 1 },
                          "children": [ { "name": "mark" } ]
                        }
                      ]
                    },
                    {
                      "name": "scrollView",
                      "properties": { "padding": 2 },
                      "children": [ { "name": "mark" } ]
                    }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
        Assert.Equal(12d, Assigned(stack, Microsoft.Maui.Controls.StackBase.SpacingProperty));
        Assert.Equal(new Microsoft.Maui.Thickness(8), Assigned(stack, Microsoft.Maui.Controls.Layout.PaddingProperty));
        var stacked = Nodes(stack);
        Assert.Equal(4, stacked.Length);
        Assert.IsType<ProbeNode>(stacked[0]);
        var row = Assert.IsType<MauiReactor.HStack>(stacked[1]);
        Assert.Equal(2, Nodes(row).Length);
        var grid = Assert.IsType<MauiReactor.Grid>(stacked[2]);
        var cell = Assert.IsType<MauiReactor.VStack>(Assert.Single(Nodes(grid)));
        Assert.Equal(1, Assigned(cell, Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.IsType<ProbeNode>(Assert.Single(Nodes(cell)));
        var scroller = Assert.IsType<MauiReactor.ScrollView>(stacked[3]);
        Assert.Equal(new Microsoft.Maui.Thickness(2), Assigned(scroller, Microsoft.Maui.Controls.Layout.PaddingProperty));
        Assert.IsType<ProbeNode>(Assert.Single(Nodes(scroller)));
    }

    [Fact]
    public void Component_replaces_a_layout_primitive()
    {
        Forge.ClearComponents();
        Forge.Component("vStack", (_, children) => new ProbeNode("vStack", children.Count));
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [ { "name": "vStack" } ]
                }
              }
            }
            """);

        var probe = Assert.IsType<ProbeNode>(Forge.Render(document, "home", Data("{}")));
        Assert.Equal("vStack", probe.ComponentName);
        Assert.Equal(1, probe.ChildCount);
    }

    [Fact]
    public void Render_does_not_let_a_template_replace_a_layout()
    {
        Forge.ClearComponents();
        Forge.Component("mark", (_, _) => new ProbeNode("mark", 0));
        var document = Forge.Parse("""
            {
              "version": "1",
              "components": { "vStack": { "name": "mark" } },
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [ { "name": "mark" } ]
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
        Assert.IsType<ProbeNode>(Assert.Single(Nodes(stack)));
    }

    [Fact]
    public void Render_maps_content_primitives_and_applies_the_packed_style()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": "caption", "properties": { "fontSize": 22 } },
                    { "name": "button", "value": "action" },
                    { "name": "image", "value": "cover" },
                    {
                      "name": "entry",
                      "id": "title",
                      "value": "draft.title",
                      "properties": { "placeholder": "Name" }
                    }
                  ]
                }
              }
            }
            """);
        var data = Data("""{ "caption": "One", "action": "Go", "cover": "cover.png", "draft": { "title": "Hello" } }""");
        var state = ScreenState.From(document, "home");

        var grid = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var children = Nodes(grid);
        var label = Assert.IsType<MauiReactor.Label>(children[0]);
        var button = Assert.IsType<MauiReactor.Button>(children[1]);
        var image = Assert.IsType<MauiReactor.Image>(children[2]);
        var entry = Assert.IsType<MauiReactor.Entry>(children[3]);
        Assert.Equal("One", Assigned(label, Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal(22d, Assigned(label, Microsoft.Maui.Controls.Label.FontSizeProperty));
        Assert.Equal("Go", Assigned(button, Microsoft.Maui.Controls.Button.TextProperty));
        Assert.Equal("cover.png", Assert.IsType<Microsoft.Maui.Controls.FileImageSource>(Assigned(image, Microsoft.Maui.Controls.Image.SourceProperty)).File);
        Assert.Equal("Hello", Assigned(entry, Microsoft.Maui.Controls.InputView.TextProperty));
        Assert.Equal("Name", Assigned(entry, Microsoft.Maui.Controls.InputView.PlaceholderProperty));
        Assert.Equal("Hello", Text(state.Read("title")));
        Assert.Equal("Hello", data["draft"]!["title"]!.GetValue<string>());
    }

    [Fact]
    public void Render_keeps_a_screen_state_value_an_entry_already_holds()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": { "name": "entry", "id": "title", "value": "draft.title" }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        state.Write("title", JsonValue.Create("Kept"));

        var entry = Assert.IsType<MauiReactor.Entry>(Forge.Render(document, "home", Data("""{ "draft": { "title": "Hello" } }"""), state));

        Assert.Equal("Kept", Assigned(entry, Microsoft.Maui.Controls.InputView.TextProperty));
        Assert.Equal("Kept", Text(state.Read("title")));
    }

    [Fact]
    public void Render_leaves_an_entry_without_an_id_out_of_screen_state()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": { "home": { "name": "entry", "value": "caption" } }
            }
            """);
        var state = ScreenState.From(document, "home");

        var entry = Assert.IsType<MauiReactor.Entry>(Forge.Render(document, "home", Data("""{ "caption": "One" }"""), state));

        Assert.Equal("One", Assigned(entry, Microsoft.Maui.Controls.InputView.TextProperty));
        Assert.False(state.Holds("caption"));
        Assert.Null(((IInputView)entry).TextChangedEvent);
    }

    [Fact]
    public void Render_writes_a_keystroke_without_rendering_when_nothing_else_reads_it()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": "caption" },
                    { "name": "entry", "id": "title", "value": "state.title" }
                  ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        var grid = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""{ "caption": "One" }"""), state));
        var laid = Nodes(grid);
        var label = Assert.IsType<MauiReactor.Label>(laid[0]);
        var entry = Assert.IsType<MauiReactor.Entry>(laid[1]);
        var host = new Host();
        Mount(entry, host);

        Type(entry, "Next");

        Assert.False(host.AskedToRender());
        Assert.Equal("Next", Text(state.Read("title")));
        Assert.Same(label, Nodes(grid)[0]);
    }

    [Fact]
    public void Render_asks_the_host_to_render_when_another_node_reads_the_keystroke()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": "state.title" },
                    { "name": "entry", "id": "title", "value": "draft.title" }
                  ]
                }
              }
            }
            """);
        var data = Data("""{ "draft": { "title": "Hello" } }""");
        var state = ScreenState.From(document, "home");
        var grid = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var laid = Nodes(grid);
        var label = Assert.IsType<MauiReactor.Label>(laid[0]);
        var entry = Assert.IsType<MauiReactor.Entry>(laid[1]);
        Assert.Equal("Hello", Assigned(label, Microsoft.Maui.Controls.Label.TextProperty));
        var host = new Host();
        Mount(entry, host);

        Type(entry, "Next");

        Assert.True(host.AskedToRender());
        Assert.Equal("Next", Text(state.Read("title")));
        var again = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var laidAgain = Nodes(again);
        Assert.Equal("Next", Assigned(laidAgain[0], Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Next", Assigned(laidAgain[1], Microsoft.Maui.Controls.InputView.TextProperty));
    }

    [Fact]
    public void Render_asks_the_host_to_render_when_a_template_reads_the_keystroke()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "components": {
                "card": { "name": "label", "value": "state.title" }
              },
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "entry", "id": "title", "value": "draft.title" },
                    { "name": "card" }
                  ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        var grid = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""{ "draft": { "title": "Hello" } }"""), state));
        var laid = Nodes(grid);
        var entry = Assert.IsType<MauiReactor.Entry>(laid[0]);
        var host = new Host();
        Mount(entry, host);

        Type(entry, "Next");

        Assert.True(host.AskedToRender());
        Assert.Equal("Hello", Assigned(laid[1], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_does_not_let_a_template_replace_a_content_primitive()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "components": { "label": { "name": "mark" } },
              "pages": { "home": { "name": "label", "value": "caption" } }
            }
            """);

        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(document, "home", Data("""{ "caption": "One" }""")));

        Assert.Equal("One", Assigned(label, Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Component_replaces_a_content_primitive()
    {
        Forge.ClearComponents();
        Forge.Component("entry", (_, _) => new ProbeNode("entry", 0));
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": { "home": { "name": "entry", "id": "title", "value": "draft.title" } }
            }
            """);
        var state = ScreenState.From(document, "home");

        var probe = Assert.IsType<ProbeNode>(Forge.Render(document, "home", Data("""{ "draft": { "title": "Hello" } }"""), state));

        Assert.Equal("entry", probe.ComponentName);
        Assert.False(state.Holds("title"));
    }

    [Fact]
    public void Render_maps_collection_view_and_repeats_each_row()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "properties": { "remainingItemsThreshold": 4 },
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        var list = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", Data("""
            { "rows": [ { "title": "One" }, { "title": "Two" } ] }
            """)));

        Assert.Equal(4, Assigned(list, Microsoft.Maui.Controls.ItemsView.RemainingItemsThresholdProperty));
        var slots = Slots(list);
        var template = ((MauiReactor.IItemsView)list).ItemTemplate;
        Assert.NotNull(template);
        Assert.Same(slots[0].Visual, template(slots[0]));
        Assert.Equal("One", Assigned(slots[0].Visual, Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Two", Assigned(slots[1].Visual, Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_reuses_a_collection_row_with_the_same_key()
    {
        Forge.ClearComponents();
        var document = ListDocument("collectionView", key: true);
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", Rows("ada", "Ada", "grace", "Grace"), state));
        var source = ((MauiReactor.IItemsView)first).ItemsSource;
        var kept = Slots(first).Single(slot => string.Equals(slot.Key, "ada", StringComparison.Ordinal));
        Assert.Equal("Ada", Assigned(kept.Visual, Microsoft.Maui.Controls.Label.TextProperty));

        var second = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", Rows("noor", "Noor", "ada", "Ada later"), state));
        var again = Slots(second).Single(slot => string.Equals(slot.Key, "ada", StringComparison.Ordinal));

        Assert.Same(source, ((MauiReactor.IItemsView)second).ItemsSource);
        Assert.Same(kept, again);
        var template = ((MauiReactor.IItemsView)second).ItemTemplate;
        Assert.NotNull(template);
        Assert.Equal("Ada later", Assigned(template(kept), Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_reuses_a_carousel_row_with_the_same_key()
    {
        Forge.ClearComponents();
        var document = ListDocument("carouselView", key: true);
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.CarouselView>(Forge.Render(document, "home", Rows("ada", "Ada", "grace", "Grace"), state));
        var kept = Slots(first).Single(slot => string.Equals(slot.Key, "ada", StringComparison.Ordinal));

        var second = Assert.IsType<MauiReactor.CarouselView>(Forge.Render(document, "home", Rows("ada", "Ada later"), state));

        Assert.Same(kept, Slots(second).Single(slot => string.Equals(slot.Key, "ada", StringComparison.Ordinal)));
        Assert.Equal("Ada later", Assigned(kept.Visual, Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_rejects_a_duplicate_collection_key()
    {
        Forge.ClearComponents();
        var document = ListDocument("collectionView", key: true);
        var error = Assert.Throws<FormatException>(() => Forge.Render(document, "home", Rows("ada", "One", "ada", "Two")));

        Assert.Equal("Duplicate key 'ada'.", error.Message);
    }

    [Fact]
    public void Render_rejects_a_collection_key_that_is_not_a_string()
    {
        Forge.ClearComponents();
        var document = ListDocument("collectionView", key: true);
        var number = Assert.Throws<FormatException>(() => Forge.Render(
            document,
            "home",
            Data("""{ "rows": [ { "id": 1, "title": "Ada" } ] }""")));
        var missing = Assert.Throws<FormatException>(() => Forge.Render(
            document,
            "home",
            Data("""{ "rows": [ { "title": "Ada" } ] }""")));

        Assert.Equal("A collection key must be a string.", number.Message);
        Assert.Equal("A collection key must be a string.", missing.Message);
    }

    [Fact]
    public void Render_rebuilds_a_collection_row_when_it_has_no_key()
    {
        Forge.ClearComponents();
        var document = ListDocument("collectionView", key: false);
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", Rows("ada", "Ada"), state));
        var kept = Repeated(first);
        var source = ((MauiReactor.IItemsView)first).ItemsSource;
        var second = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", Rows("ada", "Ada later"), state));
        var again = Repeated(second);

        Assert.Same(source, ((MauiReactor.IItemsView)second).ItemsSource);
        Assert.NotSame(kept[0], again[0]);
        Assert.Equal("Ada later", Assigned(again[0], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_keeps_the_unchanged_row_when_another_row_changes()
    {
        Forge.ClearComponents();
        var document = ListDocument("collectionView", key: false);
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(
            document,
            "home",
            Rows("ada", "Ada", "grace", "Grace"),
            state));
        var kept = Repeated(first);
        var source = ((MauiReactor.IItemsView)first).ItemsSource;

        var second = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(
            document,
            "home",
            Rows("ada", "Ada later", "grace", "Grace"),
            state));
        var again = Repeated(second);

        Assert.Same(source, ((MauiReactor.IItemsView)second).ItemsSource);
        Assert.NotSame(kept[0], again[0]);
        Assert.Same(kept[1], again[1]);
        Assert.Equal("Ada later", Assigned(again[0], Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Grace", Assigned(again[1], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Two_lists_on_the_same_path_do_not_share_rows()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "two-lists",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    {
                      "name": "collectionView",
                      "items": "rows",
                      "children": [ { "name": "label", "value": "title" } ]
                    },
                    {
                      "name": "collectionView",
                      "items": "rows",
                      "children": [ { "name": "label", "value": "title" } ]
                    }
                  ]
                }
              }
            }
            """);
        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""
            { "rows": [ { "title": "One" }, { "title": "Two" } ] }
            """)));
        var lists = Nodes(stack);
        var first = Assert.IsType<MauiReactor.CollectionView>(lists[0]);
        var second = Assert.IsType<MauiReactor.CollectionView>(lists[1]);
        var firstRows = Slots(first);
        var secondRows = Slots(second);

        Assert.NotSame(((MauiReactor.IItemsView)first).ItemsSource, ((MauiReactor.IItemsView)second).ItemsSource);
        Assert.NotSame(firstRows[0], secondRows[0]);
        Assert.NotSame(firstRows[0].Visual, secondRows[0].Visual);
        Assert.Equal(["One", "Two"], Titles(first));
        Assert.Equal(["One", "Two"], Titles(second));
    }

    [Fact]
    public void A_new_version_builds_new_row_visuals()
    {
        Forge.ClearComponents();
        var older = VersionedRows("rows-1");
        var newer = VersionedRows("rows-2");
        var data = Rows("ada", "Ada", "grace", "Grace");
        var state = ScreenState.From(older, "home");
        var first = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(older, "home", data, state));
        var kept = Repeated(first);

        var second = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(newer, "home", data, state));
        var again = Repeated(second);

        Assert.NotSame(kept[0], again[0]);
        Assert.NotSame(kept[1], again[1]);
        Assert.Equal("Ada", Assigned(again[0], Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Grace", Assigned(again[1], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Apply_switches_a_row_whose_case_reads_state()
    {
        Forge.ClearComponents();
        var document = CaseRows();
        var screen = document.Pages["home"];
        var data = Data("""{ "rows": [ { "title": "Ada" } ] }""");
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", data, state));
        var kept = Repeated(first);
        Assert.Equal("Closed", Assigned(kept[0], Microsoft.Maui.Controls.Label.TextProperty));

        var second = Assert.IsType<MauiReactor.CollectionView>(Forge.Apply(
            document,
            "home",
            data,
            state,
            screen.Actions[0].Command));
        var again = Repeated(second);

        Assert.NotSame(kept[0], again[0]);
        Assert.Equal("Open", Assigned(again[0], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void A_row_tap_calls_the_new_navigation_handler()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "row-nav",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [
                    {
                      "name": "label",
                      "value": "title",
                      "actions": [ { "source": "tap", "navigate": { "page": "detail" } } ]
                    }
                  ]
                }
              }
            }
            """);
        var data = Data("""{ "rows": [ { "title": "Ada" } ] }""");
        var state = ScreenState.From(document, "home");
        var which = "";
        var first = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(
            document,
            "home",
            data,
            state,
            null,
            _ => which = "first"));
        var kept = Repeated(first);

        var second = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(
            document,
            "home",
            data,
            state,
            null,
            _ => which = "second",
            null,
            ForgeRenderReason.HandlersChanged,
            null));
        var again = Repeated(second);
        Tap(again[0]);

        Assert.NotSame(kept[0], again[0]);
        Assert.Equal("second", which);
    }

    [Fact]
    public void A_reorder_moves_the_same_row_visuals()
    {
        Forge.ClearComponents();
        var document = ListDocument("collectionView", key: true);
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(
            document,
            "home",
            Rows("ada", "Ada", "grace", "Grace"),
            state));
        var source = Assert.IsType<ObservableCollection<RowCache.Slot>>(((MauiReactor.IItemsView)first).ItemsSource);
        var kept = Slots(first);
        var ada = kept[0].Visual;
        var grace = kept[1].Visual;
        var moves = 0;
        source.CollectionChanged += (_, change) =>
        {
            if (change.Action == NotifyCollectionChangedAction.Move)
            {
                moves++;
            }
        };

        var second = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(
            document,
            "home",
            Rows("grace", "Grace", "ada", "Ada"),
            state));
        var again = Slots(second);

        Assert.Same(source, ((MauiReactor.IItemsView)second).ItemsSource);
        Assert.Same(grace, again[0].Visual);
        Assert.Same(ada, again[1].Visual);
        Assert.True(moves > 0);
    }

    [Fact]
    public void A_default_row_switches_when_its_case_reads_a_changed_literal()
    {
        Forge.ClearComponents();
        var document = CaseRows();
        var data = Data("""{ "rows": [ { "title": "Ada" } ] }""");
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", data, state));
        var kept = Repeated(first);
        Assert.Equal("Closed", Assigned(kept[0], Microsoft.Maui.Controls.Label.TextProperty));
        state.Write("open", JsonValue.Create(true));
        HashSet<string> keys = [with(StringComparer.Ordinal)];
        keys.Add("open");

        var second = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(
            document,
            "home",
            data,
            state,
            null,
            null,
            null,
            ForgeRenderReason.LocalLiteral,
            keys));
        var again = Repeated(second);

        Assert.NotSame(kept[0], again[0]);
        Assert.Equal("Open", Assigned(again[0], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_reuses_an_unchanged_label_when_another_value_changes()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "reuse-labels",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": "title" },
                    { "name": "label", "value": { "lit": "Still" } }
                  ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""{ "title": "One" }"""), state));
        var laid = Nodes(first);

        var second = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""{ "title": "Two" }"""), state));
        var again = Nodes(second);

        Assert.NotSame(first, second);
        Assert.NotSame(laid[0], again[0]);
        Assert.Same(laid[1], again[1]);
        Assert.Equal("Two", Assigned(again[0], Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Still", Assigned(again[1], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void A_set_the_list_does_not_read_keeps_that_list()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "reuse-list",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "note": "Off" },
                  "children": [
                    { "name": "label", "value": "state.note" },
                    {
                      "name": "collectionView",
                      "items": "rows",
                      "children": [ { "name": "label", "value": "title" } ]
                    }
                  ]
                }
              }
            }
            """);
        var data = Data("""{ "rows": [ { "title": "Ada" }, { "title": "Grace" } ] }""");
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var laid = Nodes(first);
        var list = Assert.IsType<MauiReactor.CollectionView>(laid[1]);
        var rows = Repeated(list);
        state.Write("note", JsonValue.Create("On"));
        HashSet<string> keys = [with(StringComparer.Ordinal)];
        keys.Add("note");

        var second = Assert.IsType<MauiReactor.VStack>(Forge.Render(
            document,
            "home",
            data,
            state,
            null,
            null,
            null,
            ForgeRenderReason.LocalLiteral,
            keys));
        var again = Nodes(second);
        var kept = Assert.IsType<MauiReactor.CollectionView>(again[1]);

        Assert.NotSame(first, second);
        Assert.NotSame(laid[0], again[0]);
        Assert.Same(list, kept);
        Assert.Same(rows[0], Repeated(kept)[0]);
        Assert.Same(rows[1], Repeated(kept)[1]);
        Assert.Equal("On", Assigned(again[0], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void A_set_the_items_expression_reads_rebuilds_that_list()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "items-expression",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "query": "article" },
                  "children": [
                    {
                      "name": "collectionView",
                      "items": { "filter": [ { "path": "rows" }, { "eq": [ { "path": "kind" }, { "path": "state.query" } ] } ] },
                      "children": [ { "name": "label", "value": "title" } ]
                    },
                    {
                      "name": "carouselView",
                      "items": { "filter": [ { "path": "rows" }, { "eq": [ { "path": "kind" }, "audio" ] } ] },
                      "children": [ { "name": "label", "value": "title" } ]
                    }
                  ]
                }
              }
            }
            """);
        var data = Data("""{ "rows": [ { "title": "One", "kind": "article" }, { "title": "Two", "kind": "audio" }, { "title": "Three", "kind": "article" } ] }""");
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var laid = Nodes(first);
        var filtered = laid[0];
        var carousel = laid[1];
        var articles = Titles(filtered);
        var audio = Titles(carousel);
        state.Write("query", JsonValue.Create("audio"));
        HashSet<string> keys = [with(StringComparer.Ordinal)];
        keys.Add("query");

        var second = Assert.IsType<MauiReactor.VStack>(Forge.Render(
            document,
            "home",
            data,
            state,
            null,
            null,
            null,
            ForgeRenderReason.LocalLiteral,
            keys));
        var again = Nodes(second);

        Assert.Equal(["One", "Three"], articles);
        Assert.Equal(["Two"], Titles(again[0]));
        Assert.Equal(["Two"], audio);
        Assert.NotSame(filtered, again[0]);
        Assert.Same(carousel, again[1]);
        Assert.Same(Slots(carousel)[0].Visual, Slots(again[1])[0].Visual);
    }

    [Fact]
    public void An_expandable_opens_and_closes_on_a_local_literal()
    {
        Forge.ClearComponents();
        var document = ExpandablePage();
        var data = Data("{}");
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var closed = Nodes(first);
        Assert.Equal("Details", Assigned(closed[0], Microsoft.Maui.Controls.Button.TextProperty));
        Assert.Empty(Nodes(closed[1]));
        Click(closed[0]);
        HashSet<string> keys = [with(StringComparer.Ordinal)];
        keys.Add("open");

        var opened = RenderLocal(document, data, state, keys);
        var shown = Nodes(opened);
        Assert.Equal("The body", Assigned(Assert.Single(Nodes(shown[1])), Microsoft.Maui.Controls.Label.TextProperty));
        Assert.NotSame(closed[1], shown[1]);

        Click(shown[0]);
        var again = Nodes(RenderLocal(document, data, state, keys));

        Assert.Empty(Nodes(again[1]));
        Assert.NotSame(shown[1], again[1]);
    }

    private static ForgeDocument ExpandablePage() => Forge.Parse("""
        {
          "version": "114-expandable",
          "pages": {
            "home": {
              "name": "vStack",
              "state": { "open": false },
              "properties": { "spacing": 8 },
              "children": [
                {
                  "name": "button",
                  "value": { "lit": "Details" },
                  "actions": [ { "source": "tap", "set": { "open": { "not": { "path": "state.open" } } } } ]
                },
                {
                  "name": "state",
                  "value": "state.open",
                  "children": [
                    {
                      "name": "label",
                      "value": { "lit": "The body" },
                      "case": { "eq": [ { "path": "state.open" }, true ] }
                    }
                  ]
                }
              ]
            }
          }
        }
        """);

    private static MauiReactor.VStack RenderLocal(
        ForgeDocument document,
        JsonNode data,
        ScreenState state,
        IReadOnlySet<string> keys) =>
        Assert.IsType<MauiReactor.VStack>(Forge.Render(
            document,
            "home",
            data,
            state,
            null,
            null,
            null,
            ForgeRenderReason.LocalLiteral,
            keys));

    [Fact]
    public void Render_fails_when_an_items_expression_is_not_an_array()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "items-object",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": { "if": [ { "lit": true }, { "path": "meta" }, { "path": "meta" } ] },
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        var error = Assert.Throws<FormatException>(() => Forge.Render(
            document,
            "home",
            Data("""{ "meta": { "title": "One" } }""")));

        Assert.Equal("'items' is not an array.", error.Message);
    }

    [Fact]
    public void Render_fails_when_an_items_expression_yields_null()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "items-null",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": { "map": [ { "path": "rows" }, { "path": "missing" } ] },
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        var error = Assert.Throws<FormatException>(() => Forge.Render(
            document,
            "home",
            Data("""{ "rows": [ { "title": "One" } ] }""")));

        Assert.Equal("items[0] is null.", error.Message);
    }

    [Fact]
    public void Render_draws_no_rows_when_the_items_expression_is_empty()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "items-empty",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": {
                    "filter": [
                      { "path": "rows" },
                      { "eq": [ { "path": "kind" }, "none" ] }
                    ]
                  },
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);
        var list = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(
            document,
            "home",
            Data("""{ "rows": [ { "title": "One", "kind": "article" } ] }""")));
        var items = ((IItemsView)list).ItemsSource;

        Assert.NotNull(items);
        Assert.Empty(items);
    }

    [Fact]
    public void Render_keeps_the_same_visuals_when_the_data_is_unchanged()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "reuse-same-data",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": "title" },
                    { "name": "label", "value": { "lit": "Still" } }
                  ]
                }
              }
            }
            """);
        var data = Data("""{ "title": "One" }""");
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var laid = Nodes(first);

        var second = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var again = Nodes(second);

        Assert.Same(first, second);
        Assert.Same(laid[0], again[0]);
        Assert.Same(laid[1], again[1]);
        Assert.Equal("One", Assigned(again[0], Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Still", Assigned(again[1], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_keeps_the_same_rows_when_the_list_data_is_unchanged()
    {
        Forge.ClearComponents();
        var document = ListDocument("collectionView", key: false);
        var data = Rows("ada", "Ada", "grace", "Grace");
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", data, state));
        var kept = Repeated(first);
        var source = ((MauiReactor.IItemsView)first).ItemsSource;

        var second = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", data, state));
        var again = Repeated(second);

        Assert.Same(first, second);
        Assert.Same(source, ((MauiReactor.IItemsView)second).ItemsSource);
        Assert.Same(kept[0], again[0]);
        Assert.Same(kept[1], again[1]);
        Assert.Equal("Ada", Assigned(again[0], Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Grace", Assigned(again[1], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_builds_a_new_tree_when_the_version_changes()
    {
        Forge.ClearComponents();
        var opened = Versioned("reuse-version-a");
        var replaced = Versioned("reuse-version-b");
        var data = Data("""{ "title": "One" }""");
        var state = ScreenState.From(opened, "home");
        var first = Assert.IsType<MauiReactor.Label>(Forge.Render(opened, "home", data, state));

        var second = Assert.IsType<MauiReactor.Label>(Forge.Render(replaced, "home", data, state));

        Assert.NotSame(first, second);
        Assert.Equal("One", Assigned(second, Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_does_not_let_a_template_replace_collection_view()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "components": { "collectionView": { "name": "mark" } },
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        var list = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", Data("""
            { "rows": [ { "title": "One" } ] }
            """)));

        Assert.Equal("One", Assigned(Assert.Single(Repeated(list)), Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Component_replaces_collection_view()
    {
        Forge.ClearComponents();
        Forge.Component("collectionView", (_, children) => new ProbeNode("collectionView", children.Count));
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        var probe = Assert.IsType<ProbeNode>(Forge.Render(document, "home", Data("""
            { "rows": [ { "title": "One" }, { "title": "Two" } ] }
            """)));

        Assert.Equal("collectionView", probe.ComponentName);
        Assert.Equal(2, probe.ChildCount);
    }

    [Fact]
    public void Tap_opens_a_screen_for_the_current_row()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "components": {
                "card": {
                  "name": "vStack",
                  "actions": [ { "source": "tap", "navigate": { "page": "detail" } } ],
                  "children": [ { "name": "label", "value": "title" } ]
                }
              },
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [ { "name": "card" } ]
                }
              }
            }
            """);
        var data = Data("""{ "rows": [ { "title": "One" }, { "title": "Two" } ] }""");
        var state = ScreenState.From(document, "home");
        string? screen = null;
        JsonNode? item = null;
        ScreenState? seen = null;
        var list = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", data, state, onNavigation: tap =>
        {
            var shown = PageOf(tap);
            screen = shown.Page;
            item = shown.Row;
            seen = shown.State;
        }));
        Tap(Repeated(list)[1]);

        Assert.Equal("detail", screen);
        Assert.Equal("Two", item?["title"]?.GetValue<string>());
        Assert.NotSame(data, item);
        Assert.Same(state, seen);
    }

    [Fact]
    public void Tap_opens_a_screen_when_the_source_is_omitted()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "label",
                  "value": "title",
                  "actions": [ { "navigate": { "page": "detail" } } ]
                }
              }
            }
            """);
        var data = Data("""{ "title": "One" }""");
        var state = ScreenState.From(document, "home");
        JsonNode? item = null;
        Tap(Assert.IsType<MauiReactor.Label>(Forge.Render(document, "home", data, state, onNavigation: tap =>
        {
            item = PageOf(tap).Row;
        })));

        Assert.Same(data, item);
    }

    [Fact]
    public void Tap_on_a_button_opens_the_screen()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "button",
                  "value": "action",
                  "actions": [ { "source": "tap", "navigate": { "page": "player" } } ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        string? screen = null;
        Click(Assert.IsType<MauiReactor.Button>(Forge.Render(document, "home", Data("""{ "action": "Open" }"""), state, onNavigation: tap =>
        {
            screen = PageOf(tap).Page;
        })));

        Assert.Equal("player", screen);
    }

    [Fact]
    public void Tap_and_submit_on_one_button_both_run()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "button",
                  "value": "action",
                  "actions": [
                    { "source": "tap", "navigate": { "page": "player" } },
                    { "source": "submit", "form": "draft" }
                  ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        string? screen = null;
        string? form = null;
        Forge.Submit((name, _, _, _) => form = name);
        Click(Assert.IsType<MauiReactor.Button>(Forge.Render(document, "home", Data("""{ "action": "Open" }"""), state, onNavigation: tap =>
        {
            screen = PageOf(tap).Page;
        })));

        Assert.Equal("player", screen);
        Assert.Equal("draft", form);
    }

    [Fact]
    public void Tap_on_a_template_reference_opens_the_screen()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "components": { "card": { "name": "label", "value": "title" } },
              "pages": {
                "home": {
                  "name": "card",
                  "actions": [ { "source": "tap", "navigate": { "page": "detail" } } ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        string? screen = null;
        Tap(Assert.IsType<MauiReactor.Label>(Forge.Render(document, "home", Data("""{ "title": "One" }"""), state, onNavigation: tap =>
        {
            screen = PageOf(tap).Page;
        })));

        Assert.Equal("detail", screen);
    }

    [Fact]
    public void Tap_goes_back_with_the_current_row()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [
                    { "name": "label", "value": "title", "actions": [ { "action": "back" } ] }
                  ]
                }
              }
            }
            """);
        var data = Data("""{ "rows": [ { "title": "One" }, { "title": "Two" } ] }""");
        var state = ScreenState.From(document, "home");
        JsonNode? item = null;
        ScreenState? seen = null;
        var list = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", data, state, onNavigation: tap =>
        {
            var back = BackOf(tap);
            item = back.Row;
            seen = back.State;
        }));
        Tap(Repeated(list)[0]);

        Assert.Equal("One", item?["title"]?.GetValue<string>());
        Assert.Same(state, seen);
    }

    [Fact]
    public void Tap_throws_when_no_navigator_is_registered()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "label",
                  "actions": [ { "source": "tap", "navigate": { "page": "detail" } } ]
                }
              }
            }
            """);

        var label = Forge.Render(document, "home", Data("""{ "title": "One" }"""));

        var error = Assert.Throws<InvalidOperationException>(() => Tap(label!));
        Assert.Contains("navigator", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Tap_throws_when_no_back_handler_is_registered()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "label",
                  "actions": [ { "source": "tap", "action": "back" } ]
                }
              }
            }
            """);

        var label = Forge.Render(document, "home", Data("""{ "title": "One" }"""));

        var error = Assert.Throws<InvalidOperationException>(() => Tap(label!));
        Assert.Contains("navigator", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Tap_loads_the_address_read_from_the_row()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "43-row",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [
                    {
                      "name": "label",
                      "value": "title",
                      "actions": [ { "action": "navigate", "url": { "path": "href" } } ]
                    }
                  ]
                }
              }
            }
            """);
        var data = Data("""
            { "rows": [ { "title": "One", "href": "detail" }, { "title": "Two", "href": "http://localhost/other" } ] }
            """);
        string? address = null;
        JsonNode? item = null;
        var openedScreen = false;
        var list = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(
            document,
            "home",
            data,
            documentUrl: "http://localhost/forge",
            onNavigation: tap =>
            {
                if (tap is ShowPage)
                {
                    openedScreen = true;
                    return;
                }

                var opened = AddressOf(tap);
                address = opened.Url;
                item = opened.Row;
            }));
        Tap(Repeated(list)[0]);
        Assert.Equal("http://localhost/detail", address);
        Assert.Equal("One", item?["title"]?.GetValue<string>());

        Tap(Repeated(list)[1]);

        Assert.False(openedScreen);
        Assert.Equal("http://localhost/other", address);
        Assert.Equal("Two", item?["title"]?.GetValue<string>());
        Assert.NotSame(data, item);
    }

    [Fact]
    public void Tap_uses_a_string_url_as_the_address()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "43-address",
              "pages": {
                "home": {
                  "name": "label",
                  "actions": [ { "action": "navigate", "url": "https://example.com/page" } ]
                }
              }
            }
            """);
        string? address = null;

        Tap(Forge.Render(
            document,
            "home",
            Data("""{ "title": "One" }"""),
            documentUrl: "http://localhost/forge",
            onNavigation: tap => address = AddressOf(tap).Url)!);

        Assert.Equal("https://example.com/page", address);
    }

    [Fact]
    public void Tap_passes_a_sheet_presentation_for_a_screen()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "51-sheet",
              "pages": {
                "home": {
                  "name": "label",
                  "actions": [ { "navigate": { "page": "detail", "presentation": "sheet" } } ]
                }
              }
            }
            """);
        ReactorForge.Presentation? presentation = null;

        Tap(Forge.Render(document, "home", Data("{}"), onNavigation: tap => presentation = PageOf(tap).Presentation)!);

        Assert.Equal(ReactorForge.Presentation.Sheet, presentation);
    }

    [Fact]
    public void Tap_passes_a_push_presentation_for_a_url()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "51-push",
              "pages": {
                "home": {
                  "name": "label",
                  "actions": [ { "action": "navigate", "url": "https://example.com/page", "presentation": "push" } ]
                }
              }
            }
            """);
        ReactorForge.Presentation? presentation = null;

        Tap(Forge.Render(
            document,
            "home",
            Data("{}"),
            documentUrl: "http://localhost/forge",
            onNavigation: tap => presentation = AddressOf(tap).Presentation)!);

        Assert.Equal(ReactorForge.Presentation.Push, presentation);
    }

    [Fact]
    public void Tap_throws_when_no_url_handler_is_registered()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "43-missing",
              "pages": {
                "home": {
                  "name": "label",
                  "actions": [ { "action": "navigate", "url": "https://example.com/page" } ]
                }
              }
            }
            """);

        var label = Forge.Render(document, "home", Data("""{ "title": "One" }"""));

        var error = Assert.Throws<InvalidOperationException>(() => Tap(label!));
        Assert.Contains("navigator", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Tap_rejects_a_relative_url_without_a_document()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "43-relative",
              "pages": {
                "home": {
                  "name": "label",
                  "actions": [ { "action": "navigate", "url": "detail" } ]
                }
              }
            }
            """);
        var label = Forge.Render(document, "home", Data("""{ "title": "One" }"""), onNavigation: _ => { });

        var error = Assert.Throws<FormatException>(() => Tap(label!));
        Assert.Contains("relative", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Tap_rejects_a_url_that_is_not_a_string()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "43-number",
              "pages": {
                "home": {
                  "name": "label",
                  "actions": [ { "action": "navigate", "url": { "path": "href" } } ]
                }
              }
            }
            """);
        var label = Forge.Render(
            document,
            "home",
            Data("""{ "href": 1 }"""),
            documentUrl: "http://localhost/forge",
            onNavigation: _ => { });

        var error = Assert.Throws<FormatException>(() => Tap(label!));
        Assert.Contains("string", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_reports_a_popup_and_leaves_a_submit_untapped()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "actions": [ { "source": "tap", "popup": "confirm" } ] },
                    { "name": "button", "actions": [ { "source": "submit", "form": "draft" } ] }
                  ]
                }
              }
            }
            """);
        ShowPopup? popup = null;
        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(
            document,
            "home",
            Data("""{ "title": "One" }"""),
            onIntent: intent => popup = intent is ShowPopup shown ? shown : null));

        Tap(Nodes(stack)[0]);
        Assert.Equal("confirm", popup?.Name);
        Assert.Equal("One", popup?.Row?["title"]?.GetValue<string>());
        Assert.Null(((MauiReactor.IView)Nodes(stack)[1]).GestureRecognizers);
    }

    [Fact]
    public void Render_throws_when_a_popup_has_no_handler()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "label",
                  "actions": [ { "source": "tap", "popup": "confirm" } ]
                }
              }
            }
            """);
        var label = Forge.Render(document, "home", Data("""{ "title": "One" }"""));

        var error = Assert.Throws<InvalidOperationException>(() => Tap(label!));
        Assert.Contains("intent handler", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Tap_sends_a_named_intent_and_does_not_navigate()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "84-intent",
              "pages": {
                "home": {
                  "name": "button",
                  "state": { "copied": false },
                  "actions": [ { "action": "intent", "intent": { "name": "share", "value": { "path": "url" } } } ]
                }
              }
            }
            """);
        var data = Data("""{ "url": "https://example.com/one", "title": "One" }""");
        var state = ScreenState.From(document, "home");
        NamedIntent? sent = null;
        var navigated = false;
        var button = Assert.IsType<MauiReactor.Button>(Forge.Render(
            document,
            "home",
            data,
            state,
            onNavigation: _ => navigated = true,
            onIntent: intent => sent = intent is NamedIntent named ? named : null));

        Click(button);

        Assert.False(navigated);
        Assert.Equal("share", sent?.Name);
        Assert.Equal("https://example.com/one", sent?.Value?.GetValue<string>());
        Assert.Same(data, sent?.Row);
        Assert.Same(state, sent?.State);
    }

    [Fact]
    public void Tap_throws_when_a_named_intent_has_no_handler()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "84-intent-missing",
              "pages": {
                "home": {
                  "name": "button",
                  "actions": [ { "action": "intent", "intent": { "name": "share" } } ]
                }
              }
            }
            """);
        var button = Assert.IsType<MauiReactor.Button>(Forge.Render(document, "home", Data("""{ "title": "One" }""")));

        var error = Assert.Throws<InvalidOperationException>(() => Click(button));
        Assert.Contains("intent handler", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Submit_sends_the_named_fields_from_screen_state()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "entry", "id": "title", "value": "draft.title" },
                    { "name": "entry", "id": "body", "value": "draft.body" },
                    { "name": "entry", "id": "note", "value": "draft.note", "when": { "eq": [1, 0] } },
                    {
                      "name": "button",
                      "actions": [ { "source": "submit", "form": "draft", "fields": ["title", "body"] } ]
                    }
                  ]
                }
              }
            }
            """);
        var data = Data("""{ "draft": { "title": "One", "body": "Two", "note": "Three" } }""");
        var state = ScreenState.From(document, "home");
        string? form = null;
        IReadOnlyDictionary<string, JsonNode?>? fields = null;
        JsonNode? item = null;
        ScreenState? seen = null;
        Forge.Submit((name, snapshot, row, bag) =>
        {
            form = name;
            fields = snapshot;
            item = row;
            seen = bag;
        });

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        Type(Assert.IsType<MauiReactor.Entry>(Nodes(stack)[0]), "Next");
        Click(Nodes(stack)[2]);

        Assert.Equal("draft", form);
        Assert.Equal("Next", fields?["title"]?.GetValue<string>());
        Assert.Equal("Two", fields?["body"]?.GetValue<string>());
        Assert.False(fields?.ContainsKey("note"));
        Assert.Same(data, item);
        Assert.Same(state, seen);
    }

    [Fact]
    public void Submit_sends_every_input_id_when_fields_are_omitted()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "components": {
                "caption": { "name": "entry", "id": "title", "value": "draft.title" }
              },
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "caption" },
                    { "name": "entry", "id": "body", "value": "draft.body" },
                    { "name": "label", "id": "mark", "value": "draft.title" },
                    { "name": "entry", "id": "note", "value": "draft.note", "when": { "eq": [1, 0] } },
                    { "name": "button", "actions": [ { "source": "submit", "form": "draft" } ] }
                  ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        IReadOnlyDictionary<string, JsonNode?>? fields = null;
        Forge.Submit((_, snapshot, _, _) => fields = snapshot);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""
            { "draft": { "title": "One", "body": "Two", "note": "Three" } }
            """), state));
        Click(Nodes(stack)[^1]);

        Assert.Equal("One", fields?["title"]?.GetValue<string>());
        Assert.Equal("Two", fields?["body"]?.GetValue<string>());
        Assert.False(fields?.ContainsKey("mark"));
        Assert.False(fields?.ContainsKey("note"));
        Assert.Equal(2, fields?.Count);
    }

    [Fact]
    public void Submit_includes_a_field_a_toggle_reveals()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "reveal-field",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "open": false },
                  "children": [
                    {
                      "name": "button",
                      "value": { "lit": "Open" },
                      "actions": [ { "source": "tap", "toggle": "open" } ]
                    },
                    {
                      "name": "entry",
                      "id": "note",
                      "value": { "lit": "Ada" },
                      "when": { "path": "state.open" }
                    },
                    { "name": "button", "actions": [ { "source": "submit", "form": "draft" } ] }
                  ]
                }
              }
            }
            """);
        var data = Data("{}");
        var state = ScreenState.From(document, "home");
        IReadOnlyDictionary<string, JsonNode?>? fields = null;
        Forge.Submit((_, snapshot, _, _) => fields = snapshot);
        HashSet<string> keys = [with(StringComparer.Ordinal)];
        keys.Add("open");

        var closed = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        Click(Nodes(closed)[^1]);
        Assert.NotNull(fields);
        Assert.False(fields.ContainsKey("note"));

        Click(Nodes(closed)[0]);
        var opened = RenderLocal(document, data, state, keys);
        var shown = Nodes(opened);
        var entry = Assert.IsType<MauiReactor.Entry>(shown[1]);
        Assert.Equal("Ada", Assigned(entry, Microsoft.Maui.Controls.Entry.TextProperty));
        Click(shown[^1]);
        Assert.Equal("Ada", fields["note"]?.GetValue<string>());

        Type(entry, "Bea");
        var again = Nodes(RenderLocal(document, data, state, keys));
        Click(again[^1]);
        Assert.Equal("Bea", fields["note"]?.GetValue<string>());
        Assert.Equal("Bea", Assigned(Assert.IsType<MauiReactor.Entry>(again[1]), Microsoft.Maui.Controls.Entry.TextProperty));
    }

    [Fact]
    public void Submit_sends_an_empty_snapshot_when_fields_is_empty()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "entry", "id": "title", "value": "draft.title" },
                    { "name": "button", "actions": [ { "source": "submit", "form": "draft", "fields": [] } ] }
                  ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        IReadOnlyDictionary<string, JsonNode?>? fields = null;
        Forge.Submit((_, snapshot, _, _) => fields = snapshot);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""
            { "draft": { "title": "One" } }
            """), state));
        Click(Nodes(stack)[1]);

        Assert.Empty(fields!);
    }

    [Fact]
    public void Submit_sends_the_current_row()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "entry", "id": "title", "value": "draft.title" },
                    {
                      "name": "collectionView",
                      "items": "rows",
                      "children": [
                        { "name": "button", "actions": [ { "source": "submit", "form": "draft", "fields": ["title"] } ] }
                      ]
                    }
                  ]
                }
              }
            }
            """);
        var data = Data("""
            { "draft": { "title": "One" }, "rows": [ { "title": "One" }, { "title": "Two" } ] }
            """);
        var state = ScreenState.From(document, "home");
        JsonNode? item = null;
        Forge.Submit((_, _, row, _) => item = row);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", data, state));
        var list = Assert.IsType<MauiReactor.CollectionView>(Nodes(stack)[1]);
        Click(Repeated(list)[1]);

        Assert.Equal("Two", item?["title"]?.GetValue<string>());
        Assert.NotSame(data, item);
    }

    [Fact]
    public void Completed_on_an_entry_submits_the_form()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "entry",
                  "id": "title",
                  "value": "draft.title",
                  "actions": [ { "source": "submit", "form": "draft", "fields": ["title"] } ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        string? form = null;
        IReadOnlyDictionary<string, JsonNode?>? fields = null;
        Forge.Submit((name, snapshot, _, _) =>
        {
            form = name;
            fields = snapshot;
        });

        var entry = Assert.IsType<MauiReactor.Entry>(Forge.Render(document, "home", Data("""
            { "draft": { "title": "One" } }
            """), state));
        Type(entry, "Next");
        Complete(entry);

        Assert.Equal("draft", form);
        Assert.Equal("Next", fields?["title"]?.GetValue<string>());
    }

    [Fact]
    public void Submit_throws_when_no_handler_is_registered()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "button",
                  "actions": [ { "source": "submit", "form": "draft" } ]
                }
              }
            }
            """);

        var button = Forge.Render(document, "home", Data("""{ "title": "One" }"""));

        var error = Assert.Throws<InvalidOperationException>(() => Click(button!));
        Assert.Contains("submit handler", error.Message, StringComparison.Ordinal);
    }

    private static ForgeDocument Home(string name) => Forge.Parse($$"""
        { "version": "1", "pages": { "home": { "name": "{{name}}" } } }
        """);

    private static T InEnglish<T>(Func<T> work)
    {
        var culture = (CultureInfo)CultureInfo.GetCultureInfo("en-US").Clone();
        culture.NumberFormat.NumberDecimalDigits = 2;
        culture.NumberFormat.PercentDecimalDigits = 2;
        culture.NumberFormat.CurrencyDecimalDigits = 2;
        var previous = CultureInfo.CurrentCulture;
        var ui = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        try
        {
            return work();
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
            CultureInfo.CurrentUICulture = ui;
        }
    }

    private static ForgeDocument ParseLabel(string version, string body) =>
        Forge.Parse("{\"version\":\"" + version + "\",\"pages\":{\"home\":" + body + "}}");

    private static Literal Folded(ForgeDocument document)
    {
        var formula = document.Pages["home"].ValueFormula;
        Assert.NotNull(formula);
        var step = Assert.Single(formula.Steps);
        Assert.Equal(Opcode.Lit, step.Code);
        return formula.Literals[step.Arg];
    }

    private static void RejectScalar(string version, string value, string data, string message)
    {
        var error = Assert.Throws<FormatException>(() => Forge.Render(
            ParseLabel(version, "{\"name\":\"label\",\"value\":" + value + "}"),
            "home",
            Data(data)));
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    private static JsonObject Amounts(int count)
    {
        var amounts = new JsonArray();
        for (var index = 0; index < count; index++)
        {
            amounts.Add(1);
        }

        return new JsonObject { ["amounts"] = amounts };
    }

    private static bool FoldedTrue(ForgeDocument document)
    {
        var formula = document.Pages["home"].ValueFormula;
        Assert.NotNull(formula);
        var step = Assert.Single(formula.Steps);
        Assert.Equal(Opcode.Lit, step.Code);
        return formula.Literals[step.Arg] is Flag { Value: true };
    }

    private static string Value(VisualNode label) =>
        Assert.IsType<string>(Assigned(label, Microsoft.Maui.Controls.Label.TextProperty));

    private static string Spaces(string text)
    {
        var chars = text.ToCharArray();
        for (var index = 0; index < chars.Length; index++)
        {
            if (char.IsWhiteSpace(chars[index]))
            {
                chars[index] = ' ';
            }
        }

        return new string(chars);
    }

    private static JsonNode Data(string json) =>
        JsonNode.Parse(json) ?? throw new InvalidOperationException("Expected a JSON document.");

    private static Dictionary<string, string> Appearance(Dictionary<string, string> tokens, string ink, string body, string radius)
    {
        tokens["color.ink"] = ink;
        tokens["type.body"] = body;
        tokens["radius.card"] = radius;
        return tokens;
    }

    private static object? Assigned(VisualNode node, BindableProperty property)
    {
        var bag = Bag(node);
        return bag.Contains(property) ? bag[property] : null;
    }

    private static T Assigned<T>(VisualNode node)
    {
        foreach (var value in Bag(node).Values)
        {
            if (value is T typed)
            {
                return typed;
            }
        }

        throw new InvalidOperationException($"No {typeof(T).Name} was written onto the component.");
    }

    private static ShowPage PageOf(ForgeNavigation tap) =>
        tap is ShowPage shown ? shown : throw new InvalidOperationException("Expected a page.");

    private static OpenUrl AddressOf(ForgeNavigation tap) =>
        tap is OpenUrl opened ? opened : throw new InvalidOperationException("Expected a url.");

    private static GoBack BackOf(ForgeNavigation tap) =>
        tap is GoBack returned ? returned : throw new InvalidOperationException("Expected a return.");

    private static ForgeDocument Versioned(string version)
    {
        return Forge.Parse($$"""
            {
              "version": "{{version}}",
              "pages": {
                "home": { "name": "label", "value": "title" }
              }
            }
            """);
    }

    private static ForgeDocument VersionedRows(string version) => Forge.Parse($$"""
        {
          "version": "{{version}}",
          "pages": {
            "home": {
              "name": "collectionView",
              "items": "rows",
              "key": { "path": "id" },
              "children": [ { "name": "label", "value": "title" } ]
            }
          }
        }
        """);

    private static ForgeDocument CaseRows() => Forge.Parse("""
        {
          "version": "case-rows",
          "pages": {
            "home": {
              "name": "collectionView",
              "items": "rows",
              "state": { "open": false },
              "actions": [ { "source": "tap", "set": { "open": true } } ],
              "children": [
                { "name": "label", "value": { "lit": "Open" }, "case": { "path": "state.open" } },
                { "name": "label", "value": { "lit": "Closed" }, "default": true }
              ]
            }
          }
        }
        """);

    private static ForgeDocument ListDocument(string name, bool key)
    {
        var identity = key ? "\"key\": { \"path\": \"id\" }," : "";
        return Forge.Parse($$"""
            {
              "version": "1",
              "pages": {
                "home": {
                  "name": "{{name}}",
                  "id": "rows",
                  "items": "rows",
                  {{identity}}
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);
    }

    private static JsonNode Rows(string id, string title) => Rows(id, title, null, null);

    private static JsonNode Rows(string id, string title, string? other, string? otherTitle)
    {
        var second = other is null
            ? ""
            : $", {{ \"id\": \"{other}\", \"title\": \"{otherTitle}\" }}";
        return Data($$"""{ "rows": [ { "id": "{{id}}", "title": "{{title}}" }{{second}} ] }""");
    }

    private static RowCache.Slot[] Slots(VisualNode list)
    {
        var items = ((MauiReactor.IItemsView)list).ItemsSource;
        Assert.NotNull(items);
        return [.. items.Cast<RowCache.Slot>()];
    }

    private static string[] Titles(VisualNode list)
    {
        var items = ((MauiReactor.IItemsView)list).ItemsSource;
        Assert.NotNull(items);
        var titles = new List<string>();
        foreach (var item in items)
        {
            var visual = item is RowCache.Slot slot ? slot.Visual : (VisualNode)item;
            titles.Add(Assert.IsType<string>(Assigned(
                Assert.IsType<MauiReactor.Label>(visual),
                Microsoft.Maui.Controls.Label.TextProperty)));
        }

        return [.. titles];
    }

    private static VisualNode[] Repeated(MauiReactor.CollectionView list)
    {
        var items = ((MauiReactor.IItemsView)list).ItemsSource;
        Assert.NotNull(items);
        return [.. items.Cast<object>().Select(item => item is RowCache.Slot slot ? slot.Visual : (VisualNode)item)];
    }

    private static VisualNode[] Nodes(VisualNode node)
    {
        var value = ChildField(node.GetType())?.GetValue(node);
        return value is System.Collections.IEnumerable items
            ? [.. items.Cast<VisualNode>()]
            : throw new InvalidOperationException("MauiReactor did not keep the child list.");
    }

    private static FieldInfo? ChildField(Type? type)
    {
        while (type is not null)
        {
            var field = type.GetField("_internalChildren", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field is not null)
            {
                return field;
            }

            type = type.BaseType;
        }

        return null;
    }

    private static void Mount(VisualNode node, Component host)
    {
        var field = typeof(VisualNode).GetField("_containerComponent", BindingFlags.Instance | BindingFlags.NonPublic);
        field?.SetValue(node, host);
    }

    private static void Tap(VisualNode node)
    {
        var recognizers = ((MauiReactor.IView)node).GestureRecognizers;
        var tap = Assert.IsType<MauiReactor.TapGestureRecognizer>(Assert.Single(recognizers!));
        var command = ((ITapGestureRecognizer)tap).TappedEvent;
        Assert.NotNull(command);
        command.Execute(null, new Microsoft.Maui.Controls.TappedEventArgs(null));
    }

    private static void Click(VisualNode node)
    {
        var command = ((MauiReactor.IButton)node).ClickedEvent;
        Assert.NotNull(command);
        command.Execute(null, EventArgs.Empty);
    }

    private static void Complete(MauiReactor.Entry entry)
    {
        var command = ((MauiReactor.IEntry)entry).CompletedEvent;
        Assert.NotNull(command);
        command.Execute(null, EventArgs.Empty);
    }

    private static void Type(MauiReactor.Entry entry, string text)
    {
        var command = ((IInputView)entry).TextChangedEvent;
        Assert.NotNull(command);
        command.Execute(null, new Microsoft.Maui.Controls.TextChangedEventArgs(string.Empty, text));
    }

    private static IDictionary Bag(VisualNode node)
    {
        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) as IDictionary
            ?? throw new InvalidOperationException("MauiReactor did not keep the property bag.");
    }

    private sealed class ProbeNode(string componentName, int childCount) : VisualNode
    {
        public string ComponentName { get; } = componentName;

        public int ChildCount { get; } = childCount;
    }

    private sealed class Host : Component<object>
    {
        public override VisualNode Render() => new ProbeNode("host", 0);

        public bool AskedToRender() => _invalidated;
    }
}
