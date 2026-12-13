using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Date is 2026-12-06. The picker is 44 tall.
/// </summary>
internal static class DatePicker
{
    internal const string Version = "catalog-date-picker";

    internal const string Title = "Date picker";

    internal const string Note = "Date is 2026-12-06. The picker is 44 tall.";

    internal const string Dsl = """
        ForgeDsl
            .DatePicker(ForgeDsl.Lit(""))
            .HeightRequest(44)
            .Date("2026-12-06")
            .Margin(24)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/date-picker");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/date-picker", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogDatePicker");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .DatePicker(ForgeDsl.Lit(""))
            .HeightRequest(44)
            .Date("2026-12-06")
            .Margin(24)
            .VStart();
    }
}
