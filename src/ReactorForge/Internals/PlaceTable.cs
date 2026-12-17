using System.Runtime.InteropServices;

namespace ReactorForge.Internals;

/// <summary>
/// Scroll offsets, focus, and carousel indexes remembered for one page.
/// The key is the node's id. A new page starts empty.
/// </summary>
internal sealed class PlaceTable
{
    private readonly Dictionary<string, Spot> _spots = [with(StringComparer.Ordinal)];

    internal void Scroll(string id, double horizontal, double vertical, int firstVisible)
    {
        var spot = SpotFor(id);
        spot.Horizontal = horizontal;
        spot.Vertical = vertical;
        spot.FirstVisible = firstVisible;
        spot.HasScroll = true;
    }

    internal void Focus(string id, bool focused)
    {
        var spot = SpotFor(id);
        spot.Focused = focused;
        spot.HasFocus = true;
    }

    internal void Index(string id, int index)
    {
        var spot = SpotFor(id);
        spot.Index = index;
        spot.HasIndex = true;
    }

    internal ScrollPlace? ScrollOf(string id)
    {
        var spot = Find(id);
        return spot is { HasScroll: true }
            ? new ScrollPlace(spot.Horizontal, spot.Vertical, spot.FirstVisible)
            : null;
    }

    internal bool IsFocused(string id) => Find(id) is { HasFocus: true, Focused: true };

    internal int? IndexOf(string id)
    {
        var spot = Find(id);
        return spot is { HasIndex: true } ? spot.Index : null;
    }

    private Spot? Find(string id) => _spots.TryGetValue(id, out var spot) ? spot : null;

    private Spot SpotFor(string id)
    {
        if (_spots.TryGetValue(id, out var spot))
        {
            return spot;
        }

        spot = new Spot();
        _spots.Add(id, spot);
        return spot;
    }

    /// <summary>
    /// A collection's remembered scroll, in pixels, and the first visible item.
    /// </summary>
    [StructLayout(LayoutKind.Auto)]
    internal readonly record struct ScrollPlace(double Horizontal, double Vertical, int FirstVisible);

    private sealed class Spot
    {
        public double Horizontal { get; set; }

        public double Vertical { get; set; }

        public int FirstVisible { get; set; }

        public bool HasScroll { get; set; }

        public bool Focused { get; set; }

        public bool HasFocus { get; set; }

        public int Index { get; set; }

        public bool HasIndex { get; set; }
    }
}
