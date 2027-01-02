using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Seeds an entry id from a literal and writes keystrokes into screen state.
/// A missing value stores nothing.
/// A keystroke asks the mounted component to render again when another node reads that key or a trigger wrote another key.
/// </summary>
internal static class EntryField
{
    internal static JsonNode? Shown(ScreenState state, string id, JsonNode? evaluated) =>
        state.Holds(id) ? state.Read(id) : evaluated;

    internal static void Seed(
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        ScreenState state,
        Func<string, bool> isFactory,
        Func<ComponentNode, bool> isField,
        List<string> inputs)
    {
        try
        {
            SeedNode(
                screen,
                scope,
                templates,
                state,
                isFactory,
                isField,
                inputs,
                [with(StringComparer.Ordinal)]);
        }
        finally
        {
            state.ClearChanged();
        }
    }

    internal static void Listen(
        MauiReactor.Entry entry,
        ComponentNode node,
        JsonNode scope,
        ScreenState state)
    {
        if (string.IsNullOrEmpty(node.Id))
        {
            return;
        }

        var id = node.Id;
        entry.OnTextChanged((TextChangedEventArgs args) =>
        {
            // A cleared field can report null. An empty string is the stored literal.
            state.Fired = false;
            state.Scope = scope;
            state.Write(id, JsonValue.Create(args.NewTextValue ?? ""));
            var changed = state.DrainChanged();
            if (changed.Count == 0 || (!state.Fired && !state.Frame.AnotherReads(id)))
            {
                return;
            }

            var container = ((IVisualNode)entry).GetContainerComponent();
            if (container is ForgeView view)
            {
                view.NoteLiterals(changed);
            }

            container?.InvalidateComponent();
        });
    }

    private static void SeedNode(
        ComponentNode node,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        ScreenState state,
        Func<string, bool> isFactory,
        Func<ComponentNode, bool> isField,
        List<string> inputs,
        HashSet<string> expanding)
    {
        if (Skipped(node, scope, state))
        {
            return;
        }

        if (isFactory(node.Name))
        {
            if (isField(node) && node.Id is { } id)
            {
                if (!LocalLiterals.IsIdentifier(id))
                {
                    throw new FormatException($"'{id}' is not an identifier.");
                }

                if (!state.Holds(id))
                {
                    var evaluated = node.ValueFormula is { } formula ? Evaluation.Run(formula, scope, state) : null;
                    if (evaluated is not null)
                    {
                        state.Write(id, evaluated.DeepClone());
                    }
                }

                Remember(inputs, id);
            }

            SeedChildren(node, scope, templates, state, isFactory, isField, inputs, expanding);
            return;
        }

        if (!templates.TryGetValue(node.Name, out var template))
        {
            return;
        }

        if (!expanding.Add(node.Name))
        {
            throw new InvalidOperationException($"Template '{node.Name}' expands itself.");
        }

        try
        {
            SeedNode(template, scope, templates, state, isFactory, isField, inputs, expanding);
        }
        finally
        {
            expanding.Remove(node.Name);
        }
    }

    private static void SeedChildren(
        ComponentNode node,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        ScreenState state,
        Func<string, bool> isFactory,
        Func<ComponentNode, bool> isField,
        List<string> inputs,
        HashSet<string> expanding)
    {
        if (node.IsCollection)
        {
            var items = ItemList.Read(node, scope, state);
            for (var index = 0; index < items.Rows.Count; index++)
            {
                if (items.Rows[index] is not JsonNode row)
                {
                    throw new FormatException($"{items.At(index)} is null.");
                }

                var prototype = Prototypes.Select(node.Children, row, state, items.Name, index);
                SeedNode(prototype, row, templates, state, isFactory, isField, inputs, expanding);
            }

            return;
        }

        for (var index = 0; index < node.Children.Count; index++)
        {
            SeedNode(node.Children[index], scope, templates, state, isFactory, isField, inputs, expanding);
        }
    }

    private static void Remember(List<string> inputs, string id)
    {
        for (var index = 0; index < inputs.Count; index++)
        {
            if (string.Equals(inputs[index], id, StringComparison.Ordinal))
            {
                return;
            }
        }

        inputs.Add(id);
    }

    private static bool Skipped(ComponentNode node, JsonNode scope, ScreenState state) =>
        node.WhenFormula is { } when && !Evaluation.IsTrue(Evaluation.Run(when, scope, state));
}
