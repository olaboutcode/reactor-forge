namespace ReactorForge.DSL.Tests;

public sealed class LocalLiteralTests
{
    [Fact]
    public void Check_accepts_a_string_a_bool_and_a_number()
    {
        var document = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Label(ForgeDsl.Path("title")).State("note", "A").State("ready", false).State("count", 1).State("_ok", "B"));

        ForgeDsl.Check(document);
    }

    [Fact]
    public void Check_accepts_a_bag_of_4_kb()
    {
        var document = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Label(ForgeDsl.Path("title")).State("n", new string('a', 4095)));

        ForgeDsl.Check(document);
    }

    [Fact]
    public void Check_rejects_a_dotted_key()
    {
        var document = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")).State("user.name", "A"));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains("pages.home.state: 'user.name' is not an identifier.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Check_rejects_a_bag_over_4_kb()
    {
        var document = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")).State("n", new string('a', 4096)));

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document));

        Assert.Contains("pages.home.state: The local literals are over 4 KB.", error.Message, StringComparison.Ordinal);
    }
}
