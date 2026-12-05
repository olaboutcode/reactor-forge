namespace ReactorForge.DSL;

/// <summary>A Reactor.Motion instruction. The recipe is registered by the app.</summary>
public sealed record class Motion(
    string Name,
    string? Target = null,
    int? Duration = null,
    int? Delay = null,
    string? After = null,
    string? Trigger = null,
    int? Stagger = null);
