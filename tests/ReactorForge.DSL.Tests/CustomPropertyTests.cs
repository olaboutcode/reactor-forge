namespace ReactorForge.DSL.Tests;

public sealed class CustomPropertyTests
{
    [Fact]
    public void Check_accepts_a_custom_property_on_a_label()
    {
        var document = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Label(ForgeDsl.Path("title"))
                .FontSize(22)
                .Custom("caption", "New")
                .Custom("meta", ForgeDsl.Object().Set("tone", "gold")));

        ForgeDsl.Check(document);
    }

    [Fact]
    public void Check_accepts_a_custom_expression_on_a_component()
    {
        var document = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Component("badge").Custom("caption", ForgeDsl.Path("item.tag")));

        ForgeDsl.Check(document);
    }

    [Fact]
    public void Check_rejects_a_name_that_is_not_camel_case()
    {
        var document = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")).Custom("FontSize", "New"));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains("pages.home.custom.FontSize: 'FontSize' is not camelCase.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Check_rejects_an_empty_name()
    {
        var document = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")).Custom("", "New"));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains("pages.home.custom: '' is not camelCase.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Check_rejects_a_generated_name()
    {
        var document = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")).Custom("fontSize", ForgeDsl.Lit(22)));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains(
            "pages.home.custom.fontSize: 'fontSize' is a generated property on 'label'.",
            error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Check_rejects_a_screen_reader_name()
    {
        var document = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")).Custom("headingLevel", "level1"));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains(
            "pages.home.custom.headingLevel: 'headingLevel' is a generated property on 'label'.",
            error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Check_rejects_a_name_already_set_as_a_property()
    {
        var document = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Component("badge").Property("caption", "New").Custom("caption", "Old"));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains("pages.home.custom.caption: 'caption' is already a property.", error.Message, StringComparison.Ordinal);
    }
}
