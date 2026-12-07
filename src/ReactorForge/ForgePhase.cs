#pragma warning disable MA0048 // Cases of one union share this file.

using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Where a render stands.
/// <see cref="Loading"/> is only a caller's starting value.
/// A render returns <see cref="Rendered"/> or <see cref="Failed"/>.
/// </summary>
public readonly union ForgePhase(Loading, Rendered, Failed);

/// <summary>The caller has not rendered yet.</summary>
public sealed record class Loading;

/// <summary>The screen built a visual node.</summary>
/// <param name="Node">The body of that screen. A <c>page</c> root is not a content page.</param>
public sealed record class Rendered(VisualNode Node)
{
    /// <summary>The structure document this node was rendered from.</summary>
    internal string? Structure { get; init; }

    /// <summary>Properties set on a <c>page</c> root, including the title. The host applies them to its own page.</summary>
    public Style? Page { get; init; }
}

/// <summary>The document or the request failed.</summary>
/// <param name="Message">Why the render failed.</param>
public sealed record class Failed(string Message);
