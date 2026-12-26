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
        Reactor.Forge.CLI --help

        <document> is a JSON file, or a .cs snippet that returns a ForgeDocument.
        --data is the data JSON. --page names the page. One page is the default.
        """;

    internal const string Help = """
        Reactor.Forge.CLI <document> [--data <file>] [--page <name>]
        Reactor.Forge.CLI --help

        Check a document and print its JSON. Pass data to evaluate each path and opcode.

        <document>  A JSON file, or a .cs snippet that returns a ForgeDocument.
        --data      The data JSON file. A path reads that file. A path that starts with state reads the page bag. A collection child is evaluated once per row.
        --page      The page to evaluate. A document with one page uses that page.
        --help      Show this help. -h shows the same text.

        A failed check prints the message and exits with code 1.
        """;

    internal static async Task<int> Run(string[] args, TextWriter output, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);
        if (WantsHelp(args))
        {
            await output.WriteLineAsync(Help).ConfigureAwait(false);
            return 0;
        }

        if (!TryRead(args, out var request, out var message))
        {
            await error.WriteLineAsync(message).ConfigureAwait(false);
            return 1;
        }

        try
        {
            var document = await Load(request.Document).ConfigureAwait(false);
            ForgeDsl.Check(document);
            await output.WriteAsync(PreviewText.Json(document)).ConfigureAwait(false);
            if (request.Data is not null || request.Page is not null)
            {
                var parsed = Forge.Parse(document.ToJson());
                var data = await Data(request.Data).ConfigureAwait(false);
                var values = PreviewReport.Values(parsed, Page(document, request.Page), data);
                await output.WriteAsync(values).ConfigureAwait(false);
            }

            return 0;
        }
        catch (Exception ex) when (IsReported(ex))
        {
            await error.WriteLineAsync(ex.Message).ConfigureAwait(false);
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

    private static async Task<JsonNode?> Data(string? path)
    {
        return path is null
            ? new JsonObject()
            : JsonNode.Parse(await File.ReadAllTextAsync(path).ConfigureAwait(false)) ?? new JsonObject();
    }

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
        if (index + 1 < args.Length && !args[index + 1].StartsWith('-', StringComparison.Ordinal))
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

    private static bool WantsHelp(string[] args)
    {
        foreach (var arg in args)
        {
            if (Is(arg, "--help") || Is(arg, "-h"))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Is(string arg, string name) => string.Equals(arg, name, StringComparison.Ordinal);

    private readonly record struct Request(string Document, string? Data, string? Page);
}
