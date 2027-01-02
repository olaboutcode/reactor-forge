using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Layout factories registered before the app starts.
/// An app uses these names without registering a factory.
/// </summary>
internal static class Layouts
{
    private static readonly Dictionary<string, Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>> BuiltIn = [with(StringComparer.Ordinal)];

    private static readonly ConditionalWeakTable<VisualNode, object> Authored = [];

    private static readonly object Marker = new();

    private static readonly string[] Cells = ["gridRow", "gridColumn", "gridRowSpan", "gridColumnSpan"];

    static Layouts()
    {
        BuiltIn["vStack"] = VStack;
        BuiltIn["hStack"] = HStack;
        BuiltIn["grid"] = Grid;
        BuiltIn["scrollView"] = ScrollView;
        BuiltIn["vScrollView"] = VScrollView;
        BuiltIn["hScrollView"] = HScrollView;
        BuiltIn["border"] = Border;
        BuiltIn["contentView"] = ContentView;
        BuiltIn["absoluteLayout"] = AbsoluteLayout;
        BuiltIn["flexLayout"] = FlexLayout;
        BuiltIn["refreshView"] = RefreshView;
        BuiltIn["collectionView"] = CollectionView;
        BuiltIn["carouselView"] = CarouselView;
    }

    internal static bool TryGet(string name, out Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>? factory) =>
        BuiltIn.TryGetValue(name, out factory);

    private static VStack VStack(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.VStack(children);

    private static HStack HStack(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.HStack(children);

    private static MauiReactor.Grid Grid(JsonNode? _, IReadOnlyList<VisualNode> children)
    {
        if (children.Count <= 1)
        {
            return Component.Grid(children);
        }

        const int columns = 2;
        if (AuthorPlaced(children))
        {
            // A cell the document set is kept. columns or rows on the grid replace these tracks.
            return Component.Grid(Track(Math.Max(children.Count, 2), "Auto"), Track(columns, "*"), children);
        }

        // Several children with no document cell fill two columns. A single child keeps the cell the document set.
        var rows = (children.Count + columns - 1) / columns;
        for (var index = 0; index < children.Count; index++)
        {
            children[index].GridRow(index / columns);
            children[index].GridColumn(index % columns);
        }

        return Component.Grid(Track(rows, "Auto"), Track(columns, "*"), children);
    }

    /// <summary>
    /// Remembers a visual whose document sets a grid cell.
    /// </summary>
    internal static void NoteCell(ComponentNode node, VisualNode visual)
    {
        if (node.Properties is not { } properties || !AuthorsCell(properties))
        {
            return;
        }

        Authored.TryAdd(visual, Marker);
    }

    private static bool AuthorPlaced(IReadOnlyList<VisualNode> children)
    {
        for (var index = 0; index < children.Count; index++)
        {
            if (Authored.TryGetValue(children[index], out _))
            {
                return true;
            }
        }

        return false;
    }

    private static bool AuthorsCell(IReadOnlyDictionary<string, PropertyValue> properties)
    {
        for (var index = 0; index < Cells.Length; index++)
        {
            if (properties.ContainsKey(Cells[index]))
            {
                return true;
            }
        }

        return false;
    }

    private static string Track(int count, string size)
    {
        var parts = new string[count];
        for (var index = 0; index < count; index++)
        {
            parts[index] = size;
        }

        return string.Join(',', parts);
    }

    private static MauiReactor.ScrollView ScrollView(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.ScrollView(One(children));

    private static MauiReactor.ScrollView VScrollView(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.VScrollView(One(children));

    private static MauiReactor.ScrollView HScrollView(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.HScrollView(One(children));

    private static MauiReactor.Border Border(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.Border(One(children));

    private static MauiReactor.ContentView ContentView(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.ContentView(One(children));

    private static MauiReactor.AbsoluteLayout AbsoluteLayout(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.AbsoluteLayout(children);

    private static MauiReactor.FlexLayout FlexLayout(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.FlexLayout(children);

    private static MauiReactor.RefreshView RefreshView(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.RefreshView(One(children));

    private static MauiReactor.CollectionView CollectionView(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.CollectionView().ItemsSource(children, static child => child);

    private static MauiReactor.CarouselView CarouselView(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.CarouselView().ItemsSource(children, static child => child);

    // A host keeps one child. Several children sit in a vertical stack.
    private static IReadOnlyList<VisualNode> One(IReadOnlyList<VisualNode> children) =>
        children.Count <= 1 ? children : [Component.VStack(children)];
}
