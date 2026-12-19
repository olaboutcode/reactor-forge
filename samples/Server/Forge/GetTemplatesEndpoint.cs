namespace Server.Forge;

/// <summary>
/// Maps one template document per example.
/// </summary>
public static class GetTemplatesEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Templates.Rows.Map(routes);
        Templates.Primitive.Map(routes);
    }
}
