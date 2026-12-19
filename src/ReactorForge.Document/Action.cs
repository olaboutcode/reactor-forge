namespace ReactorForge.Document;

/// <summary>
/// A command raised from a node. <paramref name="Source"/> is omitted for back.
/// </summary>
public sealed record class Action(string? Source, Command Command);
