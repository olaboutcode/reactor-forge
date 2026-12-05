using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Layout factories registered before the app starts.
/// An app uses <c>page</c>, <c>vStack</c>, <c>hStack</c>, <c>grid</c>, <c>scrollView</c>, and <c>collectionView</c> without calling <see cref="Forge.Component"/>.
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
        BuiltIn["collectionView"] = CollectionView;
    }

    internal static bool TryGet(string name, out Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>? factory) =>
        BuiltIn.TryGetValue(name, out factory);

    private static MauiReactor.ContentPage Page(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.ContentPage(children);

    private static VStack VStack(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.VStack(children);

    private static HStack HStack(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.HStack(children);

    private static MauiReactor.Grid Grid(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.Grid(children);

    private static MauiReactor.ScrollView ScrollView(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.ScrollView(children);

    private static MauiReactor.CollectionView CollectionView(JsonNode? _, IReadOnlyList<VisualNode> children) =>
        Component.CollectionView(children);
}
