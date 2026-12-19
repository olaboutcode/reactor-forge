namespace ClientApp.Components;

internal static class ViewExtensions
{
    public static MauiReactor.ContentPage HideNavigationBar(this MauiReactor.ContentPage contentPage, bool hide = true)
    {
        return contentPage
            .Set(MauiControls.Shell.NavBarIsVisibleProperty, !hide)
            .HasNavigationBar(!hide);
    }
}
