namespace ClientApp.Components;

/// <summary>
/// The catalog, custom components, then one list for navigation, commands, expressions, when, templates, state, properties, urls, forms, helpers, layout, and motion. The catalog opens a list. Async and KeepPosition are each one example. A tap opens that row.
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
                Row(
                    "All primitives",
                    OpenCatalog,
                    ink),
                Section("Custom"),
                Row(
                    "badge",
                    OpenBadge,
                    ink),
                Row(
                    "indicator",
                    OpenIndicator,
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
                Section("Helpers"),
                Row(
                    "Tabs, expandable, and a form",
                    OpenHelpers,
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
                    ink),
                Section("KeepPosition"),
                Row(
                    "Scroll, focus, and index",
                    OpenKeepPosition,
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

    private static void OpenCatalog() => PageNavigation.Push<Catalog.CatalogHome>();

    private static void OpenBadge() => PageNavigation.Push<CustomComponents.BadgeExample>();

    private static void OpenIndicator() => PageNavigation.Push<CustomComponents.IndicatorExample>();

    private static void OpenNavigation() => PageNavigation.Push<Navigation.NavigationHome>();

    private static void OpenCommands() => PageNavigation.Push<Commands.CommandsHome>();

    private static void OpenExpressions() => PageNavigation.Push<Expressions.ExpressionsHome>();

    private static void OpenWhen() => PageNavigation.Push<When.WhenHome>();

    private static void OpenTemplates() => PageNavigation.Push<Templates.TemplatesHome>();

    private static void OpenState() => PageNavigation.Push<State.StateHome>();

    private static void OpenProperties() => PageNavigation.Push<Properties.PropertiesHome>();

    private static void OpenUrls() => PageNavigation.Push<Urls.UrlsHome>();

    private static void OpenForms() => PageNavigation.Push<Forms.FormsHome>();

    private static void OpenHelpers() => PageNavigation.Push<Helpers.HelpersHome>();

    private static void OpenLayout() => PageNavigation.Push<Layout.LayoutHome>();

    private static void OpenMotion() => PageNavigation.Push<Motion.MotionHome>();

    private static void OpenAsync() => PageNavigation.Push<Async.CallbackExample>();

    private static void OpenKeepPosition() => PageNavigation.Push<KeepPosition.KeepPositionExample>();
}
