namespace Api.Forge;

/// <summary>
/// Maps one command document per command.
/// </summary>
public static class GetCommandsEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.Commands.Navigate.Map(routes);
        global::Api.Forge.Commands.Set.Map(routes);
        global::Api.Forge.Commands.Submit.Map(routes);
        global::Api.Forge.Commands.Popup.Map(routes);
        global::Api.Forge.Commands.Back.Map(routes);
    }
}
