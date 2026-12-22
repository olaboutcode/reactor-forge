namespace ReactorForge.Tests;

public sealed class PrototypeParseTests
{
    public PrototypeParseTests() => Forge.ClearDocuments();

    [Fact]
    public void Parse_accepts_cases_followed_by_one_default()
    {
        Forge.Parse(Document(
            "cases",
            """
            {
              "name": "collectionView",
              "items": "rows",
              "children": [
                { "name": "label", "value": "title", "case": { "eq": [ { "path": "kind" }, "article" ] } },
                { "name": "label", "value": "title", "case": { "eq": [ { "path": "kind" }, "audio" ] } },
                { "name": "label", "value": "title", "default": true }
              ]
            }
            """));
    }

    [Fact]
    public void Parse_accepts_one_child() =>
        Forge.Parse(Document(
            "one-child",
            """{ "name": "collectionView", "items": "rows", "children": [ { "name": "label" } ] }"""));

    [Fact]
    public void Parse_rejects_a_default_with_no_cases()
    {
        Reject(
            "default-only",
            """{ "name": "collectionView", "items": "rows", "children": [ { "name": "label", "default": true } ] }""",
            "pages.home: Collection 'rows' has a default and no case.");
    }

    [Fact]
    public void Parse_accepts_a_picker_without_children() =>
        Forge.Parse(Document("picker", """{ "name": "picker", "items": "cities", "value": "city" }"""));

    [Fact]
    public void Parse_rejects_a_collection_with_no_default()
    {
        Reject(
            "no-default",
            """
            {
              "name": "collectionView",
              "items": "rows",
              "children": [ { "name": "label", "case": { "eq": [ { "path": "kind" }, "article" ] } } ]
            }
            """,
            "pages.home: Collection 'rows' needs a default.");
        Reject(
            "empty",
            """{ "name": "vStack", "items": "rows" }""",
            "pages.home: Collection 'rows' needs a row.");
    }

    [Fact]
    public void Parse_rejects_a_default_that_is_not_last()
    {
        Reject(
            "not-last",
            """
            {
              "name": "collectionView",
              "items": "rows",
              "children": [
                { "name": "label", "default": true },
                { "name": "label", "case": { "eq": [ { "path": "kind" }, "article" ] } }
              ]
            }
            """,
            "pages.home: The default of 'rows' is not last.");
    }

    [Fact]
    public void Parse_rejects_more_than_one_default()
    {
        Reject(
            "two-defaults",
            """
            {
              "name": "collectionView",
              "items": "rows",
              "children": [
                { "name": "label", "default": true },
                { "name": "label", "default": true }
              ]
            }
            """,
            "pages.home: Collection 'rows' has more than one default.");
    }

    [Fact]
    public void Parse_rejects_a_prototype_that_sets_case_and_default()
    {
        Reject(
            "both",
            """
            {
              "name": "collectionView",
              "items": "rows",
              "children": [ { "name": "label", "case": { "lit": true }, "default": true } ]
            }
            """,
            "pages.home.children[0]: A prototype of 'rows' sets case and default.");
    }

    [Fact]
    public void Parse_rejects_a_prototype_with_neither_case_nor_default()
    {
        Reject(
            "neither",
            """
            {
              "name": "collectionView",
              "items": "rows",
              "children": [
                { "name": "label", "value": "title" },
                { "name": "label", "value": "title", "case": { "lit": true } },
                { "name": "label", "value": "title", "default": true }
              ]
            }
            """,
            "pages.home.children[0]: A prototype of 'rows' needs a case or a default.");
    }

    [Fact]
    public void Parse_rejects_a_prototype_that_sets_when()
    {
        Reject(
            "when",
            """
            {
              "name": "collectionView",
              "items": "rows",
              "children": [ { "name": "label", "when": { "lit": true }, "default": true } ]
            }
            """,
            "pages.home.children[0]: A prototype of 'rows' sets when.");
    }

    [Fact]
    public void Parse_rejects_case_outside_a_collection()
    {
        Reject(
            "case-page",
            """{ "name": "vStack", "children": [ { "name": "label", "case": { "lit": true } } ] }""",
            "pages.home.children[0]: case belongs to a collection child.");
    }

    [Fact]
    public void Parse_rejects_default_outside_a_collection()
    {
        Reject(
            "default-page",
            """{ "name": "label", "default": true }""",
            "pages.home: default belongs to a collection child.");
    }

    [Fact]
    public void Parse_rejects_a_repeated_case()
    {
        Reject(
            "repeat",
            """
            {
              "name": "collectionView",
              "items": "rows",
              "children": [
                { "name": "label", "case": { "eq": [ { "path": "kind" }, "article" ] } },
                { "name": "label", "case": { "eq": [ { "path": "kind" }, "article" ] } },
                { "name": "label", "default": true }
              ]
            }
            """,
            "pages.home.children[1]: Collection 'rows' repeats a case.");
    }

    [Fact]
    public void Parse_rejects_cases_that_fold_to_the_same_opcodes()
    {
        Reject(
            "folded",
            """
            {
              "name": "collectionView",
              "items": "rows",
              "children": [
                { "name": "label", "case": { "lit": true } },
                { "name": "label", "case": { "eq": [ "a", "a" ] } },
                { "name": "label", "default": true }
              ]
            }
            """,
            "pages.home.children[1]: Collection 'rows' repeats a case.");
    }

    [Fact]
    public void Parse_names_the_items_path_of_a_nested_collection()
    {
        Reject(
            "nested",
            """
            {
              "name": "vStack",
              "children": [
                {
                  "name": "collectionView",
                  "items": "feed",
                  "children": [ { "name": "label", "value": "title", "case": { "lit": true } } ]
                }
              ]
            }
            """,
            "pages.home.children[0]: Collection 'feed' needs a default.");
    }

    private static void Reject(string version, string body, string message)
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse(Document(version, body)));
        Assert.Equal(message, error.Message);
    }

    private static string Document(string version, string body) =>
        $$"""
        {
          "version": "{{version}}",
          "pages": { "home": {{body}} }
        }
        """;
}
