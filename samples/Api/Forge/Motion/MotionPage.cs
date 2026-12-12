using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Writes one motion document. The page title is on the scroll view, so a child keeps its motion.
/// </summary>
internal static class MotionPage
{
    internal static IResult Serve(string version, string title, string note, ComponentNode body) =>
        Results.Text(ForgeMotionDsl.Write(Document(version, title, MotionViews.Note(note), body)), "application/json");

    internal static ForgeDocument Document(string version, string title, params ComponentNode[] children)
    {
        return ForgeDsl
            .Document(version)
            .Page(
                "show",
                ForgeDsl.ScrollView(ForgeDsl.VStack(children).Spacing(16).Padding(24).VStart()).VFill(),
                title);
    }
}
