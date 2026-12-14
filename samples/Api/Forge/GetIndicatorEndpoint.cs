namespace Api.Forge;

/// <summary>
/// Maps the indicator document.
/// </summary>
public static class GetIndicatorEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        IndicatorEndpoint.Map(routes);
    }
}
