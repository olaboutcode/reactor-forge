namespace Sample.Components;

sealed class App : Component
{
    protected override void OnMounted()
    {
        if (MauiControls.Application.Current is { } application)
        {
            application.UserAppTheme = AppTheme.Dark;
        }
    }

    public override VisualNode Render() => new HomePage();
}
