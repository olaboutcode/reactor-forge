using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Storage;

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
        builder.Services.AddSingleton<IForgeService>(services => CreateService(forge, services));
        return builder;
    }

    private static ForgeService CreateService(ForgeBuilder forge, IServiceProvider services)
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        try
        {
            forge.ApplyClient(client);
            var settings = forge.CacheSettings;
            if (settings is null)
            {
                return new ForgeService(client, forge.DocumentValidator);
            }

            var store = settings.Resolve(services);
            var policy = settings.PolicyValue;
            if (store is null && policy.Kind != ForgeCachePolicy.CacheKind.None)
            {
                store = new ForgeFileCacheStore(System.IO.Path.Combine(FileSystem.Current.CacheDirectory, "reactor-forge"));
            }

            return new ForgeService(client, store, policy, settings.ScopeValue, TimeProvider.System, forge.DocumentValidator);
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }
}
