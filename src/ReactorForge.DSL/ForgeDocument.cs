using System.Text.Json.Serialization;

namespace ReactorForge.DSL;

/// <summary>A version, its component templates, and its screens.</summary>
[JsonConverter(typeof(ForgeDocumentJsonConverter))]
public sealed record class ForgeDocument(
    string Version,
    IReadOnlyDictionary<string, ComponentNode> Components,
    IReadOnlyDictionary<string, ComponentNode> Screens);
