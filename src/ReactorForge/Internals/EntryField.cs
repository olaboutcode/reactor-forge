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
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        ScreenState state,
        Func<string, bool> isFactory)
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
            if (changed.Count == 0 || (!state.Fired && !OtherReads(screen, templates, id, node, isFactory)))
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

    private static bool OtherReads(
        ComponentNode screen,
        IReadOnlyDictionary<string, ComponentNode> templates,
        string key,
        ComponentNode entry,
        Func<string, bool> isFactory) =>
        Walk(screen, templates, key, entry, isFactory, [with(StringComparer.Ordinal)]);

    private static bool Walk(
        ComponentNode node,
        IReadOnlyDictionary<string, ComponentNode> templates,
        string key,
        ComponentNode entry,
        Func<string, bool> isFactory,
        HashSet<string> expanding)
    {
        if (isFactory(node.Name))
        {
            return (!ReferenceEquals(node, entry) && Mentions(node, key)) || WalkChildren(node, templates, key, entry, isFactory, expanding);
        }

        if (Reads(node.WhenFormula, key) || Reads(node.CaseFormula, key))
        {
            return true;
        }

        if (!templates.TryGetValue(node.Name, out var template) || !expanding.Add(node.Name))
        {
            return false;
        }

        try
        {
            return Walk(template, templates, key, entry, isFactory, expanding);
        }
        finally
        {
            expanding.Remove(node.Name);
        }
    }

    private static bool WalkChildren(
        ComponentNode node,
        IReadOnlyDictionary<string, ComponentNode> templates,
        string key,
        ComponentNode entry,
        Func<string, bool> isFactory,
        HashSet<string> expanding)
    {
        for (var index = 0; index < node.Children.Count; index++)
        {
            if (Walk(node.Children[index], templates, key, entry, isFactory, expanding))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Mentions(ComponentNode node, string key) =>
        Reads(node.ValueFormula, key)
        || Reads(node.CaseFormula, key)
        || Reads(node.WhenFormula, key)
        || Reads(node.KeyFormula, key)
        || Reads(node.ItemsFormula, key)
        || Reads(node.PropertyFormulas, key)
        || Reads(node.Properties, key)
        || Reads(node.CustomFormulas, key)
        || Reads(node.Custom, key)
        || Reads(node.Packed as Style, key)
        || Reads(node.Actions, key);

    private static bool Reads(IReadOnlyDictionary<string, PropertyValue>? properties, string key)
    {
        if (properties is null)
        {
            return false;
        }

        foreach (var property in properties.Values)
        {
            if (Reads(property, key))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Reads(PropertyValue value, string key)
    {
        return value switch
        {
            Fields fields => Reads(fields.Values, key),
            Expr expr => Reads(Formula.Lower(expr), key),
            ComponentNode child => Reads(child, key),
            _ => false,
        };
    }

    private static bool Reads(ComponentNode node, string key)
    {
        if (Reads(node.ValueFormula, key)
            || Reads(node.CaseFormula, key)
            || Reads(node.WhenFormula, key)
            || Reads(node.KeyFormula, key)
            || Reads(node.ItemsFormula, key)
            || Reads(node.PropertyFormulas, key)
            || Reads(node.Properties, key)
            || Reads(node.CustomFormulas, key)
            || Reads(node.Custom, key)
            || Reads(node.Packed as Style, key)
            || Reads(node.Actions, key))
        {
            return true;
        }

        for (var index = 0; index < node.Children.Count; index++)
        {
            if (Reads(node.Children[index], key))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Reads(IReadOnlyDictionary<string, Formula>? formulas, string key)
    {
        if (formulas is null)
        {
            return false;
        }

        foreach (var formula in formulas.Values)
        {
            if (Reads(formula, key))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Reads(Style? style, string key)
    {
        if (style is null)
        {
            return false;
        }

        for (var index = 0; index < style.Formulas.Length; index++)
        {
            if (Reads(style.Formulas[index], key))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Reads(IReadOnlyList<Document.Action> actions, string key)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            if (actions[index].Command is not Store store)
            {
                continue;
            }

            for (var assignment = 0; assignment < store.Assignments.Count; assignment++)
            {
                if (Reads(store.Assignments[assignment].Formula, key))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool Reads(Formula? formula, string key)
    {
        if (formula is null || formula.StateReads.IsDefaultOrEmpty)
        {
            return false;
        }

        var reads = formula.StateReads;
        for (var index = 0; index < reads.Length; index++)
        {
            if (string.Equals(reads[index], key, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
