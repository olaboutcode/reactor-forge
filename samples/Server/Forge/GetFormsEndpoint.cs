namespace Server.Forge;

/// <summary>
/// Maps one form document per example.
/// </summary>
public static class GetFormsEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Forms.EveryField.Map(routes);
        Forms.Completed.Map(routes);
    }
}
