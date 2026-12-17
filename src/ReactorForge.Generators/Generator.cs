namespace ReactorForge.Generators;

/// <summary>
/// Writes the client property tables from the MauiReactor assembly the client is compiling against.
/// </summary>
internal static class Generator
{
    public static int Main(string[] args)
    {
        if (args.Length is < 3 or > 5)
        {
            Usage();
            return 1;
        }

        var mode = args.Length == 5 ? args[4] : "check";
        if (args.Length >= 4 && mode is not ("check" or "update"))
        {
            Console.Error.WriteLine("The DSL mode is check or update.");
            Usage();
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
            if (args.Length >= 4)
            {
                Console.WriteLine($"DSL properties: {model.Members.Count} setters.");
                var directory = Path.GetDirectoryName(Path.GetFullPath(args[3]))!;
                var enumsPath = Path.Combine(directory, "PropertyEnums.cs");
                var catalogPath = Path.Combine(directory, "Internals", "PropertyCatalog.cs");
                var propertiesMatch = WriteDsl(args[3], DslEmitter.Write(model), mode);
                var enumsMatch = WriteDsl(enumsPath, DslEmitter.WriteEnums(model), mode);
                var catalogMatch = WriteDsl(catalogPath, DslEmitter.WriteCatalog(model), mode);
                if (!propertiesMatch || !enumsMatch || !catalogMatch)
                {
                    return 2;
                }
            }

            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static bool WriteDsl(string path, string source, string mode)
    {
        if (File.Exists(path) && string.Equals(File.ReadAllText(path), source, StringComparison.Ordinal))
        {
            return true;
        }

        if (!string.Equals(mode, "update", StringComparison.Ordinal))
        {
            Console.Error.WriteLine($"{path} differs from the MauiReactor setters. Run the generator with update.");
            return false;
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(path, source);
        Console.WriteLine($"Updated DSL properties: {path}");
        return true;
    }

    private static void Usage() =>
        Console.Error.WriteLine("Usage: ReactorForge.Generators <MauiReactor.dll> <output.cs> <references.txt> [dsl.cs] [check|update]");
}
