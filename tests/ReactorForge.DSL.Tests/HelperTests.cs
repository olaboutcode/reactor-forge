namespace ReactorForge.DSL.Tests;

public sealed class HelperTests
{
    [Fact]
    public void Check_accepts_tabs_an_expandable_and_a_form()
    {
        ForgeDsl.Check(Page(
            ForgeDsl.Tabs(
                "section",
                ForgeDsl.Tab("one", "One", ForgeDsl.Label(ForgeDsl.Lit("First"))),
                ForgeDsl.Tab("two", "Two", ForgeDsl.Label(ForgeDsl.Lit("Second"))))
            .State("section", "one")));
        ForgeDsl.Check(Page(
            ForgeDsl.Expandable("open", "Details", ForgeDsl.Label(ForgeDsl.Lit("Body")))
            .State("open", flag: false)));
        ForgeDsl.Check(Page(ForgeDsl.Form(
            "profile",
            "Save",
            ForgeDsl.Field("name", "Name"),
            ForgeDsl.Field("city", "City"))));
    }

    [Fact]
    public void Tabs_writes_buttons_and_a_state_switch()
    {
        var node = ForgeDsl.Tabs(
            "section",
            ForgeDsl.Tab("one", "One", ForgeDsl.Label(ForgeDsl.Lit("First"))),
            ForgeDsl.Tab("two", "Two", ForgeDsl.Label(ForgeDsl.Lit("Second"))));

        Assert.Equal("vStack", node.Name);
        AssertGap(node);
        var row = node.Children[0];
        Assert.Equal("hStack", row.Name);
        AssertGap(row);
        AssertCaption(row.Children[0], "One");
        AssertWrite(row.Children[0], "section", "one");
        AssertCaption(row.Children[1], "Two");
        AssertWrite(row.Children[1], "section", "two");

        var panel = node.Children[1];
        Assert.Equal("state", panel.Name);
        Assert.True(panel.Value is Path { Key: "state.section" });
        AssertCase(panel.Children[0], "one", "First");
        AssertCase(panel.Children[1], "two", "Second");
    }

    [Fact]
    public void Tabs_rejects_a_bad_key_a_missing_tab_and_a_repeat()
    {
        var missing = Assert.Throws<ArgumentNullException>(() => ForgeDsl.Tabs(null!, ForgeDsl.Tab("one", "One", ForgeDsl.Label(ForgeDsl.Lit("A")))));
        Assert.Equal("stateKey", missing.ParamName);
        var dotted = Assert.Throws<ArgumentException>(() => ForgeDsl.Tabs("state.mode", ForgeDsl.Tab("one", "One", ForgeDsl.Label(ForgeDsl.Lit("A")))));
        Assert.Equal("stateKey", dotted.ParamName);
        Assert.StartsWith("The key is not an identifier.", dotted.Message, StringComparison.Ordinal);
        var empty = Assert.Throws<ArgumentException>(() => ForgeDsl.Tabs("section"));
        Assert.Equal("tabs", empty.ParamName);
        Assert.StartsWith("Tabs needs a tab.", empty.Message, StringComparison.Ordinal);
        var repeated = Assert.Throws<ArgumentException>(() => ForgeDsl.Tabs(
            "section",
            ForgeDsl.Tab("one", "One", ForgeDsl.Label(ForgeDsl.Lit("A"))),
            ForgeDsl.Tab("one", "Also", ForgeDsl.Label(ForgeDsl.Lit("B")))));
        Assert.Equal("tabs", repeated.ParamName);
        Assert.StartsWith("Tab 'one' is repeated.", repeated.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Expandable_writes_a_toggle_and_a_true_case()
    {
        var node = ForgeDsl.Expandable("open", "Details", ForgeDsl.Label(ForgeDsl.Lit("Body")));

        Assert.Equal("vStack", node.Name);
        AssertGap(node);
        AssertCaption(node.Children[0], "Details");
        var action = Assert.Single(node.Children[0].Actions);
        Assert.Equal("tap", action.Source);
        if (action.Command is not Store store)
        {
            Assert.Fail("set");
            return;
        }

        var assignment = Assert.Single(store.Assignments);
        Assert.Equal("open", assignment.StateKey);
        Assert.True(assignment.Value is Negate { Operand: Path { Key: "state.open" } });

        var branch = node.Children[1];
        Assert.Equal("state", branch.Name);
        Assert.True(branch.Value is Path { Key: "state.open" });
        var child = Assert.Single(branch.Children);
        Assert.True(child.Case is Eq { Left: Path { Key: "state.open" }, Right: Literal flag } && flag is Flag { Value: true });
        AssertCaption(child, "Body");
    }

    [Fact]
    public void Field_writes_an_entry_and_form_adds_submit()
    {
        var field = ForgeDsl.Field("name", "Name");
        Assert.Equal("entry", field.Name);
        Assert.Equal("name", field.Id);
        Assert.True(field.Value is Path { Key: "name" });
        Assert.True(field.Properties?["placeholder"] is Literal placeholder && placeholder is Text { Value: "Name" });
        var bad = Assert.Throws<ArgumentException>(() => ForgeDsl.Field("user.name", "Name"));
        Assert.Equal("id", bad.ParamName);

        var form = ForgeDsl.Form("profile", "Save", field, ForgeDsl.Field("city", "City"));
        Assert.Equal("vStack", form.Name);
        Assert.Equal(3, form.Children.Count);
        Assert.Equal("city", form.Children[1].Id);
        var submit = Assert.Single(form.Children[2].Actions);
        Assert.Equal("submit", submit.Source);
        Assert.True(submit.Command is Submit { Form: "profile", Fields: null });
        AssertCaption(form.Children[2], "Save");

        var named = ForgeDsl.SubmitButton("Save", "profile", "name", "city");
        if (Assert.Single(named.Actions).Command is not Submit listed)
        {
            Assert.Fail("submit");
            return;
        }

        Assert.NotNull(listed.Fields);
        Assert.Equal(["name", "city"], listed.Fields);
        var none = Assert.Throws<ArgumentException>(() => ForgeDsl.Form("profile", "Save"));
        Assert.Equal("fields", none.ParamName);
    }

    private static ForgeDocument Page(ComponentNode body) => ForgeDsl.Document().Page("home", body);

    private static void AssertGap(ComponentNode node) =>
        Assert.True(node.Properties?["spacing"] is Literal spacing && spacing is Number { Value: 8 });

    private static void AssertCaption(ComponentNode node, string text) =>
        Assert.True(node.Value is Literal literal && literal is Text written && string.Equals(written.Value, text, StringComparison.Ordinal));

    private static void AssertWrite(ComponentNode node, string key, string value)
    {
        var action = Assert.Single(node.Actions);
        Assert.Equal("tap", action.Source);
        if (action.Command is not Store store)
        {
            Assert.Fail("set");
            return;
        }

        var assignment = Assert.Single(store.Assignments);
        Assert.Equal(key, assignment.StateKey);
        Assert.True(assignment.Value is Literal literal && literal is Text written && string.Equals(written.Value, value, StringComparison.Ordinal));
    }

    private static void AssertCase(ComponentNode node, string value, string text)
    {
        Assert.True(node.Case is Eq { Left: Path { Key: "state.section" }, Right: Literal match } && match is Text written && string.Equals(written.Value, value, StringComparison.Ordinal));
        AssertCaption(node, text);
    }
}
