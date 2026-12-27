using Foundation;
using UIKit;

namespace ReactorForge.MauiPlayground;

// UIKit registers this class by the name SceneDelegate.
#pragma warning disable CA1711
/// <summary>
/// Delivers a share URL that the system opens in this app.
/// </summary>
[Register("SceneDelegate")]
public class SceneDelegate : MauiUISceneDelegate
#pragma warning restore CA1711
{
    public override bool OpenUrl(UIScene scene, NSSet<UIOpenUrlContext> urlContexts)
    {
        var handled = Deliver(urlContexts);
        return base.OpenUrl(scene, urlContexts) || handled;
    }

    public override bool ContinueUserActivity(UIScene scene, NSUserActivity userActivity)
    {
        var handled = Deliver(userActivity.WebPageUrl);
        return base.ContinueUserActivity(scene, userActivity) || handled;
    }

    private static bool Deliver(NSSet<UIOpenUrlContext> urlContexts)
    {
        var handled = false;
        foreach (var context in urlContexts)
        {
            handled |= Deliver(context.Url);
        }

        return handled;
    }

    private static bool Deliver(NSUrl? url)
    {
        if (!Uri.TryCreate(url?.AbsoluteString, UriKind.Absolute, out var uri))
        {
            return false;
        }

        PlaygroundLinks.Deliver(uri);
        return true;
    }
}
