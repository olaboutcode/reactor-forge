using System.Globalization;
using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components.CustomComponents;

/// <summary>
/// A component the app draws. The document supplies <c>featured</c>, <c>count</c>, <c>note</c>, <c>caption</c>, <c>margin</c>, and <c>shadow</c>.
/// </summary>
internal static class Badge
{
    static readonly Color Ink = Color.FromArgb("#1C1C1E");

    static readonly Color Muted = Color.FromArgb("#8E8E93");

    static readonly Color Mark = Color.FromArgb("#512BD4");

    public static void Register(ForgeBuilder forge) => forge.RegisterComponent("badge", Draw);

    private static VisualNode Draw(
        JsonNode? value,
        IReadOnlyList<VisualNode> children,
        IReadOnlyDictionary<string, JsonNode?> properties)
    {
        var tag = value is JsonValue text && text.TryGetValue<string>(out var title) ? title : "";
        var card = Component
            .Border(
                Content(
                    tag,
                    children,
                    properties))
            .BackgroundColor(Colors.White)
            .Stroke(Color.FromArgb("#E1E1E1"))
            .StrokeThickness(1)
            .StrokeCornerRadius(12)
            .Padding(16)
            .Margin(ThicknessOf(properties, "margin"));
        return Shadow(card, properties);
    }

    private static MauiReactor.Border Shadow(MauiReactor.Border card, IReadOnlyDictionary<string, JsonNode?> properties)
    {
        if (!properties.TryGetValue("shadow", out var node) || node is null)
        {
            return card;
        }

        if (node is not JsonObject shadow)
        {
            throw new FormatException("Property 'shadow' must be an object.");
        }

        var offset = Child(shadow, "offset");
        return card.Shadow(new MauiReactor.Shadow()
            .Brush(new SolidColorBrush(Color.FromArgb(RequiredText(shadow, "brush"))))
            .Offset(RequiredNumber(offset, "x"), RequiredNumber(offset, "y"))
            .Radius((float)RequiredNumber(shadow, "radius"))
            .Opacity((float)RequiredNumber(shadow, "opacity")));
    }

    private static JsonObject Child(JsonObject node, string name)
    {
        return node[name] is JsonObject child
            ? child
            : throw new FormatException($"Property 'shadow.{name}' must be an object.");
    }

    private static string RequiredText(JsonObject node, string name)
    {
        return node[name] is JsonValue value && value.TryGetValue<string>(out var text) && text is not null
            ? text
            : throw new FormatException($"Property 'shadow.{name}' must be text.");
    }

    private static double RequiredNumber(JsonObject node, string name)
    {
        return node[name] is JsonValue value && value.TryGetValue<double>(out var number)
            ? number
            : throw new FormatException($"Property 'shadow.{name}' must be a number.");
    }

    private static VStack Content(
        string tag,
        IReadOnlyList<VisualNode> children,
        IReadOnlyDictionary<string, JsonNode?> properties)
    {
        var body = new List<VisualNode>
        {
            Component.HStack(
                MarkOf(Flag(properties, "featured")),
                Component
                    .Label(tag)
                    .FontSize(16)
                    .TextColor(Ink)
                    .VCenter(),
                Component
                    .Label(Count(properties).ToString("0", CultureInfo.InvariantCulture))
                    .FontSize(12)
                    .TextColor(Muted)
                    .VCenter())
                .Spacing(8),
            Component
                .Label(Text(properties, "caption"))
                .FontSize(14)
                .TextColor(Ink),
            Component
                .Label(Text(properties, "note"))
                .FontSize(12)
                .TextColor(Muted),
        };
        for (var index = 0; index < children.Count; index++)
        {
            body.Add(children[index]);
        }

        return Component.VStack([.. body]).Spacing(4);
    }

    private static MauiReactor.BoxView MarkOf(bool featured)
    {
        return featured
            ? Component
                .BoxView()
                .Color(Mark)
                .Width(8)
                .Height(8)
                .CornerRadius(4)
                .VCenter()
            : Component
                .BoxView()
                .Color(Colors.Transparent)
                .Width(8)
                .Height(8)
                .VCenter();
    }

    private static bool Flag(IReadOnlyDictionary<string, JsonNode?> properties, string name)
    {
        return properties.TryGetValue(name, out var node)
            && node is JsonValue value
            && value.TryGetValue<bool>(out var flag)
            && flag;
    }

    private static string Text(IReadOnlyDictionary<string, JsonNode?> properties, string name)
    {
        return properties.TryGetValue(name, out var node)
            && node is JsonValue value
            && value.TryGetValue<string>(out var text)
            && text is not null
            ? text
            : "";
    }

    private static double Count(IReadOnlyDictionary<string, JsonNode?> properties)
    {
        return properties.TryGetValue("count", out var node)
            && node is JsonValue value
            && value.TryGetValue<double>(out var number)
            ? number
            : 0;
    }

    private static Thickness ThicknessOf(IReadOnlyDictionary<string, JsonNode?> properties, string name)
    {
        return !properties.TryGetValue(name, out var node) || node is not JsonObject sides
            ? new Thickness(0)
            : new Thickness(
                Side(sides, "left"),
                Side(sides, "top"),
                Side(sides, "right"),
                Side(sides, "bottom"));
    }

    private static double Side(JsonObject sides, string name) => sides[name] is JsonValue value && value.TryGetValue<double>(out var number) ? number : 0;
}
