using System.Text.Json.Serialization;
using ReactorForge.DSL.Internals;

namespace ReactorForge.DSL;

/// <summary>
/// A version, its component templates, and its pages.
/// </summary>
[JsonConverter(typeof(ForgeDocumentJsonConverter))]
public sealed record class ForgeDocument(
    string Version,
    IReadOnlyDictionary<string, ComponentNode> Components,
    IReadOnlyDictionary<string, ComponentNode> Pages);
