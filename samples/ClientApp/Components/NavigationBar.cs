namespace ClientApp.Components;

internal sealed partial class NavigationBar : Component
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
            .ColumnSpacing(16)
            .Padding(new Thickness(16, 8));
    }

    private static MauiReactor.ContentView? WrapView(VisualNode? view) =>
        view is not null ? ContentView(view).Center() : null;

    public static NavigationBar Create(string title)
    {
        return new NavigationBar()
            .TitleView(
                Label(title)
                    .FontSize(18)
                    .TextColor(Theme.IsDarkTheme ? Colors.White : Colors.Black));
    }

    public static NavigationBar BackNavigation(string title)
    {
        return new NavigationBar()
            .TitleView(
                Label(title)
                    .FontSize(18)
                    .TextColor(Theme.IsDarkTheme ? Colors.White : Colors.Black))
            .LeftView(new NavigationButton());
    }

    private sealed class NavigationButtonState
    {
        public bool IsPressed { get; set; }
    }

    private sealed class NavigationButton : Component<NavigationButtonState>
    {
        public override VisualNode Render()
        {
            return Border(
                    Image(PhosphorIcons.ArrowLeft)
                        .HeightRequest(24)
                        .WidthRequest(24)
                        .Aspect(Aspect.AspectFit)
                        .Center())
                .Stroke(Colors.LightGray.WithAlpha(.5f))
                .BackgroundColor(Colors.WhiteSmoke)
                .StrokeCornerRadius(22)
                .HeightRequest(ApplicationTheme.TouchTarget.Min)
                .WidthRequest(ApplicationTheme.TouchTarget.Min)
                .OnPointerPressed((_, _) => SetState(state => state.IsPressed = true))
                .OnPointerReleased((_, _) => SetState(state => state.IsPressed = false))
                .Scale(State.IsPressed ? 0.98 : 1.0)
                .OnTapped(() =>
                {
                    PageNavigation.Pop();
                    return Task.CompletedTask;
                });
        }
    }
}
