namespace Server.Forge;

/// <summary>
/// Maps the KeepPosition document.
/// </summary>
public static class GetKeepPositionEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        KeepPosition.Version.Map(routes);
    }
}
