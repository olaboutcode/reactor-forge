using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge.Document.Internals;

/// <summary>
/// The ordinal SHA-256 of a document payload with the <c>version</c> field removed.
/// </summary>
internal static class DocumentVersion
{
    internal static string Structure(
        IReadOnlyDictionary<string, ComponentNode> components,
        IReadOnlyDictionary<string, ComponentNode> pages)
    {
        ArgumentNullException.ThrowIfNull(components);
        ArgumentNullException.ThrowIfNull(pages);
        var root = new JsonObject();
        Add(root, "components", components);
        Add(root, "pages", pages);
        return root.ToJsonString(JsonSerializerOptions.Web);
    }

    internal static string Hash(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));
    }

    internal static string WithVersion(string version, string structure)
    {
        ArgumentException.ThrowIfNullOrEmpty(version);
        ArgumentNullException.ThrowIfNull(structure);
        return structure.Length == 0 || structure[0] != '{'
            ? throw new JsonException("A Reactor.Forge document must be a JSON object.")
            : structure.Length == 2
                ? "{\"version\":\"" + version + "\"}"
                : "{\"version\":\"" + version + "\"," + structure[1..];
    }

    private static void Add(JsonObject root, string name, IReadOnlyDictionary<string, ComponentNode> map)
    {
        if (map.Count == 0)
        {
            return;
        }

        var obj = new JsonObject();
        foreach (var entry in map)
        {
            obj[entry.Key] = JsonSerializer.SerializeToNode(entry.Value, JsonSerializerOptions.Web);
        }

        root[name] = obj;
    }
}
