#pragma warning disable MA0048 // Cases of one union share this file.

using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// What an intent asks the host to do. An intent does not move the stack.
/// </summary>
public readonly union ForgeIntent(ShowPopup, NamedIntent);

/// <summary>
/// Names a popup. The view does not open it.
/// </summary>
/// <param name="Name">The popup name from the document.</param>
/// <param name="Row">The row that was tapped, or the screen data when the action is not in a list.</param>
/// <param name="State">The screen state at the action.</param>
public sealed record class ShowPopup(string Name, JsonNode? Row, ScreenState State);

/// <summary>
/// Names a call the app performs. The view does not perform it.
/// </summary>
/// <param name="Name">The call name from the document.</param>
/// <param name="Value">The evaluated value, or null when the action omits one.</param>
/// <param name="Row">The row that was tapped, or the screen data when the action is not in a list.</param>
/// <param name="State">The screen state at the action.</param>
public sealed record class NamedIntent(string Name, JsonNode? Value, JsonNode? Row, ScreenState State);
