using ReactorForge;

namespace ClientApp.Components.Urls;

/// <summary>
/// The sentence the host shows when a url navigate is reported.
/// </summary>
internal static class UrlText
{
    internal static string Opened(OpenUrl command)
    {
        var presentation = command.Presentation switch
        {
            Presentation.Push => " with push",
            Presentation.Sheet => " as a sheet",
            _ => "",
        };
        return "Opened " + command.Url + presentation + ".";
    }
}
