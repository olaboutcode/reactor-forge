using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the command document.
/// Each page shows one command: Navigate, Set, Submit, Popup, and Back.
/// </summary>
public static class GetCommandsEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Primary = "#512BD4";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/commands", Handle).WithName("GetCommands");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(CommandsDocument()));

    private static ForgeDocument CommandsDocument()
    {
        return ForgeDsl
            .Document("commands")
            .Page(
                "show",
                Menu(),
                "Commands")
            .Page(
                "navigate",
                NavigatePage(),
                "Navigate")
            .Page(
                "arrived",
                ArrivedPage(),
                "Arrived")
            .Page(
                "set",
                SetPage(),
                "Set")
            .Page(
                "submit",
                SubmitPage(),
                "Submit")
            .Page(
                "popup",
                PopupPage(),
                "Popup");
    }

    private static ComponentNode Menu()
    {
        return Stack(
            Note("Navigate, Set, Submit, Popup, and Back."),
            Button("Navigate").On("tap", ForgeDsl.Navigate("navigate")),
            Button("Set").On("tap", ForgeDsl.Navigate("set")),
            Button("Submit").On("tap", ForgeDsl.Navigate("submit")),
            Button("Popup").On("tap", ForgeDsl.Navigate("popup")),
            Button("Back").On("tap", ForgeDsl.Back()));
    }

    private static ComponentNode NavigatePage()
    {
        return Stack(
            Note("Navigate opens a page in this document, or a url. The host performs it."),
            Button("Open arrived").On("tap", ForgeDsl.Navigate("arrived")),
            Button("Open a url").On("tap", ForgeDsl.Navigate(ForgeDsl.Lit("https://example.com/commands"))),
            Button("Back").On("tap", ForgeDsl.Back()));
    }

    private static ComponentNode ArrivedPage()
    {
        return Stack(
            Note("Navigate opened this page."),
            Button("Back").On("tap", ForgeDsl.Back()));
    }

    private static ComponentNode SetPage()
    {
        return Stack(
                Note("Set writes ready. The label reads state.ready."),
                Value("state.ready"),
                Button("Set ready").On("tap", ForgeDsl.Set("ready", ForgeDsl.Lit("On"))),
                Button("Back").On("tap", ForgeDsl.Back()))
            .State("ready", "Off");
    }

    private static ComponentNode SubmitPage()
    {
        return Stack(
                Note("Submit sends greeting. The entry id is that key, and the label reads it."),
                Value("state.greeting"),
                Field(
                    ForgeDsl
                        .Entry("greeting")
                        .Id("greeting")
                        .Placeholder("Greeting")),
                Button("Submit").On("submit", ForgeDsl.Submit("greeting", "greeting")),
                Button("Back").On("tap", ForgeDsl.Back()))
            .State("greeting", "");
    }

    private static ComponentNode PopupPage()
    {
        return Stack(
            Note("Popup names confirm. The host is told, and this build does not open it."),
            Button("Open confirm").On("tap", ForgeDsl.Popup("confirm")),
            Button("Back").On("tap", ForgeDsl.Back()));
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

    private static ComponentNode Value(string path)
    {
        return ForgeDsl
            .Label(path)
            .FontSize(22)
            .TextColor(Ink);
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

    private static ComponentNode Note(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Muted);
    }
}
