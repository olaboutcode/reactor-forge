namespace Server.Forge;

/// <summary>
/// Maps one state document per value.
/// </summary>
public static class GetStateEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        State.Boolean.Map(routes);
        State.Number.Map(routes);
        State.Path.Map(routes);
        State.Counter.Map(routes);
    }
}
