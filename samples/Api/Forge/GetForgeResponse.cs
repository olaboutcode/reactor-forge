using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>The Reactor.Forge document returned by GET /forge.</summary>
public sealed record class GetForgeResponse(
    string Version,
    IReadOnlyDictionary<string, ComponentNode> Components,
    IReadOnlyDictionary<string, ComponentNode> Screens)
{
    public static GetForgeResponse From(ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return new GetForgeResponse(document.Version, document.Components, document.Screens);
    }
}
