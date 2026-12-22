using ReactorForge.DSL;

namespace Server.Forge.Forms;

/// <summary>
/// Submit takes only the form name profile, so the snapshot is every entry id on the page.
/// </summary>
internal static class EveryField
{
    internal const string Title = "Every field";

    internal const string Note = "Submit takes only the form name profile, so the field list is omitted. The snapshot is every entry id on this page. name starts as Ada and city starts as Kigali. Editing an entry writes that id. The label mark has an id and is not an entry, so it is left out.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl
                .Entry(ForgeDsl.Path("name"))
                .Id("name")
                .Placeholder("Name"),
            ForgeDsl
                .Entry(ForgeDsl.Path("city"))
                .Id("city")
                .Placeholder("City"),
            ForgeDsl
                .Label(ForgeDsl.Lit("mark is not an entry."))
                .Id("mark"),
            ForgeDsl
                .Button(ForgeDsl.Lit("Submit profile"))
                .On("submit", ForgeDsl.Submit("profile")));
        """;

    internal const string App = """
        Forge.Submit(Submitted);

        new ForgeView()
            .Url("http://localhost:5257/forms/every-field")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/forms/every-field", () => ExamplePage.Stack(Title, Note, Dsl, App, FormData.Document, Body())).WithName("GetFormsEveryField");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
                Field(ForgeDsl.Entry(ForgeDsl.Path("name")).Id("name").Placeholder("Name")),
                Field(ForgeDsl.Entry(ForgeDsl.Path("city")).Id("city").Placeholder("City")),
                ForgeDsl
                    .Label(ForgeDsl.Lit("mark is not an entry."))
                    .FontSize(16)
                    .TextColor(ExampleViews.Muted)
                    .Id("mark"),
                ExampleViews.Button("Submit profile").On("submit", ForgeDsl.Submit("profile")))
            .Spacing(16);
    }

    private static ComponentNode Field(ComponentNode input) => ExampleViews.Field(input);
}
