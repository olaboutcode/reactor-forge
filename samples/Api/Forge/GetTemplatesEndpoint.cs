namespace Api.Forge;

/// <summary>
/// Maps one template document per example.
/// </summary>
public static class GetTemplatesEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.Templates.Rows.Map(routes);
        global::Api.Forge.Templates.Primitive.Map(routes);
    }
}
