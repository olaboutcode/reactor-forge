using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using ReactorForge.Document.Internals;

namespace ReactorForge.Document;

/// <summary>
/// The components and pages of one document. <see cref="Version"/> is the ordinal SHA-256 of that structure. A payload keeps the version it carried.
/// </summary>
[JsonConverter(typeof(ForgeDocumentJsonConverter))]
public sealed record class ForgeDocument(
    IReadOnlyDictionary<string, ComponentNode> Components,
    IReadOnlyDictionary<string, ComponentNode> Pages)
{
    // A with copy is a new instance, so it does not reuse this memo.
    private static readonly ConditionalWeakTable<ForgeDocument, VersionCache> Caches = [];

    /// <summary>
    /// The ordinal SHA-256 hex of the components and pages. A payload keeps the version it carried.
    /// </summary>
    public string Version
    {
        get
        {
            if (AssignedVersion is not null)
            {
                return AssignedVersion;
            }

            var cache = Caches.GetOrCreateValue(this);
            if (cache.Hash is not null)
            {
                return cache.Hash;
            }

            var structure = cache.Structure ??= DocumentVersion.Structure(Components, Pages);
            return cache.Hash = DocumentVersion.Hash(structure);
        }
    }

    /// <summary>
    /// The version a payload carried. Authoring leaves this empty, so <see cref="Version"/> follows the structure.
    /// </summary>
    internal string? AssignedVersion { get; init; }

    internal string StructureJson()
    {
        var cache = Caches.GetOrCreateValue(this);
        return cache.Structure ??= DocumentVersion.Structure(Components, Pages);
    }

    internal string ToJson() => DocumentVersion.WithVersion(Version, StructureJson());

    private sealed class VersionCache
    {
        internal string? Structure;
        internal string? Hash;
    }
}
