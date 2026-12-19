namespace Server.Forge;

/// <summary>
/// Maps one navigation document per presentation.
/// </summary>
public static class GetNavigationEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Navigation.Push.Map(routes);
        Navigation.Sheet.Map(routes);
    }
}
