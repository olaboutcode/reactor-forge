using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Layout factories registered before the app starts.
/// An app uses these names without calling <see cref="Forge.Component"/>.
/// </summary>
internal static class Layouts
{
    private static readonly Dictionary<string, Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>> BuiltIn = [with(StringComparer.Ordinal)];

    static Layouts()
    {
        BuiltIn["page"] = Page;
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

    private static MauiReactor.ContentPage Page(JsonNode? _, IReadOnlyList<VisualNode> children)
    {
        if (children.Count <= 1)
        {
            return Component.ContentPage(children);
        }

        // A content page keeps one view. The last child that scrolls takes the space that remains.
        var star = -1;
        for (var index = children.Count - 1; index >= 0; index--)
        {
            if (children[index] is MauiReactor.CollectionView or MauiReactor.ScrollView)
            {
                star = index;
                break;
            }
        }

        var rows = new string[children.Count];
        for (var index = 0; index < children.Count; index++)
        {
            rows[index] = index == star ? "*" : "Auto";
            children[index].GridRow(index);
        }

        return Component.ContentPage(Component.Grid(string.Join(',', rows), "*", children));
    }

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

        // Several children fill two columns. A single child keeps the cell the document set.
        const int columns = 2;
        var rows = (children.Count + columns - 1) / columns;
        for (var index = 0; index < children.Count; index++)
        {
            children[index].GridRow(index / columns);
            children[index].GridColumn(index % columns);
        }

        return Component.Grid(Track(rows, "Auto"), Track(columns, "*"), children);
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
