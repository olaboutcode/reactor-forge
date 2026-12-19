using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Reuses a collection row when its key returns the same string.
/// The slot lives with the screen state. A missing key does not come here.
/// </summary>
internal static class RowCache
{
#pragma warning disable IDE0028 // ConditionalWeakTable has no collection expression.
    private static readonly ConditionalWeakTable<ScreenState, Cache> Pages = new();
#pragma warning restore IDE0028

    /// <summary>
    /// One row. The same key returns this instance on the next render.
    /// </summary>
    internal sealed class Slot
    {
        private VisualNode? _visual;

        internal Slot(string key) => Key = key;

        internal string Key { get; }

        internal VisualNode Visual => _visual ?? throw new InvalidOperationException("A row has no visual.");

        internal void Show(VisualNode visual) => _visual = visual;
    }

    internal static bool Applies(ComponentNode node) =>
        string.Equals(node.Name, "collectionView", StringComparison.Ordinal)
        || string.Equals(node.Name, "carouselView", StringComparison.Ordinal);

    /// <summary>
    /// The collection id separates two lists that read the same items path.
    /// </summary>
    internal static string Scope(ComponentNode node, ReactorForge.Document.Path items)
    {
        var name = node.Id ?? items.Key;
        return string.Concat(name, "\0", items.Key);
    }

    internal static Slot Take(ScreenState state, string scope, string key)
    {
        var slots = Page(state).Slots;
        var id = string.Concat(scope, "\0", key);
        if (slots.TryGetValue(id, out var slot))
        {
            return slot;
        }

        slot = new Slot(key);
        slots.Add(id, slot);
        return slot;
    }

    /// <summary>
    /// Keeps one list for the collection. A mounted view sees that same list, and the changes tell it the row count.
    /// </summary>
    internal static void Keep(ScreenState state, string scope, List<Slot> built)
    {
        var lists = Page(state).Lists;
        if (!lists.TryGetValue(scope, out var rows))
        {
#pragma warning disable IDE0028 // ObservableCollection has no collection expression.
            lists.Add(scope, new ObservableCollection<Slot>(built));
#pragma warning restore IDE0028
            return;
        }

        rows.Clear();
        for (var index = 0; index < built.Count; index++)
        {
            rows.Add(built[index]);
        }
    }

    internal static VisualNode Apply(ComponentNode node, VisualNode visual, ScreenState state)
    {
        var rows = Listed(node, state);
        return rows is null ? visual : Source(visual, rows);
    }

    private static ObservableCollection<Slot>? Listed(ComponentNode node, ScreenState state)
    {
        return node.KeyFormula is null || node.Items is not ReactorForge.Document.Path items || !Applies(node)
            ? null
            : Page(state).Lists.TryGetValue(Scope(node, items), out var rows)
                ? rows
                : null;
    }

    private static VisualNode Source(VisualNode visual, ObservableCollection<Slot> rows)
    {
        return visual switch
        {
            MauiReactor.CarouselView carousel => carousel.ItemsSource(rows, static slot => slot.Visual),
            MauiReactor.CollectionView collection => collection.ItemsSource(rows, static slot => slot.Visual),
            _ => visual,
        };
    }

    private static Cache Page(ScreenState state) => Pages.GetOrCreateValue(state);

    private sealed class Cache
    {
        internal Dictionary<string, ObservableCollection<Slot>> Lists { get; } = [with(StringComparer.Ordinal)];

        internal Dictionary<string, Slot> Slots { get; } = [with(StringComparer.Ordinal)];
    }
}
