using System.Collections.ObjectModel;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// The item list a collection keeps across renders. The frame owns the list and the slots.
/// A row is found by its frame path. A missing key does not come here.
/// </summary>
internal static class RowCache
{
    /// <summary>
    /// One row. The same frame path returns this instance on the next render.
    /// </summary>
    internal sealed class Slot
    {
        private VisualNode? _visual;

        internal Slot(string key) => Key = key;

        internal string Key { get; }

        internal bool Changed { get; private set; }

        internal VisualNode Visual => _visual ?? throw new InvalidOperationException("A row has no visual.");

        internal void Show(VisualNode visual)
        {
            Changed = !ReferenceEquals(_visual, visual);
            _visual = visual;
        }

        internal void Settle() => Changed = false;
    }

    internal static bool Applies(ComponentNode node) =>
        string.Equals(node.Name, "collectionView", StringComparison.Ordinal)
        || string.Equals(node.Name, "carouselView", StringComparison.Ordinal);

    internal static Slot Take(RenderFrame frame, string rowPath, string key)
    {
        if (frame.Slots.TryGetValue(rowPath, out var slot))
        {
            return slot;
        }

        slot = new Slot(key);
        frame.Slots.Add(rowPath, slot);
        return slot;
    }

    /// <summary>
    /// Keeps one list for the collection. A mounted view sees that same list, and a reorder moves the existing row.
    /// </summary>
    internal static void Keep(RenderFrame frame, string list, List<Slot> built)
    {
        Forget(frame, list, built);
        var lists = frame.Lists;
        if (!lists.TryGetValue(list, out var rows))
        {
#pragma warning disable IDE0028 // ObservableCollection has no collection expression.
            lists.Add(list, new ObservableCollection<Slot>(built));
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

    internal static VisualNode Apply(ComponentNode node, VisualNode visual, RenderFrame? frame)
    {
        return frame is not null
            && Applies(node)
            && node.Items is not null
            && frame.Lists.TryGetValue(frame.Path, out var rows)
            ? Source(visual, rows)
            : visual;
    }

    private static void Forget(RenderFrame frame, string list, List<Slot> built)
    {
        var live = new HashSet<Slot>(built);
        List<string>? stale = null;
        foreach (var pair in frame.Slots)
        {
            if (RenderFrame.IsDirectRow(list, pair.Key) && !live.Contains(pair.Value))
            {
                stale ??= [];
                stale.Add(pair.Key);
            }
        }

        if (stale is null)
        {
            return;
        }

        for (var index = 0; index < stale.Count; index++)
        {
            frame.Slots.Remove(stale[index]);
        }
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
}
