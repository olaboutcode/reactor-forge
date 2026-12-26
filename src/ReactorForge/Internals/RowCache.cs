using System.Collections.ObjectModel;
using System.Globalization;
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
        private readonly HashSet<string> _reads = [with(StringComparer.Ordinal)];

        private VisualNode? _visual;

        internal Slot(string key) => Key = key;

        internal string Key { get; }

        internal string Content { get; set; } = "";

        internal int Tokens { get; set; }

        internal bool UsesTokens { get; set; }

        internal bool Changed { get; private set; }

        internal VisualNode Visual => _visual ?? throw new InvalidOperationException("A row has no visual.");

        internal void Show(VisualNode visual)
        {
            Changed = !ReferenceEquals(_visual, visual);
            _visual = visual;
        }

        internal void KeepVisual() => Changed = false;

        internal void ReadFrom(IReadOnlySet<string> reads)
        {
            _reads.Clear();
            foreach (var key in reads)
            {
                _reads.Add(key);
            }
        }

        internal bool Matches(string content, int tokens, RenderFrame? frame)
        {
            if (_visual is null || !string.Equals(Content, content, StringComparison.Ordinal))
            {
                return false;
            }

            if (UsesTokens && Tokens != tokens)
            {
                return false;
            }

            if (frame is not { LiteralOnly: true })
            {
                return true;
            }

            foreach (var key in frame.LiteralKeys)
            {
                if (_reads.Contains(key))
                {
                    return false;
                }
            }

            return true;
        }

        internal void Settle() => Changed = false;
    }

    internal static bool Applies(ComponentNode node) =>
        string.Equals(node.Name, "collectionView", StringComparison.Ordinal)
        || string.Equals(node.Name, "carouselView", StringComparison.Ordinal);

    /// <summary>
    /// The collection id separates two lists that read the same items path. An expression uses the node, so two lists on one page do not share slots.
    /// </summary>
    internal static string Scope(ComponentNode node)
    {
        if (node.Items is Document.Path path)
        {
            var name = node.Id ?? path.Key;
            return string.Concat(name, "\0", path.Key);
        }

        return RuntimeHelpers.GetHashCode(node).ToString(CultureInfo.InvariantCulture);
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
            Settle(built);
            return;
        }

        if (SameKeys(rows, built))
        {
            Replace(rows, built);
            return;
        }

        Patch(rows, built);
    }

    internal static Slot? At(ScreenState state, string scope, int index)
    {
        return Page(state).Lists.TryGetValue(scope, out var rows) && (uint)index < (uint)rows.Count
            ? rows[index]
            : null;
    }

    internal static VisualNode Apply(ComponentNode node, VisualNode visual, ScreenState state)
    {
        var rows = Listed(node, state);
        return rows is null ? visual : Source(visual, rows);
    }

    private static ObservableCollection<Slot>? Listed(ComponentNode node, ScreenState state)
    {
        return !Applies(node) || node.Items is null
            ? null
            : Page(state).Lists.TryGetValue(Scope(node), out var rows)
                ? rows
                : null;
    }

    private static bool SameKeys(ObservableCollection<Slot> rows, List<Slot> built)
    {
        if (rows.Count != built.Count)
        {
            return false;
        }

        for (var index = 0; index < built.Count; index++)
        {
            if (!string.Equals(rows[index].Key, built[index].Key, StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }

    private static void Replace(ObservableCollection<Slot> rows, List<Slot> built)
    {
        for (var index = 0; index < built.Count; index++)
        {
            if (!ReferenceEquals(rows[index], built[index]) || built[index].Changed)
            {
                rows[index] = built[index];
            }

            built[index].Settle();
        }
    }

    private static void Settle(List<Slot> built)
    {
        for (var index = 0; index < built.Count; index++)
        {
            built[index].Settle();
        }
    }

    private static void Patch(ObservableCollection<Slot> rows, List<Slot> built)
    {
        for (var index = 0; index < built.Count; index++)
        {
            var slot = built[index];
            var current = IndexOf(rows, slot);
            if (current < 0)
            {
                rows.Insert(index, slot);
            }
            else if (current != index)
            {
                rows.Move(current, index);
            }
            else if (slot.Changed)
            {
                rows[index] = slot;
            }

            slot.Settle();
        }

        while (rows.Count > built.Count)
        {
            rows.RemoveAt(rows.Count - 1);
        }
    }

    private static int IndexOf(ObservableCollection<Slot> rows, Slot slot)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            if (ReferenceEquals(rows[index], slot))
            {
                return index;
            }
        }

        return -1;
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
