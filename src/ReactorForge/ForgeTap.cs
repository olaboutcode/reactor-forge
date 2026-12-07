#pragma warning disable MA0048 // Cases of one union share this file.

using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>What a tap asks the host to do.</summary>
public readonly union ForgeTap(OpenUrl, ShowScreen, GoBack);

/// <summary>Opens the document at <see cref="Url"/>. <see cref="Presentation"/> is <c>push</c> or <c>sheet</c> when the action names one.</summary>
/// <param name="Url">The resolved address.</param>
/// <param name="Row">The row that was tapped, or the screen data when the tap is not in a list.</param>
/// <param name="State">The screen state at the tap.</param>
/// <param name="Presentation">How the host might present the document. The host decides.</param>
public sealed record class OpenUrl(string Url, JsonNode? Row, ScreenState State, string? Presentation);

/// <summary>Shows <see cref="Screen"/> in the open document.</summary>
/// <param name="Screen">The screen name.</param>
/// <param name="Row">The row that was tapped, or the screen data when the tap is not in a list.</param>
/// <param name="State">The screen state at the tap.</param>
/// <param name="Presentation">How the host might present the screen. The host decides.</param>
public sealed record class ShowScreen(string Screen, JsonNode? Row, ScreenState State, string? Presentation);

/// <summary>Asks the host to pop or dismiss.</summary>
/// <param name="Row">The row that was tapped, or the screen data when the tap is not in a list.</param>
/// <param name="State">The screen state at the tap.</param>
public sealed record class GoBack(JsonNode? Row, ScreenState State);
