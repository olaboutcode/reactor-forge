using System.Text.Json;
using System.Text.Json.Nodes;
using ReactorForge.DSL;
using ForgeDocument = ReactorForge.Document.ForgeDocument;
using Forge = ReactorForge.Forge;

namespace ReactorForge.CLI;

/// <summary>
/// Reads one document, checks it, prints the JSON, and evaluates a page when data is supplied.
/// </summary>
internal static class Preview
{
    internal const string Usage = """
        Reactor.Forge.CLI <document> [--data <file>] [--page <name>]

        <document> is a JSON file, or a .cs snippet that returns a ForgeDocument.
        --data is the data JSON. --page names the page. One page is the default.
        """;

    internal static async Task<int> Run(string[] args, TextWriter output, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);
        if (!TryRead(args, out var request, out var message))
        {
            error.WriteLine(message);
            return 1;
        }

        try
        {
            var document = await Load(request.Document).ConfigureAwait(false);
            ForgeDsl.Check(document);
            output.Write(PreviewText.Json(document));
            if (request.Data is not null || request.Page is not null)
            {
                var parsed = Forge.Parse(document.ToJson());
                output.Write(PreviewReport.Values(parsed, Page(document, request.Page), Data(request.Data)));
            }

            return 0;
        }
        catch (Exception ex) when (IsReported(ex))
        {
            error.WriteLine(ex.Message);
            return 1;
        }
    }

    private static async Task<ForgeDocument> Load(string path)
    {
        var text = await File.ReadAllTextAsync(path).ConfigureAwait(false);
        return string.Equals(Path.GetExtension(path), ".cs", StringComparison.OrdinalIgnoreCase)
            ? await Snippet.Compile(text).ConfigureAwait(false)
            : JsonSerializer.Deserialize<ForgeDocument>(text, JsonSerializerOptions.Web)
                ?? throw new JsonException("A Reactor.Forge document must be a JSON object.");
    }

    private static string Page(ForgeDocument document, string? page)
    {
        return !string.IsNullOrEmpty(page)
            ? page
            : document.Pages.Count == 1
                ? document.Pages.Keys.First()
                : throw new InvalidOperationException("Name the page with --page.");
    }

    private static JsonNode? Data(string? path) =>
        path is null ? new JsonObject() : JsonNode.Parse(File.ReadAllText(path)) ?? new JsonObject();

    private static bool IsReported(Exception exception) =>
        exception is FormatException or JsonException or InvalidOperationException or IOException or ArgumentException;

    private static bool TryRead(string[] args, out Request request, out string message)
    {
        request = default;
        message = "";
        string? document = null;
        string? data = null;
        string? page = null;
        for (var index = 0; index < args.Length; index++)
        {
            var arg = args[index];
            if (Is(arg, "--data") || Is(arg, "--page"))
            {
                if (!Take(args, ref index, arg, out var value, out message))
                {
                    return false;
                }

                if (Is(arg, "--data"))
                {
                    data = value;
                }
                else
                {
                    page = value;
                }

                continue;
            }

            if (arg.StartsWith('-'))
            {
                message = "Unknown option '" + arg + "'." + Environment.NewLine + Usage;
                return false;
            }

            if (document is not null)
            {
                message = "Pass one document." + Environment.NewLine + Usage;
                return false;
            }

            document = arg;
        }

        if (document is null)
        {
            message = Usage;
            return false;
        }

        request = new Request(document, data, page);
        return true;
    }

    private static bool Take(string[] args, ref int index, string name, out string value, out string message)
    {
        if (index + 1 < args.Length && !args[index + 1].StartsWith('-'))
        {
            index++;
            value = args[index];
            message = "";
            return true;
        }

        value = "";
        message = "Missing the value for " + name + ".";
        return false;
    }

    private static bool Is(string arg, string name) => string.Equals(arg, name, StringComparison.Ordinal);

    private readonly record struct Request(string Document, string? Data, string? Page);
}
