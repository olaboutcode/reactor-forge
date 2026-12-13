namespace Api.Forge;

/// <summary>
/// Maps the badge document.
/// </summary>
public static class GetBadgeEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Badge.Map(routes);
    }
}
