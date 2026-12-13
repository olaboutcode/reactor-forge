namespace Api.Forge;

/// <summary>
/// Maps one form document per example.
/// </summary>
public static class GetFormsEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.Forms.EveryField.Map(routes);
        global::Api.Forge.Forms.Completed.Map(routes);
    }
}
