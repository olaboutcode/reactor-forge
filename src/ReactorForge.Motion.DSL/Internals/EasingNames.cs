namespace ReactorForge.Motion.DSL.Internals;

/// <summary>
/// Built-in easing names this document can store.
/// </summary>
internal static class EasingNames
{
    internal static bool Is(string name) => name is
        "linear" or "sinIn" or "sinOut" or "sinInOut" or
        "cubicIn" or "cubicOut" or "cubicInOut" or
        "bounceIn" or "bounceOut" or
        "springIn" or "springOut";
}
