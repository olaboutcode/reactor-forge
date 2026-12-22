using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// Writes one motion document. The note sits above the DSL and the app call. An example that reads a data document shows that JSON between them. The page body is a stack, so a child keeps its motion. The sample page scrolls.
/// </summary>
internal static class MotionPage
{
    internal static IResult Serve(string title, string note, string dsl, string app, ComponentNode body) =>
        Results.Text(
            ForgeMotionDsl.Write(Document(title, MotionViews.Note(note), ExampleViews.Code(dsl, app), body)),
            "application/json");

    /// <summary>
    /// Writes one motion example that also shows its data document.
    /// </summary>
    internal static IResult Serve(string title, string note, string dsl, string app, string data, ComponentNode body) =>
        Results.Text(
            ForgeMotionDsl.Write(Document(title, MotionViews.Note(note), ExampleViews.Code(dsl, app, data), body)),
            "application/json");

    internal static ForgeDocument Document(string title, params ComponentNode[] children)
    {
        return ForgeDsl
            .Document()
            .Page(
                "show",
                ForgeDsl.VStack(children).Spacing(16).Padding(16).VStart(),
                title);
    }
}
