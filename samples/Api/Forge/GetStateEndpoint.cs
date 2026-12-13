namespace Api.Forge;

/// <summary>
/// Maps one state document per value.
/// </summary>
public static class GetStateEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.State.Boolean.Map(routes);
        global::Api.Forge.State.Number.Map(routes);
        global::Api.Forge.State.Path.Map(routes);
    }
}
