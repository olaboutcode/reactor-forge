namespace Server.Forge;

/// <summary>
/// Maps the async document and the data document its callback reads.
/// </summary>
public static class GetAsyncEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Async.Callback.Map(routes);
    }
}
