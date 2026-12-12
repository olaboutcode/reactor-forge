namespace ReactorForge.Motion.DSL;

/// <summary>
/// One call on the <c>MotionPlayer</c> named by <see cref="Id"/>.
/// <see cref="Method"/> is <c>forward</c>, <c>reverse</c>, <c>pause</c>, <c>reset</c>, or <c>resume</c>.
/// </summary>
public sealed record PlayerCall(string Method, string Id)
{
    internal static bool Known(string method) =>
        method is "forward" or "reverse" or "pause" or "reset" or "resume";
}
