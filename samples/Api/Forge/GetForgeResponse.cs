using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// A Reactor.Forge document returned for one catalog primitive.
/// </summary>
public sealed record class GetForgeResponse(
    string Version,
    IReadOnlyDictionary<string, ComponentNode> Components,
    IReadOnlyDictionary<string, ComponentNode> Pages)
{
    public static GetForgeResponse From(ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return new GetForgeResponse(
            document.Version,
            document.Components,
            document.Pages);
    }
}
