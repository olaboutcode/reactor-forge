#pragma warning disable MA0048 // Cases of one union share this file.

using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Where a render stands, or the document a service returned.
/// <see cref="Loading"/> is only a caller's starting value.
/// A service returns <see cref="ForgeLoaded"/> or <see cref="Failed"/>.
/// <see cref="ForgeView"/> stores <see cref="Rendered"/> or <see cref="Failed"/>.
/// </summary>
public readonly union ForgePhase(Loading, Rendered, ForgeLoaded, Failed);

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
/// The structure JSON, the lowered document, and the page title.
/// The service does not build a visual. <c>Forge.Render</c> builds one from <see cref="Document"/>.
/// </summary>
/// <param name="Structure">The structure JSON.</param>
/// <param name="Document">The lowered document.</param>
/// <param name="Title">The title of the selected page. The host applies it to its own page.</param>
public sealed record class ForgeLoaded(string Structure, ForgeDocument Document, string? Title);

/// <summary>
/// The document or the request failed.
/// </summary>
/// <param name="Message">Why the render failed.</param>
public sealed record class Failed(string Message);
