namespace Sample.Components;

sealed partial class NavigationBar : Component
{
    [Prop]
    private VisualNode? _leftView;

    [Prop]
    private VisualNode? _titleView;

    [Prop]
    private VisualNode? _rightView;

    [Prop]
    private VisualNode? _searchInput;

    public override VisualNode Render()
    {
        var grid = _searchInput is not null
            ? Grid(
                "*",
                "auto,*",
                WrapView(_leftView)?.GridColumn(0),
                WrapView(_searchInput)?.HFill()?.VCenter()?.GridColumn(1))
            : Grid(
                "*",
                "auto,*,auto",
                WrapView(_leftView)?.GridColumn(0),
                WrapView(_titleView)?.GridColumn(1),
                WrapView(_rightView)?.GridColumn(2));

        return grid
            .BackgroundColor(Colors.Transparent)
            .ColumnSpacing(Spacing.Medium)
            .Padding(new Thickness(Spacing.Medium, Spacing.Small));
    }

    private static MauiReactor.ContentView? WrapView(VisualNode? view) =>
        view is not null ? ContentView(view).Center() : null;

    public static NavigationBar Create(string title)
    {
        return new NavigationBar()
            .TitleView(
                Label(title)
                    .FontSize(FontSizing.Title));
    }

    public static NavigationBar BackNavigation(string title)
    {
        return new NavigationBar()
            .TitleView(
                Label(title)
                    .FontSize(FontSizing.Title))
            .LeftView(
                CustomButton
                    .BackNavButton()
                    .OnTapped(() =>
                    {
                        PageNavigation.Pop();
                        return Task.CompletedTask;
                    }));
    }
}
