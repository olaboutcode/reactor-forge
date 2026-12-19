namespace Server.Forge;

/// <summary>
/// Maps one url document per example.
/// </summary>
public static class GetUrlsEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Urls.Path.Map(routes);
        Urls.Relative.Map(routes);
        Urls.Sheet.Map(routes);
    }
}
