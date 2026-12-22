using System.Text.Json;
using ReactorForge.DSL;

namespace Server.Forge;

/// <summary>
/// Writes one example document. The note sits above the example, then the DSL and the app call. An example that reads a data document shows that JSON between them. The document is a stack. The sample page scrolls.
/// </summary>
internal static class ExamplePage
{
    internal static IResult Serve(string title, string note, string dsl, string app, ComponentNode body) =>
        Show(title, Content(note, dsl, app, body));

    /// <summary>
    /// Writes one example that also shows its data documents.
    /// </summary>
    internal static IResult Serve(string title, string note, string dsl, string app, string data, ComponentNode body) =>
        Show(title, ExampleViews.Stack(ExampleViews.Note(note), ExampleViews.Code(dsl, app, data), body));

    internal static IResult Stack(string title, string note, string dsl, string app, ComponentNode body) =>
        Show(title, Content(note, dsl, app, body));

    /// <summary>
    /// Writes one stacked example that also shows its data document.
    /// </summary>
    internal static IResult Stack(string title, string note, string dsl, string app, string data, ComponentNode body) =>
        Serve(title, note, dsl, app, data, body);

    internal static IResult Show(string title, ComponentNode page) => Ok(ForgeDsl.Document().Page("show", page, title));

    internal static IResult Ok(ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return Results.Json(document, JsonSerializerOptions.Web);
    }

    private static ComponentNode Content(string note, string dsl, string app, ComponentNode body) =>
        ExampleViews.Stack(ExampleViews.Note(note), ExampleViews.Code(dsl, app), body);
}
