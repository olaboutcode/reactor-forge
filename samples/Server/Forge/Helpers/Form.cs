using ReactorForge.DSL;

namespace Server.Forge.Helpers;

/// <summary>
/// Field writes an entry. Form stacks the entries and a submit button.
/// </summary>
internal static class Form
{
    internal const string Title = "Form";

    internal const string Note = "Field writes an entry whose id is the path. Form stacks those entries and a submit button. Submit names the form profile and omits the field list, so the snapshot is every entry id. name starts as Ada and city starts as Kigali.";

    internal const string Dsl = """
        ForgeDsl
            .Form(
                "profile",
                "Save",
                ForgeDsl.Field("name", "Name"),
                ForgeDsl.Field("city", "City"))
            .Spacing(16);
        """;

    internal const string App = """
        Forge.Submit(Submitted);

        new ForgeView()
            .Url("http://localhost:5257/helpers/form")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/helpers/form", () => ExamplePage.Serve(Title, Note, Dsl, App, Forms.FormData.Document, Body())).WithName("GetHelpersForm");

    private static ComponentNode Body() =>
        ForgeDsl
            .Form(
                "profile",
                "Save",
                ForgeDsl.Field("name", "Name"),
                ForgeDsl.Field("city", "City"))
            .Spacing(16);
}
