namespace ReactorForge;

/// <summary>
/// One observation from <see cref="ForgeBuilder.ConfigureDebug"/>.
/// The callback is off until the app sets it. A null callback allocates nothing.
/// </summary>
/// <param name="Kind">Which decision this is.</param>
/// <param name="Reason">Why a render started. Null for the other kinds.</param>
/// <param name="Path">A version, a node path, or a node id. Null when the decision has none.</param>
/// <param name="Message">The failure text. Null when the decision has no message.</param>
/// <param name="Error">The exception, when the failure was thrown. Null for a message the view wrote itself.</param>
/// <param name="Place">Which place was restored. Null for the other kinds.</param>
/// <param name="Cleared">Why the bag was dropped. Null for the other kinds.</param>
public readonly record struct ForgeDebugEvent(
    ForgeDebugKind Kind,
    ForgeRenderReason? Reason,
    string? Path,
    string? Message,
    Exception? Error,
    ForgePlace? Place,
    ForgeClearReason? Cleared);
