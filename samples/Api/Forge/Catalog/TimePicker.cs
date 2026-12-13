using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Time is 09:30:00. The picker is 44 tall.
/// </summary>
internal static class TimePicker
{
    internal const string Version = "catalog-time-picker";

    internal const string Title = "Time picker";

    internal const string Note = "Time is 09:30:00. The picker is 44 tall.";

    internal const string Dsl = """
        ForgeDsl
            .TimePicker(ForgeDsl.Lit(""))
            .HeightRequest(44)
            .Time("09:30:00")
            .Margin(24)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/time-picker");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/time-picker", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogTimePicker");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .TimePicker(ForgeDsl.Lit(""))
            .HeightRequest(44)
            .Time("09:30:00")
            .Margin(24)
            .VStart();
    }
}
