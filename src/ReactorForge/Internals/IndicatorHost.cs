#if IOS || MACCATALYST
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using UIKit;
#endif

namespace ReactorForge.Internals;

/// <summary>
/// Puts the indicator template on the iOS page control. A tap then selects that button.
/// </summary>
internal static class IndicatorHost
{
    internal static void Register()
    {
#if IOS || MACCATALYST
        var mapper = IndicatorViewHandler.Mapper;
        mapper.AppendToMapping(nameof(Microsoft.Maui.IIndicatorView.Count), Map);
        mapper.AppendToMapping(nameof(Microsoft.Maui.ITemplatedIndicatorView.IndicatorsLayoutOverride), Map);
#endif
    }

#if IOS || MACCATALYST
    private static void Map(IIndicatorViewHandler handler, Microsoft.Maui.IIndicatorView indicator)
    {
        var platform = handler.PlatformView;
        if (platform is null)
        {
            return;
        }

        Place(handler, indicator);
        platform.BeginInvokeOnMainThread(() => Place(handler, indicator));
    }

    private static void Place(IIndicatorViewHandler handler, Microsoft.Maui.IIndicatorView indicator)
    {
        if (handler.PlatformView is not UIView platform || platform.Handle == IntPtr.Zero || handler.MauiContext is not { } context)
        {
            return;
        }

        if (indicator is not Microsoft.Maui.ITemplatedIndicatorView templated || templated.IndicatorsLayoutOverride is not Microsoft.Maui.ILayout layout)
        {
            return;
        }

        var buttons = layout.ToPlatform(context);
        if (buttons.Superview != platform)
        {
            platform.AddSubview(buttons);
        }

        platform.BringSubviewToFront(buttons);
        buttons.UserInteractionEnabled = true;
        if (platform.Bounds.Width > 0 && platform.Bounds.Height > 0)
        {
            layout.Arrange(platform.Bounds.ToRectangle());
        }

        foreach (var child in platform.Subviews)
        {
            if (child == buttons)
            {
                continue;
            }

            child.Hidden = true;
            child.UserInteractionEnabled = false;
        }
    }
#endif
}
