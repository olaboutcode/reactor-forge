using System.Globalization;
using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Content factories registered before the app starts.
/// An app uses <c>label</c>, <c>button</c>, <c>image</c>, and <c>entry</c> without calling <see cref="Forge.Component"/>.
/// </summary>
internal static class Contents
{
    private static readonly Dictionary<string, Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>> BuiltIn = [with(StringComparer.Ordinal)];

    static Contents()
    {
        ButtonTitle.Register();
        BuiltIn["label"] = Label;
        BuiltIn["button"] = Button;
        BuiltIn["image"] = Image;
        BuiltIn["entry"] = Entry;
    }

    internal static bool TryGet(string name, out Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>? factory) =>
        BuiltIn.TryGetValue(name, out factory);

    internal static string Text(JsonNode? value)
    {
        return value is not JsonValue json ? ""
            : json.TryGetValue(out string? text) && text is not null ? text
            : json.TryGetValue(out bool flag) ? flag ? "true" : "false"
            : json.TryGetValue(out double number) ? number.ToString(CultureInfo.InvariantCulture)
            : json.TryGetValue(out int whole) ? whole.ToString(CultureInfo.InvariantCulture)
            : "";
    }

    private static MauiReactor.Label Label(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.Label().Text(Text(value));

    private static MauiReactor.Button Button(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.Button().Text(Text(value));

    private static MauiReactor.Image Image(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.Image().Source(Text(value));

    private static MauiReactor.Entry Entry(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.Entry().Text(Text(value));
}
