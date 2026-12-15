using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;

namespace ReactorForge;

/// <summary>
/// Registers Reactor.Forge on the Maui application builder.
/// </summary>
public static class MauiAppBuilderExtensions
{
    /// <summary>
    /// Registers Reactor.Forge, including one <see cref="IForgeService"/>, and runs <paramref name="configure"/> before the app is built.
    /// The catalog primitives are already registered. The client times out after 10 seconds.
    /// </summary>
    public static MauiAppBuilder UseReactorForge(this MauiAppBuilder builder, Action<ForgeBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var forge = new ForgeBuilder();
        configure?.Invoke(forge);
        builder.Services.AddSingleton<IForgeService>(_ => CreateService(forge));
        return builder;
    }

    private static ForgeService CreateService(ForgeBuilder forge)
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        try
        {
            forge.ApplyClient(client);
            return new ForgeService(client);
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }
}
