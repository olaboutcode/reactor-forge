using MauiReactor.HotReload;
using Microsoft.Extensions.Logging;
using Sample.Components;
using Sample.Resources.Styles;

namespace Sample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiReactorApp<App>(app =>
            {
                app.UseTheme<ApplicationTheme>();
            })
#if DEBUG
            .UseMauiReactorHotReload()
#endif
            ;

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
