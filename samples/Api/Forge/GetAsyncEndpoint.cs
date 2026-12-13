namespace Api.Forge;

/// <summary>
/// Maps the async document and the data document its callback reads.
/// </summary>
public static class GetAsyncEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.Async.Callback.Map(routes);
    }
}
