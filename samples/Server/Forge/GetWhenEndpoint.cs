namespace Server.Forge;

/// <summary>
/// Maps one when document per example.
/// </summary>
public static class GetWhenEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        When.Shown.Map(routes);
        When.Hidden.Map(routes);
        When.HiddenStack.Map(routes);
        When.Matched.Map(routes);
        When.Default.Map(routes);
        When.PageSwitch.Map(routes);
        When.RowSwitch.Map(routes);
    }
}
