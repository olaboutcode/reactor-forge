#pragma warning disable MA0048 // Cases of one union share this file.

using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// What a navigation asks the host to do.
/// </summary>
public readonly union ForgeNavigation(OpenUrl, ShowPage, GoBack);

/// <summary>
/// Opens the document at <see cref="Url"/>. <see cref="ReactorForge.Presentation"/> is <see cref="ReactorForge.Presentation.Push"/> or <see cref="ReactorForge.Presentation.Sheet"/> when the action names one.
/// </summary>
/// <param name="Url">The resolved address.</param>
/// <param name="Row">The row that was tapped, or the screen data when the navigation is not in a list.</param>
/// <param name="State">The screen state at the navigation.</param>
/// <param name="Presentation">How the host might present the document. The host decides.</param>
public sealed record class OpenUrl(string Url, JsonNode? Row, ScreenState State, Presentation? Presentation);

/// <summary>
/// Shows <see cref="Page"/> in the open document.
/// </summary>
/// <param name="Page">The page name.</param>
/// <param name="Row">The row that was tapped, or the page data when the navigation is not in a list.</param>
/// <param name="State">The screen state at the navigation.</param>
/// <param name="Presentation">How the host might present the page. The host decides.</param>
public sealed record class ShowPage(string Page, JsonNode? Row, ScreenState State, Presentation? Presentation);

/// <summary>
/// Asks the host to pop or dismiss.
/// </summary>
/// <param name="Row">The row that was tapped, or the screen data when the navigation is not in a list.</param>
/// <param name="State">The screen state at the navigation.</param>
public sealed record class GoBack(JsonNode? Row, ScreenState State);
