using Microsoft.Maui.Hosting;

namespace ReactorForge;

/// <summary>
/// Registers Reactor.Forge on the Maui application builder.
/// </summary>
public static class MauiAppBuilderExtensions
{
    /// <summary>
    /// Registers Reactor.Forge and runs <paramref name="configure"/> before the app is built.
    /// The catalog primitives are already registered.
    /// </summary>
    public static MauiAppBuilder UseReactorForge(this MauiAppBuilder builder, Action<ForgeBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        configure?.Invoke(new ForgeBuilder());
        return builder;
    }
}
