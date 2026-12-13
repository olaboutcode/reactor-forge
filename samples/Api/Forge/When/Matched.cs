using ReactorForge.DSL;

namespace Api.Forge.When;

/// <summary>
/// The first when that is true builds the row. A child with no when matches the rows that remain.
/// </summary>
internal static class Matched
{
    internal const string Version = "when-matched";

    internal const string Title = "Matched";

    internal const string Note = "This vStack sets items to rows, so its children are prototypes. The first when that is true builds the row. A child with no when matches the rows that remain. One is kind article and uses the first child. Two is kind audio and uses the second. Three is kind other, so it uses the child with no when.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/matched", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetWhenMatched");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(
                WhenView.Text("First when. ").When(WhenView.Kind("article")),
                WhenView.Text("Second when. ").When(WhenView.Kind("audio")),
                WhenView.Text("No when. "))
            .Items("rows")
            .Spacing(8);
    }
}
