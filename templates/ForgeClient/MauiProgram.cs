using MauiReactor;
using ReactorForge;

namespace ForgeClient;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiReactorApp<App>(_ => { });
        builder.UseReactorForge();
        return builder.Build();
    }
}
