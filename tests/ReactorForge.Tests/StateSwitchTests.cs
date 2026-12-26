using System.Collections;
using System.Reflection;
using System.Text.Json.Nodes;

namespace ReactorForge.Tests;

public sealed class StateSwitchTests
{
    public StateSwitchTests()
    {
        Forge.ClearComponents();
        Forge.ClearDocuments();
    }

    [Fact]
    public void Render_switches_a_page_value()
    {
        var document = Forge.Parse("""
            {
              "version": "state-page",
              "pages": {
                "home": {
                  "name": "state",
                  "value": "status",
                  "children": [
                    { "name": "label", "value": "title", "case": { "eq": [ { "path": "status" }, "ready" ] } },
                    { "name": "label", "value": { "lit": "Loading" }, "case": { "eq": [ { "path": "status" }, "loading" ] } },
                    { "name": "label", "value": { "lit": "Other" }, "default": true }
                  ]
                }
              }
            }
            """);

        var page = document.Pages["home"];
        Assert.Equal("vStack", page.Name);
        Assert.Null(page.Value);
        Assert.Equal(3, page.Children.Count);
        Assert.True(page.Children[0].When is Eq);
        Assert.True(page.Children[1].When is Eq);
        Assert.True(page.Children[2].When is Negate negate && negate.Operand is Any);
        Assert.All(page.Children, child => Assert.Null(child.Case));
        Assert.DoesNotContain(page.Children, child => child.Default);

        Assert.Equal("Hello", Caption(document, """{ "status": "ready", "title": "Hello" }"""));
        Assert.Equal("Loading", Caption(document, """{ "status": "loading", "title": "Hello" }"""));
        Assert.Equal("Other", Caption(document, """{ "status": "missing", "title": "Hello" }"""));
    }

    [Fact]
    public void Render_shows_nothing_when_a_switch_has_no_default()
    {
        var document = Forge.Parse("""
            {
              "version": "state-open",
              "pages": {
                "home": {
                  "name": "state",
                  "value": "score",
                  "children": [
                    { "name": "label", "value": { "lit": "Low" }, "case": { "eq": [ { "path": "score" }, 1 ] } },
                    { "name": "label", "value": { "lit": "Mid" }, "case": { "eq": [ { "path": "score" }, 2 ] } }
                  ]
                }
              }
            }
            """);

        var page = document.Pages["home"];
        Assert.True(page.Children[0].When is Eq);
        Assert.Equal("Low", Caption(document, """{ "score": 1 }"""));
        Assert.Equal("Mid", Caption(document, """{ "score": 2 }"""));
        var missed = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""{ "score": 9 }""")));
        Assert.Empty(Nodes(missed));
    }

    [Fact]
    public void Render_switches_a_row_and_the_page_bag()
    {
        var rows = Forge.Parse("""
            {
              "version": "state-rows",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [
                    {
                      "name": "state",
                      "value": "kind",
                      "children": [
                        { "name": "label", "value": "title", "case": { "eq": [ { "path": "kind" }, "article" ] } },
                        { "name": "label", "value": { "lit": "Audio" }, "case": { "eq": [ { "path": "kind" }, "audio" ] } },
                        { "name": "label", "value": { "lit": "Other" }, "default": true }
                      ]
                    }
                  ]
                }
              }
            }
            """);
        var list = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(rows, "home", Data("""
            { "rows": [
              { "title": "One", "kind": "article" },
              { "title": "Two", "kind": "audio" },
              { "title": "Three", "kind": "other" }
            ] }
            """)));
        Assert.Equal(["One", "Audio", "Other"], RowTexts(list));

        var bag = Forge.Parse("""
            {
              "version": "state-bag",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "mode": "one" },
                  "children": [
                    {
                      "name": "state",
                      "value": "state.mode",
                      "children": [
                        { "name": "label", "value": { "lit": "One" }, "case": { "eq": [ { "path": "state.mode" }, "one" ] } },
                        { "name": "label", "value": { "lit": "Two" }, "case": { "eq": [ { "path": "state.mode" }, "two" ] } }
                      ]
                    }
                  ]
                }
              }
            }
            """);
        var branch = bag.Pages["home"].Children[0].Children[0];
        Assert.Equal("mode", Assert.Single(branch.WhenFormula!.StateReads));
        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(bag, "home", Data("{}"), ScreenState.From(bag, "home")));
        var shown = Assert.Single(Nodes(Assert.Single(Nodes(stack))));
        Assert.Equal("One", Text(shown));
    }

    [Fact]
    public void Parse_keeps_a_template_named_state()
    {
        var document = Forge.Parse("""
            {
              "version": "state-kept",
              "components": {
                "state": { "name": "label", "value": { "lit": "Kept" } }
              },
              "pages": { "home": { "name": "state" } }
            }
            """);

        Assert.Equal("state", document.Pages["home"].Name);
        var shown = Forge.Render(document, "home", Data("{}"));
        Assert.NotNull(shown);
        Assert.Equal("Kept", Text(shown));
    }

    [Fact]
    public void Parse_rejects_a_repeated_state_case()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""
            {
              "version": "state-repeat",
              "pages": {
                "home": {
                  "name": "state",
                  "value": "status",
                  "children": [
                    { "name": "label", "value": { "lit": "A" }, "case": { "eq": [ { "path": "status" }, "ready" ] } },
                    { "name": "label", "value": { "lit": "B" }, "case": { "eq": [ { "path": "status" }, "ready" ] } }
                  ]
                }
              }
            }
            """));
        Assert.Equal("pages.home.children[1]: State 'status' repeats a case.", error.Message);
    }

    private static string Caption(ForgeDocument document, string json)
    {
        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data(json)));
        return Text(Assert.Single(Nodes(stack)));
    }

    private static string[] RowTexts(VisualNode list)
    {
        var items = ((MauiReactor.IItemsView)list).ItemsSource;
        Assert.NotNull(items);
        var titles = new List<string>();
        foreach (var item in items)
        {
            var visual = item is RowCache.Slot slot ? slot.Visual : (VisualNode)item;
            var label = Assert.Single(Nodes(Assert.IsType<MauiReactor.VStack>(visual)));
            titles.Add(Text(label));
        }

        return [.. titles];
    }

    private static string Text(VisualNode label) =>
        Assert.IsType<string>(Assigned(Assert.IsType<MauiReactor.Label>(label), Microsoft.Maui.Controls.Label.TextProperty));

    private static object? Assigned(VisualNode node, BindableProperty property)
    {
        var bag = Bag(node);
        return bag.Contains(property) ? bag[property] : null;
    }

    private static IDictionary Bag(VisualNode node)
    {
        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) as IDictionary
            ?? throw new InvalidOperationException("MauiReactor did not keep the property bag.");
    }

    private static VisualNode[] Nodes(VisualNode node)
    {
        var value = ChildField(node.GetType())?.GetValue(node);
        return value is IEnumerable items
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

    private static JsonNode Data(string json) =>
        JsonNode.Parse(json) ?? throw new InvalidOperationException("Expected a JSON document.");
}
