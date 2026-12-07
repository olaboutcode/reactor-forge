using MauiReactor.HotReload;
using Microsoft.Extensions.Logging;
using ReactorForge;
using Sample.Components;
using Sample.Resources.Styles;

namespace Sample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        Badge.Register();
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiReactorApp<App>(app =>
            {
                app.UseTheme<ApplicationTheme>();
            })
#if DEBUG
            .UseMauiReactorHotReload()
#endif
            .ConfigureFonts(ApplicationTheme.RegisterFonts);

        builder.Services.AddSingleton<IForgeService>(_ => new ForgeService(new HttpClient { Timeout = TimeSpan.FromSeconds(10) }));

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
