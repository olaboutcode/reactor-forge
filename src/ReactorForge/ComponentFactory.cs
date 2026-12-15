using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Builds the visual for a registered component from its value and children.
/// </summary>
/// <param name="value">The resolved value of the node.</param>
/// <param name="children">The rendered children.</param>
/// <returns>The visual for the node.</returns>
public delegate VisualNode ComponentFactory(
    JsonNode? value,
    IReadOnlyList<VisualNode> children);
