using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class StateSwitchTests
{
    [Fact]
    public void Check_accepts_cases_without_a_default() =>
        ForgeDsl.Check(Page(ForgeDsl.State("status")
            .Case("ready", ForgeDsl.Label(ForgeDsl.Lit("Ready")))
            .Case("loading", ForgeDsl.Label(ForgeDsl.Lit("Loading")))));

    [Fact]
    public void Check_accepts_a_default_and_a_row_switch() =>
        ForgeDsl.Check(Page(ForgeDsl.VStack(
            ForgeDsl.State("status")
                .Case("ready", ForgeDsl.Label(ForgeDsl.Path("title")))
                .Default(ForgeDsl.Label(ForgeDsl.Lit("Other"))),
            ForgeDsl.CollectionView(
                ForgeDsl.Path("rows"),
                ForgeDsl.State("kind")
                    .Case("article", ForgeDsl.Label(ForgeDsl.Path("title")))
                    .Case(false, ForgeDsl.Label(ForgeDsl.Lit("Off")))
                    .Default(ForgeDsl.Label(ForgeDsl.Lit("Other")))))));

    [Fact]
    public void State_switch_round_trips_literal_cases()
    {
        ComponentNode node = ForgeDsl.State("status")
            .Case("ready", ForgeDsl.Label(ForgeDsl.Lit("Ready")))
            .Case(2, ForgeDsl.Label(ForgeDsl.Lit("Two")))
            .Case(true, ForgeDsl.Label(ForgeDsl.Lit("On")))
            .Default(ForgeDsl.Label(ForgeDsl.Lit("Other")));
        var json = JsonSerializer.Serialize(node, JsonSerializerOptions.Web);

        Assert.Contains("\"name\":\"state\"", json, StringComparison.Ordinal);
        Assert.Contains("\"value\":\"status\"", json, StringComparison.Ordinal);
        Assert.Contains("\"case\":{\"eq\":[{\"path\":\"status\"},\"ready\"]}", json, StringComparison.Ordinal);
        Assert.Contains("\"case\":{\"eq\":[{\"path\":\"status\"},2]}", json, StringComparison.Ordinal);
        Assert.Contains("\"case\":{\"eq\":[{\"path\":\"status\"},true]}", json, StringComparison.Ordinal);
        Assert.Contains("\"default\":true", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"when\"", json, StringComparison.Ordinal);

        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);
        Assert.NotNull(restored);
        Assert.Equal("state", restored.Name);
        Assert.Equal(4, restored.Children.Count);
        ForgeDsl.Check(Page(restored));
    }

    [Fact]
    public void Check_rejects_a_repeated_state_case()
    {
        Reject(
            ForgeDsl.State("status")
                .Case("ready", ForgeDsl.Label(ForgeDsl.Lit("A")))
                .Case("ready", ForgeDsl.Label(ForgeDsl.Lit("B"))),
            "pages.home.children[1]: State 'status' repeats a case.");
        Reject(
            Switch(
                ForgeDsl.Label(ForgeDsl.Lit("A")).Case(ForgeDsl.Lit(true)),
                ForgeDsl.Label(ForgeDsl.Lit("B")).Case(ForgeDsl.Eq(ForgeDsl.Lit("a"), ForgeDsl.Lit("a")))),
            "pages.home.children[1]: State 'status' repeats a case.");
    }

    [Fact]
    public void Check_rejects_a_state_switch_with_no_case()
    {
        Reject(ForgeDsl.State("status"), "pages.home: State 'status' needs a case.");
        Reject(
            ForgeDsl.State("status").Default(ForgeDsl.Label(ForgeDsl.Lit("Other"))),
            "pages.home: State 'status' has a default and no case.");
    }

    [Fact]
    public void Check_rejects_a_default_that_is_not_last()
    {
        Reject(
            ForgeDsl.State("status")
                .Default(ForgeDsl.Label(ForgeDsl.Lit("Other")))
                .Case("ready", ForgeDsl.Label(ForgeDsl.Lit("Ready"))),
            "pages.home: The default of 'status' is not last.");
        Reject(
            ForgeDsl.State("status")
                .Default(ForgeDsl.Label(ForgeDsl.Lit("One")))
                .Default(ForgeDsl.Label(ForgeDsl.Lit("Two"))),
            "pages.home: State 'status' has more than one default.");
    }

    [Fact]
    public void Check_rejects_a_branch_that_sets_when() =>
        Reject(
            ForgeDsl.State("status").Case("ready", ForgeDsl.Label(ForgeDsl.Lit("Ready")).When(ForgeDsl.Lit(true))),
            "pages.home.children[0]: A branch of 'status' sets when.");

    [Fact]
    public void Check_rejects_a_branch_with_neither_case_nor_default() =>
        Reject(
            Switch(ForgeDsl.Label(ForgeDsl.Lit("Plain")), ForgeDsl.Label(ForgeDsl.Lit("Ready")).Case(Kind("ready"))),
            "pages.home.children[0]: A branch of 'status' needs a case or a default.");

    [Fact]
    public void Check_rejects_a_branch_that_sets_case_and_default() =>
        Reject(
            Switch(ForgeDsl.Label(ForgeDsl.Lit("Ready")).Case(Kind("ready")).Default()),
            "pages.home.children[0]: A branch of 'status' sets case and default.");

    [Fact]
    public void Check_rejects_a_state_switch_that_is_not_a_path()
    {
        Reject(
            new ComponentNode
            {
                Name = "state",
                Value = ForgeDsl.Lit("status"),
                Children = [ForgeDsl.Label(ForgeDsl.Lit("Ready")).Case(Kind("ready"))],
            },
            "pages.home: A state switch reads a path.");
        ComponentNode ready = ForgeDsl.State("status").Case("ready", ForgeDsl.Label(ForgeDsl.Lit("Ready")));
        Reject(ready with { Items = ForgeDsl.Path("rows") }, "pages.home: A state switch does not repeat.");
        Reject(ready.Spacing(8), "pages.home: A state switch does not take properties.");
    }

    [Fact]
    public void State_rejects_an_empty_key()
    {
        var error = Assert.Throws<ArgumentException>(() => ForgeDsl.State(""));
        Assert.Equal("path", error.ParamName);
    }

    private static ComponentNode Switch(params ComponentNode[] children) =>
        new()
        {
            Name = "state",
            Value = ForgeDsl.Path("status"),
            Children = children,
        };

    private static ForgeDocument Page(ComponentNode body) => ForgeDsl.Document().Page("home", body);

    private static Expr Kind(string kind) => ForgeDsl.Eq(ForgeDsl.Path("status"), ForgeDsl.Lit(kind));

    private static void Reject(ComponentNode body, string message)
    {
        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(Page(body)));
        Assert.Equal(message, error.Message);
    }
}
