namespace Server.Forge;

/// <summary>
/// Maps one helper document per example.
/// </summary>
public static class GetHelpersEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Helpers.Tabs.Map(routes);
        Helpers.Expandable.Map(routes);
        Helpers.Form.Map(routes);
    }
}
