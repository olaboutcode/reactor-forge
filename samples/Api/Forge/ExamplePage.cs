using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Writes one example document. The note sits above the example. <c>Serve</c> scrolls that page. <c>Stack</c> leaves it in a stack so a host can place several examples on one scroll.
/// </summary>
internal static class ExamplePage
{
    internal static IResult Serve(string version, string title, string note, ComponentNode body) => Show(version, title, Scroll(ExampleViews.Note(note), body));

    internal static IResult Stack(string version, string title, string note, ComponentNode body) => Show(version, title, ExampleViews.Stack(ExampleViews.Note(note), body));

    internal static IResult Show(string version, string title, ComponentNode page) => Ok(ForgeDsl.Document(version).Page("show", page, title));

    internal static IResult Ok(ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return Results.Ok(GetForgeResponse.From(document));
    }

    internal static ComponentNode Scroll(params ComponentNode[] children)
    {
        return ForgeDsl
            .ScrollView(ForgeDsl.VStack(children).Spacing(16).Padding(24).VStart())
            .VFill();
    }
}
