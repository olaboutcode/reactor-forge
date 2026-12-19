namespace Server.Forge;

/// <summary>
/// Maps one layout document per example.
/// </summary>
public static class GetLayoutEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Layout.NoCells.Map(routes);
        Layout.ColumnSpan.Map(routes);
        Layout.RowSpan.Map(routes);
        Layout.Flags.Map(routes);
    }
}
