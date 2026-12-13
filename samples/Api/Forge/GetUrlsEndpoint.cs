namespace Api.Forge;

/// <summary>
/// Maps one url document per example.
/// </summary>
public static class GetUrlsEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.Urls.Path.Map(routes);
        global::Api.Forge.Urls.Relative.Map(routes);
        global::Api.Forge.Urls.Sheet.Map(routes);
    }
}
