using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>Returns the home page and the player page.</summary>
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
            .Define(
                "prayer-card",
                ForgeDsl.VStack(
                    ForgeDsl.Label("title").Id("title").FontSize(22).TextColor("#FFFFFF"),
                    ForgeDsl.Label("author.city").FontSize(14).TextColor("#9CA3AF"))
                .On("tap", ForgeDsl.Navigate("player"))
                .Motion(ForgeDsl.Play("fade-in", target: "title")))
            .Screen(
                "home",
                ForgeDsl.Page(
                    ForgeDsl.CollectionView("prayers", ForgeDsl.Use("prayer-card"))))
            .Screen(
                "player",
                ForgeDsl.Page(
                    ForgeDsl.Label("title"),
                    ForgeDsl.Label("author.city")));
        return GetForgeResponse.From(document);
    }
}
