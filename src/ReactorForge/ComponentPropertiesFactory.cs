using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Builds the visual for a registered component from its value, children, and properties.
/// </summary>
/// <param name="value">The resolved value of the node.</param>
/// <param name="children">The rendered children.</param>
/// <param name="properties">The evaluated properties. A catalog name passes the custom map, which is empty when the node sets none.</param>
/// <returns>The visual for the node.</returns>
public delegate VisualNode ComponentPropertiesFactory(
    JsonNode? value,
    IReadOnlyList<VisualNode> children,
    IReadOnlyDictionary<string, JsonNode?> properties);
