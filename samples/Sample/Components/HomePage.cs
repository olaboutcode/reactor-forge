namespace Sample.Components;

/// <summary>
/// The catalog, custom components, navigation examples, command examples, expression examples, when examples, template examples, state examples, property examples, url examples, form examples, layout examples, motion examples, then the async data example. A tap opens that row.
/// </summary>
internal sealed class HomePage : Component
{
    static readonly Color Ink = Color.FromArgb("#1C1C1E");

    static readonly Color Muted = Color.FromArgb("#8E8E93");

    public override VisualNode Render()
    {
        var ink = Theme.IsDarkTheme ? Colors.White : Ink;
        return ContentPage(
                "Reactor.Forge",
                ScrollView(List(ink))
                    .VerticalScrollBarVisibility(ScrollBarVisibility.Never))
            .HideNavigationBar();
    }

    private static MauiReactor.VStack List(Color ink)
    {
        return VStack(
                Heading(ink),
                Section("Catalog"),
                VStack(Rows(ink))
                    .Spacing(0),
                Section("Custom"),
                Row(
                    "badge",
                    () => Open("badge"),
                    ink),
                Examples(ink))
            .Spacing(0)
            .Padding(16);
    }

    private static MauiReactor.VStack Examples(Color ink)
    {
        return VStack(
                Documents(ink),
                Screens(ink))
            .Spacing(0);
    }

    private static MauiReactor.VStack Documents(Color ink)
    {
        return VStack(
                Section("Navigation"),
                Row(
                    "Push and sheet",
                    OpenNavigation,
                    ink),
                Section("Commands"),
                Row(
                    "All commands",
                    OpenCommands,
                    ink),
                Section("Expressions"),
                Row(
                    "All opcodes",
                    OpenExpressions,
                    ink),
                Section("When"),
                Row(
                    "Show and skip",
                    OpenWhen,
                    ink),
                Section("Templates"),
                Row(
                    "Define and Use",
                    OpenTemplates,
                    ink),
                Section("State"),
                Row(
                    "Bool, number, and a path",
                    OpenState,
                    ink),
                Section("Properties"),
                Row(
                    "Typed values and paths",
                    OpenProperties,
                    ink))
            .Spacing(0);
    }

    private static MauiReactor.VStack Screens(Color ink)
    {
        return VStack(
                Section("Urls"),
                Row(
                    "Row, relative, and sheet",
                    OpenUrls,
                    ink),
                Section("Forms"),
                Row(
                    "Every field, and completed",
                    OpenForms,
                    ink),
                Section("Layout"),
                Row(
                    "Column, span, and flags",
                    OpenLayout,
                    ink),
                Section("Motion"),
                Row(
                    "Play, reverse, and reset",
                    OpenMotion,
                    ink),
                Section("Async"),
                Row(
                    "A callback",
                    OpenAsync,
                    ink))
            .Spacing(0);
    }

    private static MauiReactor.VStack Heading(Color ink)
    {
        return VStack(
                Label("Reactor.Forge")
                    .FontSize(22)
                    .TextColor(ink),
                Label("Tap a row to render it.")
                    .FontSize(16)
                    .TextColor(Muted)
                    .Margin(
                        0,
                        8,
                        0,
                        0))
            .Spacing(0);
    }

    private static MauiReactor.Label Section(string title)
    {
        return Label(title)
            .FontSize(13)
            .TextColor(Muted)
            .Margin(
                0,
                24,
                0,
                0);
    }

    private static VisualNode[] Rows(Color ink)
    {
        var rows = new VisualNode[ComponentCatalog.Names.Length];
        for (var index = 0; index < rows.Length; index++)
        {
            var name = ComponentCatalog.Names[index];
            rows[index] = Row(
                name,
                () => Open(name),
                ink);
        }

        return rows;
    }

    private static MauiReactor.Grid Row(string title, Action open, Color ink)
    {
        return Grid(
                "44",
                "*,auto",
                Label(title)
                    .FontSize(16)
                    .TextColor(ink)
                    .VCenter(),
                Chevron()
                    .GridColumn(1)
                    .VCenter())
            .HFill()
            .BackgroundColor(Colors.Transparent)
            .OnTapped(open);
    }

    private static MauiReactor.Image Chevron() =>
        Image(PhosphorIcons.CaretRight)
            .Width(20)
            .Height(20)
            .Aspect(Aspect.AspectFit)
            .InputTransparent(inputTransparent: true);

    private static void Open(string name) =>
        PageNavigation.Push<ComponentPage, ComponentPage.ComponentPageProps>(props => props.Name = name);

    private static void OpenNavigation()
    {
        PageNavigation.Push<NavigationExample, NavigationExample.NavigationExampleProps>(props =>
            props.Page = "show");
    }

    private static void OpenCommands()
    {
        PageNavigation.Push<CommandsExample, CommandsExample.CommandsExampleProps>(props =>
            props.Page = "show");
    }

    private static void OpenExpressions() => PageNavigation.Push<ExpressionsExample>();

    private static void OpenWhen() => PageNavigation.Push<WhenExample>();

    private static void OpenTemplates() => PageNavigation.Push<TemplatesExample>();

    private static void OpenState() => PageNavigation.Push<StateExample>();

    private static void OpenProperties() => PageNavigation.Push<PropertiesExample>();

    private static void OpenUrls() => PageNavigation.Push<UrlsExample>();

    private static void OpenForms() => PageNavigation.Push<FormsExample>();

    private static void OpenLayout() => PageNavigation.Push<LayoutExample>();

    private static void OpenMotion() => PageNavigation.Push<Motion.MotionHome>();

    private static void OpenAsync() => PageNavigation.Push<AsyncExample>();
}
