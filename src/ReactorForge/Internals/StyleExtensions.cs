using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Writes packed property records onto a MauiReactor component.
/// </summary>
internal static class StyleExtensions
{
    /// <summary>
    /// Writes the properties <paramref name="style"/> holds.
    /// An expression is read from <paramref name="scope"/> and <paramref name="state"/>. A literal is already converted.
    /// </summary>
    public static T Apply<T>(this T visual, Style style, JsonNode? scope = null, ScreenState? state = null)
        where T : VisualNode
    {
        ArgumentNullException.ThrowIfNull(visual);
        ArgumentNullException.ThrowIfNull(style);
        if (!style.IsEmpty)
        {
            PropertyTables.Apply(visual, style, scope, state);
        }

        return visual;
    }
}
