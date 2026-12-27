using ReactorForge;

namespace ReactorForge.MauiPlayground;

/// <summary>
/// Registers components this playground adds.
/// The first version adds none.
/// </summary>
internal static class PlaygroundComponents
{
    internal static void Register(ForgeBuilder forge) => ArgumentNullException.ThrowIfNull(forge);
}
