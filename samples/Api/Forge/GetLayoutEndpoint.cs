namespace Api.Forge;

/// <summary>
/// Maps one layout document per example.
/// </summary>
public static class GetLayoutEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.Layout.NoCells.Map(routes);
        global::Api.Forge.Layout.ColumnSpan.Map(routes);
        global::Api.Forge.Layout.RowSpan.Map(routes);
        global::Api.Forge.Layout.Flags.Map(routes);
    }
}
