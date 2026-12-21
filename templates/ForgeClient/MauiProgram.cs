using MauiReactor;
using ReactorForge;
using ReactorForge.Document;

namespace ForgeClient;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiReactorApp<App>(_ => { });
        builder.UseReactorForge(forge => forge
            .ConfigureDocumentValidator((json, document, cancellation) =>
            {
                // Host decides everything:
                // - raw ECDSA over hash
                // - JWT verification
                // - simple page-name allow-list
                // - "always true" for internal builds
                // - etc.
                cancellation.ThrowIfCancellationRequested();
                return IsAcceptable(json, document);
            }));
        return builder.Build();
    }

    /// <summary>
    /// Accepts the template's home page. Replace this with the check the host owns.
    /// </summary>
    private static bool IsAcceptable(string json, ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(json);
        ArgumentNullException.ThrowIfNull(document);
        return json.Contains("\"home\"", StringComparison.Ordinal) && document.Pages.ContainsKey("home");
    }
}
