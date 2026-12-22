using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Formats when, clock, price, ratio, days, and visits in the app's current culture.
/// </summary>
internal static class Format
{
    internal const string Title = "Format";

    internal const string Note = "Formats a value in the app's current culture. when is the text 2024-03-15. clock is the text 13:45:00. price is the number 12.5, and the currency code is USD. ratio is the number 0.5, and a percent treats 1 as 100%. days is the number 1, so the word is day. visits is the number 5, so the word is days.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("when"), FormatStyle.Date)),
            ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("clock"), FormatStyle.Time)),
            ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("price"), FormatStyle.Number)),
            ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("price"), FormatStyle.Currency, ForgeDsl.Lit("USD"))),
            ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("ratio"), FormatStyle.Percent)),
            ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("days"), FormatStyle.Count, ForgeDsl.Lit("day"), ForgeDsl.Lit("days"))),
            ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("visits"), FormatStyle.Count, ForgeDsl.Lit("day"), ForgeDsl.Lit("days"))));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/format")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/format", () => ExamplePage.Serve(Title, Note, Dsl, App, ExpressionData.Document, Body())).WithName("GetExpressionsFormat");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
                Line("date", ForgeDsl.Format(ForgeDsl.Path("when"), FormatStyle.Date)),
                Line("time", ForgeDsl.Format(ForgeDsl.Path("clock"), FormatStyle.Time)),
                Line("number", ForgeDsl.Format(ForgeDsl.Path("price"), FormatStyle.Number)),
                Line("currency", ForgeDsl.Format(ForgeDsl.Path("price"), FormatStyle.Currency, ForgeDsl.Lit("USD"))),
                Line("percent", ForgeDsl.Format(ForgeDsl.Path("ratio"), FormatStyle.Percent)),
                Line("count days", ForgeDsl.Format(ForgeDsl.Path("days"), FormatStyle.Count, ForgeDsl.Lit("day"), ForgeDsl.Lit("days"))),
                Line("count visits", ForgeDsl.Format(ForgeDsl.Path("visits"), FormatStyle.Count, ForgeDsl.Lit("day"), ForgeDsl.Lit("days"))))
            .Spacing(16);
    }

    private static ComponentNode Line(string caption, Expr value)
    {
        return ForgeDsl
            .VStack(
                ForgeDsl.Label(ForgeDsl.Lit(caption)).FontSize(13).TextColor(ExampleViews.Muted),
                ForgeDsl.Label(value).FontSize(22).TextColor(ExampleViews.Ink))
            .Spacing(2);
    }
}
