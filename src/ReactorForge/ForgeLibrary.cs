namespace ReactorForge;

/// <summary>
/// Marks the Reactor.Forge assembly until the server-driven UI surface is defined.
/// </summary>
static class ForgeLibrary
{
    internal const string Name = "Reactor.Forge";

    internal static string TypeName(Component component) => component.Type;
}
