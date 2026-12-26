namespace ReactorForge.CLI.Tests;

public sealed class PreviewTests
{
    [Fact]
    public async Task Usage_prints_when_the_document_is_missing()
    {
        var (Code, _, Error) = await Run();
        Assert.Equal(1, Code);
        Assert.Contains("Reactor.Forge.CLI <document>", Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Help_describes_what_the_tool_can_do()
    {
        var (Code, Output, Error) = await Run("--help");
        Assert.Equal(0, Code);
        Assert.Equal("", Error);
        Assert.Contains("Check a document and print its JSON.", Output, StringComparison.Ordinal);
        Assert.Contains(".cs snippet", Output, StringComparison.Ordinal);
        Assert.Contains("--data", Output, StringComparison.Ordinal);
        Assert.Contains("state", Output, StringComparison.Ordinal);
        Assert.Contains("--page", Output, StringComparison.Ordinal);
        Assert.Contains("exits with code 1", Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Short_help_prints_the_same_text()
    {
        var full = await Run("--help");
        var (Code, Output, Error) = await Run("-h");
        Assert.Equal(0, Code);
        Assert.Equal("", Error);
        Assert.Equal(full.Output, Output);
    }

    [Fact]
    public async Task Check_failure_prints_the_message()
    {
        var document = Temp("check.json", """
            {
              "version": "cli-check",
              "pages": {
                "home": { "name": "state", "value": "status" }
              }
            }
            """);
        var (Code, Output, Error) = await Run(document);
        Assert.Equal(1, Code);
        Assert.Equal("pages.home: State 'status' needs a case." + Environment.NewLine, Error);
        Assert.Equal("", Output);
    }

    [Fact]
    public async Task Json_is_indented_and_values_follow_the_data()
    {
        var document = Temp("values.json", """
            {
              "version": "cli-values",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": "title" },
                    { "name": "label", "value": { "eq": [ { "path": "count" }, 1 ] } }
                  ]
                }
              }
            }
            """);
        var data = Temp("values-data.json", """{ "title": "Hello", "count": 1 }""");
        var (Code, Output, _) = await Run(document, "--data", data, "--page", "home");
        Assert.Equal(0, Code);
        Assert.Contains("\"name\": \"label\"", Output, StringComparison.Ordinal);
        Assert.Contains("pages.home.children[0].value \"Hello\"", Output, StringComparison.Ordinal);
        Assert.Contains("pages.home.children[1].value true", Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_state_path_reads_the_page_bag()
    {
        var document = Temp("bag.json", """
            {
              "version": "cli-bag",
              "pages": {
                "home": {
                  "name": "label",
                  "value": "state.mode",
                  "state": { "mode": "one" }
                }
              }
            }
            """);
        var data = Temp("bag-data.json", "{}");
        var (Code, Output, _) = await Run(document, "--data", data);
        Assert.Equal(0, Code);
        Assert.Contains("pages.home.value \"one\"", Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_row_reads_its_own_scope()
    {
        var document = Temp("rows.json", """
            {
              "version": "cli-rows",
              "pages": {
                "home": {
                  "name": "vStack",
                  "items": "rows",
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);
        var data = Temp("rows-data.json", """{ "rows": [ { "title": "One" }, { "title": "Two" } ] }""");
        var (Code, Output, _) = await Run(document, "--data", data);
        Assert.Equal(0, Code);
        Assert.Contains("pages.home.rows[0].children[0].value \"One\"", Output, StringComparison.Ordinal);
        Assert.Contains("pages.home.rows[1].children[0].value \"Two\"", Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_snippet_returns_the_document()
    {
        var snippet = Temp("home.cs", """
            ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Lit("Hello")));
            """);
        var (Code, Output, Error) = await Run(snippet);
        Assert.Equal(0, Code);
        Assert.Contains("\"lit\": \"Hello\"", Output, StringComparison.Ordinal);
        Assert.Equal("", Error);
    }

    private static async Task<(int Code, string Output, string Error)> Run(params string[] args)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var code = await Preview.Run(args, output, error).ConfigureAwait(false);
        return (code, output.ToString(), error.ToString());
    }

    private static string Temp(string name, string text)
    {
        var path = Path.Combine(Path.GetTempPath(), "reactor-forge-cli-" + Guid.NewGuid().ToString("N") + "-" + name);
        File.WriteAllText(path, text);
        return path;
    }
}
