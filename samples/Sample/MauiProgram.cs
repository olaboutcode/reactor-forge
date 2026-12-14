using MauiReactor.HotReload;
using Microsoft.Extensions.Logging;
using ReactorForge;
using ReactorForge.Motion;
using Sample.Components;
using Sample.Components.CustomComponents;

namespace Sample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        ForgeMotion.Enable();
        Badge.Register();
        Indicator.Register();
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiReactorApp<App>(app =>
        {
            app.UseTheme<ApplicationTheme>();
        });
#if DEBUG
        builder.UseMauiReactorHotReload();
#endif
        builder.ConfigureFonts(ApplicationTheme.RegisterFonts);

        builder.Services.AddSingleton<IForgeService>(_ => new ForgeService(new HttpClient { Timeout = TimeSpan.FromSeconds(10) }));

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
