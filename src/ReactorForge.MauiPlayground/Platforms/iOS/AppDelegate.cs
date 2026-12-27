using Foundation;

namespace ReactorForge.MauiPlayground;

// UIKit registers this class by the name AppDelegate.
#pragma warning disable CA1711
[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
#pragma warning restore CA1711
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
