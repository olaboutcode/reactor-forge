#pragma warning disable MA0048 // Cases of one union share this file.

using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Where a render stands.
/// <see cref="Loading"/> is only a caller's starting value.
/// A render returns <see cref="Rendered"/> or <see cref="Failed"/>.
/// </summary>
public readonly union ForgePhase(Loading, Rendered, Failed);

/// <summary>
/// The caller has not rendered yet.
/// </summary>
public sealed record class Loading;

/// <summary>
/// The page built a visual node.
/// </summary>
/// <param name="Node">The body of that page.</param>
public sealed record class Rendered(VisualNode Node)
{
    /// <summary>
    /// The structure document this node was rendered from.
    /// </summary>
    internal string? Structure { get; init; }

    /// <summary>
    /// The title of the page. The host applies it to its own page.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// The lowered document this node was rendered from.
    /// </summary>
    internal ForgeDocument? Document { get; init; }
}

/// <summary>
/// The document or the request failed.
/// </summary>
/// <param name="Message">Why the render failed.</param>
public sealed record class Failed(string Message);
