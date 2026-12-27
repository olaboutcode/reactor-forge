namespace ReactorForge.WebPlayground;

/// <summary>
/// Builds the playground host.
/// </summary>
public static class PlaygroundHost
{
    public static WebApplication Create(string[] args, string? url = null)
    {
        var builder = WebApplication.CreateBuilder(args);
        if (url is not null)
        {
            builder.WebHost.UseUrls(url);
        }

        builder.Services.AddSingleton<PlaygroundStore>();
        var app = builder.Build();
        app.UseDefaultFiles();
        app.UseStaticFiles();
        PlaygroundEndpoints.Map(app);
        return app;
    }
}
