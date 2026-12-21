using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Server.Forge;

/// <summary>
/// Signs a document with ECDSA P-256 over the SHA-256 of its JSON. The signature is a <c>signature</c> property. Parse leaves it unread.
/// </summary>
internal static class DocumentSeal
{
    private const string Signature = "signature";

    // Sample key for this host. The app holds the matching public key. It is not a production secret.
    private const string PrivateKeyBase64 = "MIGHAgEAMBMGByqGSM49AgEGCCqGSM49AwEHBG0wawIBAQQg0TffP5h9mr2d6lm3clcEIH3TH7iAaZulFbWLVgAX+PShRANCAAQ7X3rZP9NVRljyLfqSemCFXrGGfi74EzdabPQL6sMiZU2xlA7yh09F0oIYBipjDlChsEowJw95cEJ6zfE/biSN";

    /// <summary>
    /// Adds <c>signature</c> to each JSON object that has a <c>version</c> string. A data document has no version, so it is left unchanged.
    /// </summary>
    internal static void Use(IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.Use(SignResponse);
    }

    private static async Task SignResponse(HttpContext context, RequestDelegate next)
    {
        var original = context.Response.Body;
        using var buffer = new MemoryStream();
        context.Response.Body = buffer;
        try
        {
            await next(context).ConfigureAwait(false);
            buffer.Position = 0;
            if (!IsJson(context.Response) || buffer.Length == 0)
            {
                context.Response.ContentLength = buffer.Length;
                await buffer.CopyToAsync(original, context.RequestAborted).ConfigureAwait(false);
                return;
            }

            using var reader = new StreamReader(buffer, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
            var json = await reader.ReadToEndAsync(context.RequestAborted).ConfigureAwait(false);
            var signed = SignBody(json);
            var bytes = Encoding.UTF8.GetBytes(signed);
            context.Response.ContentLength = bytes.Length;
            await original.WriteAsync(bytes, context.RequestAborted).ConfigureAwait(false);
        }
        finally
        {
            context.Response.Body = original;
        }
    }

    private static bool IsJson(HttpResponse response)
    {
        var type = response.ContentType;
        return response.StatusCode == StatusCodes.Status200OK
            && type is not null
            && type.StartsWith("application/json", StringComparison.OrdinalIgnoreCase);
    }

    private static string SignBody(string json)
    {
        JsonNode? node;
        try
        {
            node = JsonNode.Parse(json);
        }
        catch (JsonException)
        {
            return json;
        }

        if (node is not JsonObject obj || !HasVersion(obj))
        {
            return json;
        }

        obj.Remove(Signature);
        var canonical = obj.ToJsonString(JsonSerializerOptions.Web);
        obj[Signature] = Sign(canonical);
        return obj.ToJsonString(JsonSerializerOptions.Web);
    }

    private static bool HasVersion(JsonObject obj)
    {
        return obj["version"] is JsonValue version
            && version.TryGetValue<string>(out var text)
            && text.Length > 0;
    }

    private static string Sign(string canonical)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(canonical));
        using var key = ECDsa.Create();
        key.ImportPkcs8PrivateKey(Convert.FromBase64String(PrivateKeyBase64), out _);
        var signature = key.SignHash(hash, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
        return Convert.ToBase64String(signature);
    }
}
