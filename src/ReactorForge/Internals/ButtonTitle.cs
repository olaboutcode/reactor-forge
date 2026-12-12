#if IOS || MACCATALYST
using Foundation;
using Microsoft.Maui.Platform;
using UIKit;
#endif

namespace ReactorForge.Internals;

/// <summary>
/// Puts the button caption back after the iOS handler clears it.
/// </summary>
internal static class ButtonTitle
{
    internal static void Register()
    {
#if IOS || MACCATALYST
        var mapper = Microsoft.Maui.Handlers.ButtonHandler.Mapper;
        mapper.AppendToMapping(nameof(Microsoft.Maui.IText.Text), Map);
        mapper.AppendToMapping(nameof(Microsoft.Maui.ITextStyle.TextColor), Map);
        mapper.AppendToMapping(nameof(Microsoft.Maui.IText.CharacterSpacing), Map);
        mapper.AppendToMapping(nameof(Microsoft.Maui.ITextStyle.Font), Map);
        mapper.AppendToMapping(nameof(Microsoft.Maui.IView.Background), Map);
#endif
    }

#if IOS || MACCATALYST
    private static void Map(Microsoft.Maui.Handlers.IButtonHandler handler, Microsoft.Maui.IButton view)
    {
        if (handler.PlatformView is not UIButton native || view is not Microsoft.Maui.IText text)
        {
            return;
        }

        var title = text.Text ?? string.Empty;
        var ink = Ink(view, Fill(view));
        var font = CaptionFont();
        var attributed = new NSAttributedString(title, new UIStringAttributes
        {
            ForegroundColor = ink,
            Font = font,
        });
        native.SetTitle(title, UIControlState.Normal);
        native.SetAttributedTitle(attributed, UIControlState.Normal);
        native.SetAttributedTitle(attributed, UIControlState.Highlighted);
        native.SetAttributedTitle(attributed, UIControlState.Disabled);
        native.SetTitleColor(ink, UIControlState.Normal);
        native.SetTitleColor(ink, UIControlState.Highlighted);
        native.SetTitleColor(ink, UIControlState.Disabled);
        if (native.Configuration is { } configuration)
        {
            configuration.Title = title;
            configuration.AttributedTitle = attributed;
            configuration.BaseForegroundColor = ink;
            if (Fill(view) is { } fill)
            {
                configuration.BaseBackgroundColor = fill;
            }

            native.Configuration = configuration;
        }
    }

    private static UIColor Ink(Microsoft.Maui.IButton view, UIColor? background)
    {
        var fill = background ?? Solid(255, 255, 255);
        var chosen = view is Microsoft.Maui.ITextStyle style && style.TextColor is { } color
            ? color.ToPlatform()
            : null;
        return chosen is not null && Light(chosen) != Light(fill)
            ? chosen
            : Light(fill) ? Solid(0, 0, 0) : Solid(255, 255, 255);
    }

    private static bool Light(UIColor color)
    {
        color.GetRGBA(out var red, out var green, out var blue, out _);
        var luminance = (0.2126 * (double)red) + (0.7152 * (double)green) + (0.0722 * (double)blue);
        return luminance > 0.6;
    }

    private static UIColor? Fill(Microsoft.Maui.IButton view)
    {
        return view is Microsoft.Maui.IView element
            && element.Background is Microsoft.Maui.Graphics.SolidPaint solid
            && solid.Color is { } color
            ? color.ToPlatform()
            : null;
    }

    private static UIColor Solid(byte red, byte green, byte blue) => UIColor.FromRGB(red, green, blue);

    private static UIFont CaptionFont()
    {
        return UIFont.BoldSystemFontOfSize(17)
            ?? UIFont.SystemFontOfSize(17)
            ?? throw new InvalidOperationException("The system font is missing.");
    }
#endif
}
