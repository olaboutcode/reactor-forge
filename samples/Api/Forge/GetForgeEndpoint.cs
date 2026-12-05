using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>Returns the sample document.</summary>
public static class GetForgeEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/forge", Handle).WithName("GetForge");
    }

    private static GetForgeResponse Handle([AsParameters] GetForgeRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var document = ForgeDsl.Document("2026-12-04.1")
            .Define("title", ForgeDsl.Label("document.title").Center())
            .Screen("home", ForgeDsl.Page(ForgeDsl.Use("title")));
        return GetForgeResponse.From(document);
    }
}
