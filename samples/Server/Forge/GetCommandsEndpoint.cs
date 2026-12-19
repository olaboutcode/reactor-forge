namespace Server.Forge;

/// <summary>
/// Maps one command document per command.
/// </summary>
public static class GetCommandsEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Commands.Navigate.Map(routes);
        Commands.Set.Map(routes);
        Commands.Submit.Map(routes);
        Commands.Popup.Map(routes);
        Commands.Intent.Map(routes);
        Commands.Back.Map(routes);
    }
}
