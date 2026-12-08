using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the form document.
/// Submit with only the form name sends every entry id.
/// An entry calls Submit when it is completed, and that call names one field.
/// </summary>
public static class GetFormsEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Primary = "#512BD4";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/forms", Handle).WithName("GetForms");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(FormsDocument()));

    private static ForgeDocument FormsDocument()
    {
        return ForgeDsl
            .Document("forms")
            .Page(
                "show",
                Page(),
                "Forms");
    }

    private static ComponentNode Page()
    {
        return ForgeDsl
            .ScrollView(Body())
            .VFill();
    }

    private static ComponentNode Body()
    {
        return Stack(
            Heading("Every entry"),
            Note("Submit takes only the form name profile, so the field list is omitted. The snapshot is every entry id on this page. name starts as Ada, city starts as Kigali, and note starts as Hello. Editing an entry writes that id. The label mark has an id and is not an entry, so it is left out."),
            Name(),
            City(),
            Mark(),
            Button("Submit profile").On("submit", ForgeDsl.Submit("profile")),
            Heading("Completed"),
            Note("This entry's id is note. Finish the entry to submit it. Submit names the field note, so the snapshot is only note."),
            NoteEntry());
    }

    private static ComponentNode Name()
    {
        return Field(
            ForgeDsl
                .Entry("name")
                .Id("name")
                .Placeholder("Name"));
    }

    private static ComponentNode City()
    {
        return Field(
            ForgeDsl
                .Entry("city")
                .Id("city")
                .Placeholder("City"));
    }

    private static ComponentNode NoteEntry()
    {
        return Field(
            ForgeDsl
                .Entry("note")
                .Id("note")
                .Placeholder("Note")
                .On("submit", ForgeDsl.Submit("note", "note")));
    }

    private static ComponentNode Mark()
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit("mark is not an entry."))
            .FontSize(16)
            .TextColor(Muted)
            .Id("mark");
    }

    private static ComponentNode Field(ComponentNode input)
    {
        return ForgeDsl
            .Border(input)
            .Stroke(Muted)
            .StrokeThickness(1)
            .StrokeCornerRadius(8)
            .Padding(12, 8)
            .BackgroundColor("#FFFFFF")
            .VStart();
    }

    private static ComponentNode Stack(params ComponentNode[] children)
    {
        return ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .VStart();
    }

    private static ComponentNode Button(string caption)
    {
        return ForgeDsl
            .Button(ForgeDsl.Lit(caption))
            .TextColor("#FFFFFF")
            .BackgroundColor(Primary)
            .MinimumHeightRequest(44)
            .CornerRadius(12);
    }

    private static ComponentNode Heading(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Ink);
    }

    private static ComponentNode Note(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Muted);
    }
}
