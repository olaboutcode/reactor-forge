using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class PrototypeTests
{
    [Fact]
    public void Check_accepts_cases_followed_by_one_default()
    {
        ForgeDsl.Check(Page(ForgeDsl.CollectionView(
            ForgeDsl.Path("rows"),
            ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article")),
            ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("audio")),
            ForgeDsl.Label(ForgeDsl.Path("title")).Default())));
    }

    [Fact]
    public void Check_accepts_one_child() =>
        ForgeDsl.Check(Page(ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("title")))));

    [Fact]
    public void Check_rejects_a_default_with_no_cases()
    {
        Reject(
            ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("title")).Default()),
            "pages.home: Collection 'rows' has a default and no case.");
    }

    [Fact]
    public void Check_accepts_a_picker_without_children() =>
        ForgeDsl.Check(Page(ForgeDsl.Picker(ForgeDsl.Path("city")).Items(ForgeDsl.Path("cities"))));

    [Fact]
    public void Check_rejects_a_collection_with_no_default()
    {
        Reject(
            ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article"))),
            "pages.home: Collection 'rows' needs a default.");
        Reject(
            ForgeDsl.CollectionView(ForgeDsl.Path("rows")),
            "pages.home: Collection 'rows' needs a row.");
    }

    [Fact]
    public void Check_rejects_a_default_that_is_not_last()
    {
        Reject(
            ForgeDsl.CollectionView(
                ForgeDsl.Path("rows"),
                ForgeDsl.Label(ForgeDsl.Path("title")).Default(),
                ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article"))),
            "pages.home: The default of 'rows' is not last.");
    }

    [Fact]
    public void Check_rejects_more_than_one_default()
    {
        Reject(
            ForgeDsl.CollectionView(
                ForgeDsl.Path("rows"),
                ForgeDsl.Label(ForgeDsl.Path("title")).Default(),
                ForgeDsl.Label(ForgeDsl.Path("title")).Default()),
            "pages.home: Collection 'rows' has more than one default.");
    }

    [Fact]
    public void Check_rejects_a_prototype_that_sets_case_and_default()
    {
        Reject(
            ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article")).Default()),
            "pages.home.children[0]: A prototype of 'rows' sets case and default.");
    }

    [Fact]
    public void Check_rejects_a_prototype_with_neither_case_nor_default()
    {
        Reject(
            ForgeDsl.CollectionView(
                ForgeDsl.Path("rows"),
                ForgeDsl.Label(ForgeDsl.Path("title")),
                ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article")),
                ForgeDsl.Label(ForgeDsl.Path("title")).Default()),
            "pages.home.children[0]: A prototype of 'rows' needs a case or a default.");
    }

    [Fact]
    public void Check_rejects_a_prototype_that_sets_when()
    {
        Reject(
            ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("title")).When(Kind("article")).Default()),
            "pages.home.children[0]: A prototype of 'rows' sets when.");
    }

    [Fact]
    public void Check_rejects_case_outside_a_collection()
    {
        Reject(
            ForgeDsl.VStack(ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article"))),
            "pages.home.children[0]: case belongs to a collection child.");
    }

    [Fact]
    public void Check_rejects_default_outside_a_collection()
    {
        Reject(
            ForgeDsl.Label(ForgeDsl.Path("title")).Default(),
            "pages.home: default belongs to a collection child.");
    }

    [Fact]
    public void Check_rejects_a_repeated_case()
    {
        Reject(
            ForgeDsl.CollectionView(
                ForgeDsl.Path("rows"),
                ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article")),
                ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article")),
                ForgeDsl.Label(ForgeDsl.Path("title")).Default()),
            "pages.home.children[1]: Collection 'rows' repeats a case.");
    }

    [Fact]
    public void Check_rejects_cases_that_fold_to_the_same_opcodes()
    {
        Reject(
            ForgeDsl.CollectionView(
                ForgeDsl.Path("rows"),
                ForgeDsl.Label(ForgeDsl.Path("title")).Case(ForgeDsl.Lit(true)),
                ForgeDsl.Label(ForgeDsl.Path("title")).Case(ForgeDsl.Eq(ForgeDsl.Lit("a"), ForgeDsl.Lit("a"))),
                ForgeDsl.Label(ForgeDsl.Path("title")).Default()),
            "pages.home.children[1]: Collection 'rows' repeats a case.");
    }

    [Fact]
    public void Check_names_the_items_path_of_a_nested_collection()
    {
        Reject(
            ForgeDsl.VStack(ForgeDsl.CollectionView(ForgeDsl.Path("feed"), ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article")))),
            "pages.home.children[0]: Collection 'feed' needs a default.");
    }

    [Fact]
    public void Case_and_default_round_trip()
    {
        var choice = ForgeDsl.Label(ForgeDsl.Path("title")).Case(Kind("article"));
        var fallback = ForgeDsl.Label(ForgeDsl.Path("title")).Default();
        var choiceJson = JsonSerializer.Serialize(choice, JsonSerializerOptions.Web);
        var fallbackJson = JsonSerializer.Serialize(fallback, JsonSerializerOptions.Web);

        Assert.Contains("\"case\":{\"eq\":[{\"path\":\"kind\"},\"article\"]}", choiceJson, StringComparison.Ordinal);
        Assert.DoesNotContain("\"default\"", choiceJson, StringComparison.Ordinal);
        Assert.Contains("\"default\":true", fallbackJson, StringComparison.Ordinal);
        Assert.DoesNotContain("\"case\"", fallbackJson, StringComparison.Ordinal);

        var restored = JsonSerializer.Deserialize<ComponentNode>(choiceJson, JsonSerializerOptions.Web);
        Assert.NotNull(restored);
        Assert.True(restored.Case is Eq);
        Assert.False(restored.Default);
        var restoredDefault = JsonSerializer.Deserialize<ComponentNode>(fallbackJson, JsonSerializerOptions.Web);
        Assert.NotNull(restoredDefault);
        Assert.Null(restoredDefault.Case);
        Assert.True(restoredDefault.Default);
    }

    [Fact]
    public void Default_must_be_a_boolean()
    {
        var error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentNode>(
            """{"name":"label","default":1}""",
            JsonSerializerOptions.Web));

        Assert.Contains("default must be a boolean.", error.Message, StringComparison.Ordinal);
    }

    private static ForgeDocument Page(ComponentNode body) => ForgeDsl.Document().Page("home", body);

    private static Expr Kind(string kind) => ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit(kind));

    private static void Reject(ComponentNode body, string message)
    {
        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(Page(body)));
        Assert.Equal(message, error.Message);
    }
}
