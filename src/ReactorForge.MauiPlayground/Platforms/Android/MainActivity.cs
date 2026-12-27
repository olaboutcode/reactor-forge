using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;

namespace ReactorForge.MauiPlayground;

/// <summary>
/// Opens a share URL whose path starts with <c>/playground</c>.
/// </summary>
[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
[IntentFilter(
    [Intent.ActionView],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataSchemes = ["http", "https"],
    DataHost = "*",
    DataPathPrefix = "/playground")]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Deliver(Intent);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        if (intent is not null)
        {
            Intent = intent;
        }

        Deliver(intent);
    }

    private static void Deliver(Intent? intent)
    {
        if (!string.Equals(intent?.Action, Intent.ActionView, StringComparison.Ordinal) || intent?.DataString is not { } text)
        {
            return;
        }

        if (Uri.TryCreate(text, UriKind.Absolute, out var uri))
        {
            PlaygroundLinks.Deliver(uri);
        }
    }
}
