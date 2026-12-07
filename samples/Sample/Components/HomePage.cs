namespace Sample.Components;

/// <summary>A scrollable list of every catalog primitive. A tap opens that component.</summary>
sealed class HomePage : Component
{
    static readonly Color Ink = Color.FromArgb("#1C1C1E");

    static readonly Color Paper = Color.FromArgb("#F7F5F2");

    static readonly Color Night = Color.FromArgb("#111110");

    static readonly Color Muted = Color.FromArgb("#8E8E93");

    public override VisualNode Render()
    {
        var ink = Theme.IsDarkTheme ? Paper : Ink;
        return ContentPage(
                "Reactor.Forge",
                ScrollView(
                    VStack(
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
                                0),
                        Label("Custom")
                            .FontSize(13)
                            .TextColor(Muted)
                            .Margin(
                                0,
                                24,
                                0,
                                0),
                        Row(
                            "badge",
                            () => Open("badge"),
                            ink),
                        Label("Catalog")
                            .FontSize(13)
                            .TextColor(Muted)
                            .Margin(
                                0,
                                24,
                                0,
                                0),
                        VStack(Rows(ink))
                            .Spacing(0))
                    .Spacing(0)
                    .Padding(16))
                .VerticalScrollBarVisibility(ScrollBarVisibility.Never))
            .BackgroundColor(Theme.IsDarkTheme ? Night : Paper)
            .HideNavigationBar();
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
        PageNavigation.Push<ComponentPage, ComponentPageProps>(props => props.Name = name);
}
