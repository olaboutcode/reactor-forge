using System.Collections;
using System.Reflection;
using MotionRecipe = Reactor.Motion.Motion;

// The document cache is process-wide.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace ReactorForge.Motion.Tests;

public sealed class MotionTests
{
    static MotionTests() => ForgeMotion.Install();

    [Fact]
    public void Render_plays_a_recipe_on_the_named_child()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-child",
              "pages": {
                "show": {
                  "name": "vStack",
                  "motions": [
                    {
                      "target": "title",
                      "steps": [
                        { "fadeIn": true },
                        { "withDuration": 280 },
                        { "withDelay": 80 }
                      ]
                    }
                  ],
                  "children": [
                    { "name": "label", "id": "title", "value": "title" },
                    { "name": "label", "id": "note", "value": "note" }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<VStack>(Forge.Render(document, "show", Data("""{ "title": "One", "note": "Two" }""")));
        var children = Nodes(stack);
        var recipe = Bound(children[0]);
        Assert.Equal(280u, recipe.Duration);
        Assert.Equal(80u, recipe.Delay);
        var title = Assert.IsType<MauiReactor.Label>(Nodes(children[0])[0]);
        Assert.Equal("One", Assigned(title, Microsoft.Maui.Controls.Label.TextProperty));
        Assert.IsType<MauiReactor.Label>(children[1]);
    }

    [Fact]
    public void Render_satisfies_a_parent_target_when_the_child_is_reused()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-reused-child",
              "pages": {
                "show": {
                  "name": "vStack",
                  "motions": [
                    {
                      "target": "title",
                      "steps": [
                        { "fadeIn": true },
                        { "withDuration": 280 }
                      ]
                    }
                  ],
                  "children": [
                    { "name": "label", "id": "title", "value": { "lit": "Title" } },
                    { "name": "label", "id": "note", "value": "note" }
                  ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "show");
        var first = Assert.IsType<VStack>(Forge.Render(document, "show", Data("""{ "note": "One" }"""), state));
        var title = Nodes(first)[0];
        var recipe = Bound(title);
        Assert.Equal(280u, recipe.Duration);
        Assert.IsType<MauiReactor.Label>(Assert.Single(Nodes(title)));

        var second = Assert.IsType<VStack>(Forge.Render(document, "show", Data("""{ "note": "Two" }"""), state));
        var again = Nodes(second);

        Assert.NotSame(first, second);
        Assert.Same(title, again[0]);
        Assert.Same(recipe, Bound(again[0]));
        Assert.IsType<MauiReactor.Label>(Assert.Single(Nodes(again[0])));
        Assert.Equal("Title", Assigned(Assert.IsType<MauiReactor.Label>(Assert.Single(Nodes(again[0]))), Microsoft.Maui.Controls.Label.TextProperty));
        Assert.NotSame(Nodes(first)[1], again[1]);
        Assert.Equal("Two", Assigned(Assert.IsType<MauiReactor.Label>(again[1]), Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_plays_a_recipe_on_the_carrying_node()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-self",
              "pages": {
                "show": {
                  "name": "label",
                  "value": "title",
                  "motions": [
                    { "steps": [ { "fadeIn": true }, { "withDuration": 280 } ] }
                  ]
                }
              }
            }
            """);

        var bound = Forge.Render(document, "show", Data("""{ "title": "One" }"""));
        Assert.NotNull(bound);
        Assert.Equal(280u, Bound(bound).Duration);
        Assert.Equal("One", Assigned(Assert.IsType<MauiReactor.Label>(Nodes(bound)[0]), Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_plays_a_recipe_on_a_template_child()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-template",
              "components": {
                "card": {
                  "name": "vStack",
                  "children": [ { "name": "label", "id": "title", "value": "title" } ]
                }
              },
              "pages": {
                "show": {
                  "name": "card",
                  "motions": [
                    { "target": "title", "steps": [ { "fadeIn": true }, { "withDuration": 280 } ] }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<VStack>(Forge.Render(document, "show", Data("""{ "title": "One" }""")));
        var child = Assert.Single(Nodes(stack));
        Assert.Equal("MotionElement", child.GetType().Name);
        Assert.Equal(280u, Bound(child).Duration);
    }

    [Fact]
    public void Render_keeps_the_recipe_delay_on_each_row()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-rows",
              "pages": {
                "show": {
                  "name": "collectionView",
                  "items": "rows",
                  "children": [
                    {
                      "name": "label",
                      "value": "title",
                      "motions": [
                        {
                          "steps": [
                            { "fadeIn": true },
                            { "withDuration": 280 },
                            { "withDelay": 10 },
                            { "stagger": { "step": 40 } }
                          ]
                        }
                      ]
                    }
                  ]
                }
              }
            }
            """);

        var list = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "show", Data("""
            { "rows": [ { "title": "One" }, { "title": "Two" } ] }
            """)));
        var rows = Repeated(list);
        Assert.Equal(10u, Bound(rows[0]).Delay);
        Assert.Equal(10u, Bound(rows[1]).Delay);
    }

    [Fact]
    public void Render_builds_then_as_one_recipe()
    {
        var expected = MotionRecipe.Define(motion => motion
            .FadeIn()
            .WithDuration(280)
            .Then(MotionRecipe.Define(next => next.Scale(1, 1.12).WithDuration(200)), id: "pulse"));
        var document = Forge.Parse("""
            {
              "version": "motion-then",
              "pages": {
                "show": {
                  "name": "label",
                  "value": "title",
                  "motions": [
                    {
                      "steps": [
                        { "fadeIn": true },
                        { "withDuration": 280 },
                        {
                          "then": {
                            "id": "pulse",
                            "steps": [
                              { "scale": { "from": 1, "to": 1.12 } },
                              { "withDuration": 200 }
                            ]
                          }
                        }
                      ]
                    }
                  ]
                }
              }
            }
            """);

        var recipe = Bound(Forge.Render(document, "show", Data("""{ "title": "One" }"""))!);
        Assert.Equal(expected.Duration, recipe.Duration);
        Assert.Equal(expected.Delay, recipe.Delay);
    }

    [Fact]
    public void Render_uses_the_named_easing()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-easing",
              "pages": {
                "show": {
                  "name": "label",
                  "motions": [
                    { "steps": [ { "fadeIn": true }, { "withEasing": "cubicIn" } ] }
                  ]
                }
              }
            }
            """);

        var recipe = Bound(Forge.Render(document, "show", Data("""{ "title": "One" }"""))!);
        Assert.Equal(Microsoft.Maui.Easing.CubicIn, recipe.Easing);
    }

    [Fact]
    public void Render_rejects_a_missing_child()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-missing-child",
              "pages": {
                "show": {
                  "name": "vStack",
                  "motions": [
                    { "target": "title", "steps": [ { "fadeIn": true } ] }
                  ],
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        var error = Assert.Throws<InvalidOperationException>(() => Forge.Render(document, "show", Data("""{ "title": "One" }""")));
        Assert.Contains("title", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_builds_a_timeline()
    {
        var expected = MotionRecipe.Timeline(duration: 280, easing: Microsoft.Maui.Easing.CubicOut, delay: 300)
            .Add(MotionRecipe.Define(motion => motion.FadeIn().SlideIn(Reactor.Motion.SlideFrom.Left, 48)), id: "intro")
            .Then(MotionRecipe.Define(motion => motion.Scale(1, 1.12).WithDuration(200)), "pulse");
        var document = Forge.Parse("""
            {
              "version": "motion-timeline",
              "pages": {
                "show": {
                  "name": "label",
                  "value": "title",
                  "motions": [
                    {
                      "timeline": { "duration": 280, "easing": "cubicOut", "delay": 300 },
                      "steps": [
                        {
                          "add": {
                            "id": "intro",
                            "steps": [
                              { "fadeIn": true },
                              { "slideIn": { "from": "left", "distance": 48 } }
                            ]
                          }
                        },
                        {
                          "then": {
                            "id": "pulse",
                            "steps": [
                              { "scale": { "from": 1, "to": 1.12 } },
                              { "withDuration": 200 }
                            ]
                          }
                        }
                      ]
                    }
                  ]
                }
              }
            }
            """);

        var recipe = Bound(Forge.Render(document, "show", Data("""{ "title": "One" }"""))!);
        Assert.Equal(expected.Duration, recipe.Duration);
        Assert.Equal(expected.Delay, recipe.Delay);
        Assert.Equal(expected.Easing, recipe.Easing);
    }

    [Fact]
    public void Render_builds_a_timeline_from_its_first_beat()
    {
        var expected = MotionRecipe.Timeline(motion => motion.FadeIn().SlideIn(Reactor.Motion.SlideFrom.Left, 48), "intro")
            .Then(motion => motion.Scale(1, 1.12).WithDuration(200), "pulse")
            .WithDuration(280)
            .WithEasing(Microsoft.Maui.Easing.CubicOut);
        var document = Forge.Parse("""
            {
              "version": "motion-timeline-beat",
              "pages": {
                "show": {
                  "name": "label",
                  "value": "title",
                  "motions": [
                    {
                      "timeline": {
                        "id": "intro",
                        "steps": [
                          { "fadeIn": true },
                          { "slideIn": { "from": "left", "distance": 48 } }
                        ]
                      },
                      "steps": [
                        {
                          "then": {
                            "id": "pulse",
                            "steps": [
                              { "scale": { "from": 1, "to": 1.12 } },
                              { "withDuration": 200 }
                            ]
                          }
                        },
                        { "withDuration": 280 },
                        { "withEasing": "cubicOut" }
                      ]
                    }
                  ]
                }
              }
            }
            """);

        var recipe = Bound(Forge.Render(document, "show", Data("""{ "title": "One" }"""))!);
        Assert.Equal(expected.Duration, recipe.Duration);
        Assert.Equal(expected.Delay, recipe.Delay);
        Assert.Equal(expected.Easing, recipe.Easing);
    }

    [Fact]
    public void Render_builds_path_color_size_and_pose()
    {
        var expected = MotionRecipe.Define(motion => motion
            .Path("M20,50 C20,-50 180,150 180,50", 0, 1, true)
            .BackgroundColor(Microsoft.Maui.Graphics.Colors.Red, Microsoft.Maui.Graphics.Colors.Lime)
            .WithColorSpace(Reactor.Motion.ColorSpace.Rgb)
            .Width(40, 120)
            .CornerRadius(8)
            .WithPose()
            .WithDuration(900));
        var document = Forge.Parse("""
            {
              "version": "motion-path",
              "pages": {
                "show": {
                  "name": "label",
                  "value": "title",
                  "motions": [
                    {
                      "steps": [
                        { "path": { "data": "M20,50 C20,-50 180,150 180,50", "orient": true } },
                        { "backgroundColor": { "from": "Red", "to": "Lime" } },
                        { "withColorSpace": "rgb" },
                        { "width": { "from": 40, "to": 120 } },
                        { "cornerRadius": 8 },
                        { "withPose": true },
                        { "withDuration": 900 }
                      ]
                    }
                  ]
                }
              }
            }
            """);

        var recipe = Bound(Forge.Render(document, "show", Data("""{ "title": "One" }"""))!);
        Assert.Equal(expected.Duration, recipe.Duration);
        Assert.Equal(Tracks(expected), Tracks(recipe));
        Assert.Equal(Reactor.Motion.ColorSpace.Rgb, Hidden<Reactor.Motion.ColorSpace>(recipe, "ColorSpace"));
        Assert.True(Hidden<bool>(recipe, "Pose"));
    }

    [Fact]
    public void Render_builds_a_spring()
    {
        var expected = MotionRecipe.Timeline(spring: Reactor.Motion.Spring.Gentle, springVelocity: 2)
            .Add(MotionRecipe.Define(motion => motion.TranslateX(0, 80).Scale(1, 1.12)));
        var document = Forge.Parse("""
            {
              "version": "motion-spring",
              "pages": {
                "show": {
                  "name": "label",
                  "value": "title",
                  "motions": [
                    {
                      "timeline": { "spring": "gentle", "springVelocity": 2 },
                      "steps": [
                        {
                          "add": {
                            "steps": [
                              { "translateX": { "from": 0, "to": 80 } },
                              { "scale": { "from": 1, "to": 1.12 } }
                            ]
                          }
                        }
                      ]
                    }
                  ]
                }
              }
            }
            """);

        var recipe = Bound(Forge.Render(document, "show", Data("""{ "title": "One" }"""))!);
        Assert.Equal(expected.Duration, recipe.Duration);
        Assert.Equal(Reactor.Motion.Spring.Gentle, Hidden<Reactor.Motion.Spring>(recipe, "Spring"));
        Assert.Equal(Tracks(expected), Tracks(recipe));
    }

    [Fact]
    public void Render_builds_keyframes()
    {
        var expected = MotionRecipe.Define(motion => motion
            .Opacity(frames => frames.At(0, 0).At(0.35, 1).At(1, 1))
            .Scale(frames => frames.At(0, 0.8).At(0.6, 1.08, Microsoft.Maui.Easing.CubicOut).At(1, 1))
            .Keyframes(
                (0.00, state => state.Scale(1)),
                (0.40, state => state.Scale(1.14)),
                (1.00, state => state.Opacity(1).Scale(1)))
            .WithDuration(280));
        var document = Forge.Parse("""
            {
              "version": "motion-frames",
              "pages": {
                "show": {
                  "name": "label",
                  "value": "title",
                  "motions": [
                    {
                      "steps": [
                        {
                          "opacity": [
                            { "at": 0, "value": 0 },
                            { "at": 0.35, "value": 1 },
                            { "at": 1, "value": 1 }
                          ]
                        },
                        {
                          "scale": [
                            { "at": 0, "value": 0.8 },
                            { "at": 0.6, "value": 1.08, "easing": "cubicOut" },
                            { "at": 1, "value": 1 }
                          ]
                        },
                        {
                          "keyframes": [
                            { "at": 0, "steps": [ { "scale": 1 } ] },
                            { "at": 0.4, "steps": [ { "scale": 1.14 } ] },
                            { "at": 1, "steps": [ { "opacity": 1 }, { "scale": 1 } ] }
                          ]
                        },
                        { "withDuration": 280 }
                      ]
                    }
                  ]
                }
              }
            }
            """);

        var recipe = Bound(Forge.Render(document, "show", Data("""{ "title": "One" }"""))!);
        Assert.Equal(expected.Duration, recipe.Duration);
        Assert.Equal(Tracks(expected), Tracks(recipe));
    }

    [Fact]
    public void A_button_calls_the_player_before_the_view_loads()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-player",
              "pages": {
                "show": {
                  "name": "vStack",
                  "children": [
                    {
                      "name": "label",
                      "value": "title",
                      "motions": [
                        { "id": "intro", "steps": [ { "fadeIn": true }, { "withDuration": 280 } ] }
                      ]
                    },
                    { "name": "button", "value": "Play", "player": { "forward": "intro" } }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<VStack>(Forge.Render(document, "show", Data("""{ "title": "One" }""")));
        var children = Nodes(stack);
        Assert.Equal(280u, Bound(children[0]).Duration);
        Click(Assert.IsType<MauiReactor.Button>(children[1]));
    }

    [Fact]
    public void A_button_without_a_recipe_still_calls_the_player()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-player-button",
              "pages": {
                "show": {
                  "name": "button",
                  "value": "Reset",
                  "player": { "reset": "intro" }
                }
              }
            }
            """);

        Click(Assert.IsType<MauiReactor.Button>(Forge.Render(document, "show", Data("{}"))!));
    }

    [Fact]
    public void A_label_tap_calls_the_player_before_the_view_loads()
    {
        var document = Forge.Parse("""
            {
              "version": "motion-player-tap",
              "pages": {
                "show": {
                  "name": "label",
                  "value": "Hold",
                  "player": { "pause": "intro" }
                }
              }
            }
            """);

        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(document, "show", Data("{}"))!);
        var recognizers = ((MauiReactor.IView)label).GestureRecognizers;
        var tap = Assert.IsType<MauiReactor.TapGestureRecognizer>(Assert.Single(recognizers!));
        var command = ((MauiReactor.ITapGestureRecognizer)tap).TappedEvent;
        Assert.NotNull(command);
        command.Execute(null, new Microsoft.Maui.Controls.TappedEventArgs(null));
    }

    private static void Click(VisualNode node)
    {
        var command = ((MauiReactor.IButton)node).ClickedEvent;
        Assert.NotNull(command);
        command.Execute(null, EventArgs.Empty);
    }

    private static int Tracks(MotionRecipe recipe)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var type = typeof(MotionRecipe);
        var value = type.GetProperty("Tracks", flags)?.GetValue(recipe) ?? type.GetField("_tracks", flags)?.GetValue(recipe);
        return value is System.Collections.ICollection collection
            ? collection.Count
            : throw new InvalidOperationException("The recipe did not keep its tracks.");
    }

    private static T Hidden<T>(MotionRecipe recipe, string name)
    {
        var property = typeof(MotionRecipe).GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var value = property?.GetValue(recipe);
        return value is T typed ? typed : throw new InvalidOperationException($"The recipe did not keep {name}.");
    }

    private static MotionRecipe Bound(VisualNode node)
    {
        if (!string.Equals(node.GetType().Name, "MotionElement", StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Expected a motion binding, found {node.GetType().Name}.");
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        foreach (var field in node.GetType().GetFields(flags))
        {
            if (field.GetValue(node) is MotionRecipe motion)
            {
                return motion;
            }
        }

        foreach (var property in node.GetType().GetProperties(flags))
        {
            if (property.GetValue(node) is MotionRecipe motion)
            {
                return motion;
            }
        }

        throw new InvalidOperationException("The binding did not keep the recipe.");
    }

    private static JsonNode Data(string json) =>
        JsonNode.Parse(json) ?? throw new InvalidOperationException("Expected a JSON document.");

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

    private static VisualNode[] Repeated(MauiReactor.CollectionView list)
    {
        var items = ((MauiReactor.IItemsView)list).ItemsSource;
        Assert.NotNull(items);
        return [.. items.Cast<object>().Select(RowVisual)];
    }

    private static VisualNode RowVisual(object item)
    {
        if (item is VisualNode node)
        {
            return node;
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var visual = item.GetType().GetProperty("Visual", flags)?.GetValue(item) as VisualNode;
        return visual ?? throw new InvalidOperationException("A row has no visual.");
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
            var field = type.GetField("_internalChildren", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                ?? type.GetField("_children", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field is not null)
            {
                return field;
            }

            type = type.BaseType;
        }

        return null;
    }
}
