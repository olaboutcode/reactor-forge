#if DEBUG
using System.Diagnostics;
#endif
using MauiReactor;
using ReactorForge;

namespace ForgeClient;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiReactorApp<App>(_ => { });
        builder.UseReactorForge(forge =>
        {
            forge
                .ConfigureClient(httpClient =>
                {
                    // Set the base address or a default header. The timeout is already 10 seconds.
                    // httpClient.Timeout = TimeSpan.FromSeconds(30); to increase the timeout!
                })
                .ConfigureCache(cache =>
                {
                    // Setup Caching policy
                    cache
                        .Policy(ForgeCachePolicy.CacheFirst());
                        // Uncomment the following line to configure a custom store.
                        // The custom store should implement IForgeCacheStore 
                        // .Store(sp => sp.GetRequiredService<SomeCustomCacheStore>());
                })
                .ConfigureTokens(tokens =>
                {
                    // Setup tokens
                    // tokens["color.ink"] = "#1C1C1E";
                    // tokens["type.body"] = "16";
                    return tokens;
                })
                .ConfigureDocumentValidator((json, document, cancellation) =>
                {
                    // Host decides everything:
                    // - raw ECDSA over hash
                    // - JWT verification
                    // - simple page-name allow-list
                    // - "always true" for internal builds
                    // - etc.
                    cancellation.ThrowIfCancellationRequested();
                    return true;
                });
#if DEBUG
            forge.ConfigureDebug(debug =>
            {
                // Write the event. Kind, reason, path, message, error, place, and cleared.
                Debug.WriteLine(debug);
            });
#endif
        });
        return builder.Build();
    }
}
