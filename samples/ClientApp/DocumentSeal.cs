using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ReactorForge.Document;

namespace ClientApp;

/// <summary>
/// Checks the <c>signature</c> on a document. The host signed the SHA-256 of the JSON with ECDSA P-256. Parse leaves that property unread.
/// </summary>
internal static class DocumentSeal
{
    private const string Signature = "signature";

    // The sample host's public key. The private key stays on the server.
    private const string PublicKeyBase64 = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEO1962T/TVUZY8i36knpghV6xhn4u+BM3Wmz0C+rDImVNsZQO8odPRdKCGAYqYw5QobBKMCcPeXBCes3xP24kjQ==";

    internal static bool Verify(string json, ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(json);
        ArgumentNullException.ThrowIfNull(document);
        if (JsonNode.Parse(json) is not JsonObject obj
            || obj[Signature] is not JsonValue signatureNode
            || !signatureNode.TryGetValue<string>(out var signature))
        {
            return false;
        }

        obj.Remove(Signature);
        return obj["version"] is JsonValue versionNode
            && versionNode.TryGetValue<string>(out var version)
            && string.Equals(version, document.Version, StringComparison.Ordinal)
            && VerifyHash(obj.ToJsonString(JsonSerializerOptions.Web), signature);
    }

    private static bool VerifyHash(string canonical, string signature)
    {
        byte[] signatureBytes;
        try
        {
            signatureBytes = Convert.FromBase64String(signature);
        }
        catch (FormatException)
        {
            return false;
        }

        try
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(canonical));
            using var key = ECDsa.Create();
            key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(PublicKeyBase64), out _);
            return key.VerifyHash(hash, signatureBytes, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
        }
        catch (CryptographicException)
        {
            return false;
        }
    }
}
