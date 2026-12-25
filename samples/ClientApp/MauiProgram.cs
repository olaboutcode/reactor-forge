using System.Diagnostics;
using System.Text;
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
#if DEBUG
            forge.ConfigureDebug(WriteDebug);
#endif

            Badge.Register(forge);
            Indicator.Register(forge);
            Lines.Register(forge);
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

#if DEBUG
    private static void WriteDebug(ForgeDebugEvent debug) => Debug.WriteLine(Describe(debug));

    private static string Describe(ForgeDebugEvent debug)
    {
        var line = new StringBuilder();
        line.Append("Forge ").Append(debug.Kind);
        if (debug.Reason is { } reason && reason != ForgeRenderReason.None)
        {
            Append(line, reason.ToString());
        }

        Append(line, debug.Path);
        Append(line, debug.Place?.ToString());
        Append(line, debug.Cleared?.ToString());
        Append(line, debug.Message);
        if (debug.Error is { } error)
        {
            Append(line, error.GetType().Name);
        }

        return line.ToString();
    }

    private static void Append(StringBuilder line, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return;
        }

        line.Append(' ').Append(value);
    }
#endif
}
