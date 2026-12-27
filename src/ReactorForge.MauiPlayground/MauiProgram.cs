using MauiReactor;
using ReactorForge;

namespace ReactorForge.MauiPlayground;

/// <summary>
/// Builds the playground preview.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiReactorApp<App>(_ => { });
        builder.UseReactorForge(forge =>
        {
            PlaygroundComponents.Register(forge);
            forge.ConfigureCache(cache => cache
                .Policy(ForgeCachePolicy.CacheOnly())
                .Scope(PlaygroundDocuments.Scope)
                .Store(PlaygroundDocuments.Shared));
        });
        return builder.Build();
    }
}
