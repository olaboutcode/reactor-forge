namespace ReactorForge.CLI;

/// <summary>
/// Checks a document and evaluates it against data.
/// </summary>
internal static class Program
{
    private static Task<int> Main(string[] args) => Preview.Run(args, Console.Out, Console.Error);
}
