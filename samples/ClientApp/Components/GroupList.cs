namespace ClientApp.Components;

/// <summary>
/// The page a group of examples opens. A long group is a list, and a row opens one example. A short group stacks its examples on this page.
/// </summary>
internal static class GroupList
{
    private static readonly Color Ink = Color.FromArgb("#1C1C1E");

    private static readonly Color Muted = Color.FromArgb("#8E8E93");

    internal static VisualNode Page(string title, VisualNode list)
        => Component.ContentPage(
                Component.Grid("auto,*", "*",
                NavigationBar.BackNavigation(title).GridRow(0),
                Component.ScrollView(list)
                .VerticalScrollBarVisibility(ScrollBarVisibility.Never)
                .VFill()
                .GridRow(1))
            )
            .HideNavigationBar();

    internal static VisualNode Examples(string title, params VisualNode[] examples)
        => Page(title, Component.VStack(examples).Spacing(0));

    internal static Color Text() => Theme.IsDarkTheme ? Colors.White : Ink;

    internal static MauiReactor.VStack List(params VisualNode[] rows)
        => Component.VStack(rows)
            .Spacing(0)
            .Padding(24, 8);

    internal static MauiReactor.Label Section(string title)
        => Component.Label(title)
            .FontSize(13)
            .TextColor(Muted)
            .Margin(0, 24, 0, 0);

    internal static MauiReactor.Grid Row(string title, Action open, Color ink)
        => Component.Grid("44", "*,auto",
                Component.Label(title)
                    .FontSize(16)
                    .TextColor(ink)
                    .VCenter(),
                Chevron()
                    .GridColumn(1)
                    .VCenter()
            )
            .HFill()
            .BackgroundColor(Colors.Transparent)
            .OnTapped(open);

    private static MauiReactor.Image Chevron()
        => Component.Image(PhosphorIcons.CaretRight)
            .Width(20)
            .Height(20)
            .Aspect(Aspect.AspectFit)
            .InputTransparent(inputTransparent: true);
}
