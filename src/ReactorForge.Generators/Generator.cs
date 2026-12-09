namespace ReactorForge.Generators;

/// <summary>
/// Writes the client property tables from the MauiReactor assembly the client is compiling against.
/// </summary>
internal static class Generator
{
    public static int Main(string[] args)
    {
        if (args.Length != 3)
        {
            Console.Error.WriteLine("Usage: ReactorForge.Generators <MauiReactor.dll> <output.cs> <references.txt>");
            return 1;
        }

        try
        {
            var references = File.ReadAllLines(args[2]);
            var model = Catalog.Build(args[0], references);
            var source = Emitter.Write(model);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[1]))!);
            File.WriteAllText(args[1], source);
            Console.WriteLine($"Property tables: {model.Tables.Count} primitives, {model.Tables.Sum(table => table.Properties.Count)} properties.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }
}
