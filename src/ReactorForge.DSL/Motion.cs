namespace ReactorForge.DSL;

/// <summary>
/// Names a Reactor.Motion recipe to play on a node.
/// The recipe keeps its tracks, duration, and delay.
/// <paramref name="Target"/> is a child id. <paramref name="After"/> is another motion's name.
/// <paramref name="Stagger"/> is the step, in milliseconds, between repeated rows.
/// </summary>
public sealed record class Motion(string Name, string? Target = null, string? After = null, int? Stagger = null);
