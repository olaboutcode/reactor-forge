namespace Api.Forge;

/// <summary>GET /forge accepts an optional version query. The document version changes with it.</summary>
public sealed record class GetForgeRequest(string? Version = null);
