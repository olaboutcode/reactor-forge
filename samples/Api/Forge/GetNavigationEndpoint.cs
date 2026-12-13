namespace Api.Forge;

/// <summary>
/// Maps one navigation document per presentation.
/// </summary>
public static class GetNavigationEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.Navigation.Push.Map(routes);
        global::Api.Forge.Navigation.Sheet.Map(routes);
    }
}
