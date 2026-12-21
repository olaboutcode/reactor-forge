using MauiReactor.HotReload;
using Microsoft.Extensions.Logging;
using ReactorForge;
using ReactorForge.Motion;
using ClientApp.Components;
using ClientApp.Components.CustomComponents;
using ClientApp.Components.Expressions;

namespace ClientApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiReactorApp<App>(app =>
        {
            app.UseTheme<ApplicationTheme>();
        });
        builder.Services.AddSingleton(_ => SqliteForgeCacheStore.Create());
        builder.UseReactorForge(forge =>
        {
            forge
                .ConfigureMotion()
                .ConfigureCache(cache => cache
                    .Policy(ForgeCachePolicy.CacheFirst())
                    .Store(sp => sp.GetRequiredService<SqliteForgeCacheStore>())
                )
                .ConfigureDocumentValidator((json, document, cancellation) =>
                {
                    cancellation.ThrowIfCancellationRequested();
                    return DocumentSeal.Verify(json, document);
                });

            Badge.Register(forge);
            Indicator.Register(forge);
            TokenMap.Use(forge);
        });

#if DEBUG
        builder.UseMauiReactorHotReload();
#endif
        builder.ConfigureFonts(ApplicationTheme.RegisterFonts);

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
