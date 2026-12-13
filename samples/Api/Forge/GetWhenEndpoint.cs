namespace Api.Forge;

/// <summary>
/// Maps one when document per example.
/// </summary>
public static class GetWhenEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.When.Shown.Map(routes);
        global::Api.Forge.When.Hidden.Map(routes);
        global::Api.Forge.When.HiddenStack.Map(routes);
        global::Api.Forge.When.Matched.Map(routes);
        global::Api.Forge.When.Omitted.Map(routes);
    }
}
