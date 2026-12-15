using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Writes one motion document. The note sits above the DSL and the app call. The page body is a stack, so a child keeps its motion. The sample page scrolls.
/// </summary>
internal static class MotionPage
{
    internal static IResult Serve(string version, string title, string note, string dsl, string app, ComponentNode body) =>
        Results.Text(
            ForgeMotionDsl.Write(Document(version, title, MotionViews.Note(note), ExampleViews.Code(dsl, app), body)),
            "application/json");

    internal static ForgeDocument Document(string version, string title, params ComponentNode[] children)
    {
        return ForgeDsl
            .Document(version)
            .Page(
                "show",
                ForgeDsl.VStack(children).Spacing(16).Padding(16).VStart(),
                title);
    }
}
