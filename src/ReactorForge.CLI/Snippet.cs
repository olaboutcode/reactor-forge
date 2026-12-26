using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using ReactorForge.DSL;
using ForgeDocument = ReactorForge.Document.ForgeDocument;

namespace ReactorForge.CLI;

/// <summary>
/// Compiles a snippet whose value is a <see cref="ForgeDocument"/>.
/// </summary>
internal static class Snippet
{
    internal static async Task<ForgeDocument> Compile(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        var source = code.Trim();
        if (source.EndsWith(';', StringComparison.Ordinal))
        {
            source = source[..^1];
        }

        var options = ScriptOptions.Default
            .AddReferences(typeof(ForgeDocument).Assembly, typeof(ForgeDsl).Assembly)
            .AddImports("ReactorForge.DSL");
        try
        {
            return await CSharpScript.EvaluateAsync<ForgeDocument>(source, options).ConfigureAwait(false)
                ?? throw new FormatException("The snippet did not return a document.");
        }
        catch (CompilationErrorException exception)
        {
            throw new FormatException(string.Join(Environment.NewLine, exception.Diagnostics), exception);
        }
    }
}
