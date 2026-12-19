namespace ClientApp.Resources.Styles;

/// <summary>
/// Page chrome and the Lexend type. Code examples use JetBrains Mono. A document still sets the other properties.
/// </summary>
internal sealed class ApplicationTheme : Theme
{
    internal const string FontFamily = "Lexend";

    internal const string CodeFontFamily = "JetBrains Mono";

    const string FontFile = "Lexend-Regular.ttf";

    const string CodeFontFile = "JetBrainsMono-Regular.ttf";

    internal static void RegisterFonts(IFontCollection fonts)
    {
        fonts.AddFont(FontFile, FontFamily);
        fonts.AddFont(CodeFontFile, CodeFontFamily);
    }

    internal static class TouchTarget
    {
        public const double Min = 44;

        public const double Comfortable = 48;

        public const double Large = 56;
    }

    static readonly Color OffBlack = Color.FromArgb("#1F1F1F");

    protected override void OnApply()
    {
        PageStyles.Default = _ => _
            .Padding(0)
            .BackgroundColor(IsLightTheme ? Colors.White : OffBlack);

        NavigationPageStyles.Default = _ => _
            .Set(MauiControls.NavigationPage.BarBackgroundColorProperty, IsLightTheme ? Colors.White : OffBlack)
            .Set(MauiControls.NavigationPage.BarTextColorProperty, IsLightTheme ? Colors.Black : Colors.White)
            .Set(MauiControls.NavigationPage.IconColorProperty, IsLightTheme ? Colors.Black : Colors.White);

        ButtonStyles.Default = _ => _.FontFamily(FontFamily);
        DatePickerStyles.Default = _ => _.FontFamily(FontFamily);
        EditorStyles.Default = _ => _.FontFamily(FontFamily);
        EntryStyles.Default = _ => _.FontFamily(FontFamily);
        LabelStyles.Default = _ => _.FontFamily(FontFamily);
        PickerStyles.Default = _ => _.FontFamily(FontFamily);
        RadioButtonStyles.Default = _ => _.FontFamily(FontFamily);
        SearchBarStyles.Default = _ => _.FontFamily(FontFamily);
        TimePickerStyles.Default = _ => _.FontFamily(FontFamily);
    }
}
