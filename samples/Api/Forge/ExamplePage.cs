using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Writes one example document. The note sits above the example, then the DSL and the app call. The document is a stack. The sample page scrolls.
/// </summary>
internal static class ExamplePage
{
    internal static IResult Serve(string version, string title, string note, string dsl, string app, ComponentNode body) =>
        Show(version, title, Content(note, dsl, app, body));

    internal static IResult Stack(string version, string title, string note, string dsl, string app, ComponentNode body) =>
        Show(version, title, Content(note, dsl, app, body));

    internal static IResult Show(string version, string title, ComponentNode page) => Ok(ForgeDsl.Document(version).Page("show", page, title));

    internal static IResult Ok(ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return Results.Ok(GetForgeResponse.From(document));
    }

    private static ComponentNode Content(string note, string dsl, string app, ComponentNode body) =>
        ExampleViews.Stack(ExampleViews.Note(note), ExampleViews.Code(dsl, app), body);
}
