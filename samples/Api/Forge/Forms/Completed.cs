using ReactorForge.DSL;

namespace Api.Forge.Forms;

/// <summary>
/// Finish the entry to submit it. Submit names the field note, so the snapshot is only note.
/// </summary>
internal static class Completed
{
    internal const string Version = "forms-completed";

    internal const string Title = "Completed";

    internal const string Note = "This entry's id is note. note starts as Hello. Finish the entry to submit it. Submit names the field note, so the snapshot is only note.";

    internal const string Dsl = """
        ForgeDsl
            .Entry("note")
            .Id("note")
            .Placeholder("Note")
            .On("submit", ForgeDsl.Submit("note", "note"));
        """;

    internal const string App = """
        Forge.Submit(Submitted);

        new ForgeView()
            .Url("http://localhost:5257/forms/completed")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/forms/completed", () => ExamplePage.Stack(Version, Title, Note, Dsl, App, Body())).WithName("GetFormsCompleted");

    private static ComponentNode Body()
    {
        return ExampleViews.Field(
            ForgeDsl
                .Entry("note")
                .Id("note")
                .Placeholder("Note")
                .On("submit", ForgeDsl.Submit("note", "note")));
    }
}
