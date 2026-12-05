using System.Text.Json;

namespace ReactorForge.Tests;

public sealed class ForgeTests
{
    [Fact]
    public void Parse_reads_a_document()
    {
        var document = Forge.Parse("""
            {
              "version": "2026-12-04.1",
              "screens": { "home": { "name": "page" } }
            }
            """);

        Assert.Equal("2026-12-04.1", document.Version);
        Assert.Empty(document.Components);
        Assert.Equal("page", document.Screens["home"].Name);
    }

    [Fact]
    public void Parse_rejects_a_document_without_a_version()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""{"screens":{}}"""));

        Assert.Contains("version", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_an_unnamed_document_entry()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""
            { "version": "1", "screens": { "home": {} } }
            """));

        Assert.Contains("named", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_a_document_that_is_not_an_object()
    {
        var error = Assert.Throws<JsonException>(() => Forge.Parse("[]"));

        Assert.Contains("JSON object", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_splits_a_key_path_into_segments()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "screens": {
                "home": {
                  "name": "collectionView",
                  "items": "prayers",
                  "children": [ { "name": "label", "value": "author.city" } ]
                }
              }
            }
            """);

        var home = document.Screens["home"];
        Assert.Equal("prayers", home.Items?.Key);
        Assert.Equal("prayers", home.Items?.Segments[0]);
        Assert.Equal(1, home.Items?.Segments.Length);
        var label = Assert.Single(home.Children);
        if (label.Value is not ReactorForge.DSL.Path value)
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
    public void Parse_folds_a_constant_concat_to_a_literal()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "screens": {
                "home": {
                  "name": "label",
                  "value": { "concat": ["Hello", " ", "there"] },
                  "when": { "eq": [1, 1] }
                }
              }
            }
            """);

        var home = document.Screens["home"];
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
    public void Parse_stores_path_segments_in_the_opcodes()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "screens": {
                "home": {
                  "name": "label",
                  "value": { "concat": [ { "path": "author.city" }, ", ", { "path": "author.country" } ] },
                  "when": { "eq": [ { "path": "kind" }, "article" ] }
                }
              }
            }
            """);

        var home = document.Screens["home"];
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
        Forge.Component("page", (component, children) =>
        {
            rendered = new ProbeNode(component.Name, children.Count);
            return rendered;
        });

        var result = Forge.Render(ForgeDsl.Page());

        Assert.Same(rendered, result);
        var probe = Assert.IsType<ProbeNode>(result);
        Assert.Equal("page", probe.ComponentName);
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

        Forge.Render(ForgeDsl.Label("title"));
        Assert.Equal("first", seen);

        Forge.Component("label", (_, _) =>
        {
            seen = "second";
            return new ProbeNode("label", 0);
        });

        var result = Forge.Render(ForgeDsl.Label("title"));
        Assert.Equal("second", seen);
        var probe = Assert.IsType<ProbeNode>(result);
        Assert.Equal("label", probe.ComponentName);
    }

    private sealed class ProbeNode(string componentName, int childCount) : VisualNode
    {
        public string ComponentName { get; } = componentName;

        public int ChildCount { get; } = childCount;
    }
}
