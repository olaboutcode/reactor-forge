namespace ReactorForge;

/// <summary>
/// One stored structure document.
/// </summary>
/// <param name="Json">The structure JSON.</param>
/// <param name="StoredAt">When the service stored that JSON.</param>
public sealed record class ForgeCacheRecord(string Json, DateTimeOffset StoredAt);
