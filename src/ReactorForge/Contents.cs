using System.Globalization;
using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Content factories registered before the app starts.
/// An app uses these names without calling <see cref="Forge.Component"/>.
/// </summary>
internal static class Contents
{
    private static readonly Dictionary<string, Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>> BuiltIn = [with(StringComparer.Ordinal)];

    static Contents()
    {
        ButtonTitle.Register();
        BuiltIn["label"] = Label;
        BuiltIn["button"] = Button;
        BuiltIn["image"] = Image;
        BuiltIn["imageButton"] = ImageButton;
        BuiltIn["entry"] = Entry;
        BuiltIn["editor"] = Editor;
        BuiltIn["searchBar"] = SearchBar;
        BuiltIn["checkBox"] = CheckBox;
        BuiltIn["switch"] = Switch;
        BuiltIn["slider"] = Slider;
        BuiltIn["stepper"] = Stepper;
        BuiltIn["datePicker"] = DatePicker;
        BuiltIn["timePicker"] = TimePicker;
        BuiltIn["picker"] = Picker;
        BuiltIn["radioButton"] = RadioButton;
        BuiltIn["progressBar"] = ProgressBar;
        BuiltIn["boxView"] = BoxView;
        BuiltIn["activityIndicator"] = ActivityIndicator;
        BuiltIn["graphicsView"] = GraphicsView;
        BuiltIn["indicatorView"] = IndicatorView;
        BuiltIn["webView"] = WebView;
        BuiltIn["hybridWebView"] = HybridWebView;
    }

    internal static bool TryGet(string name, out Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>? factory) =>
        BuiltIn.TryGetValue(name, out factory);

    internal static string Text(JsonNode? value)
    {
        return value is not JsonValue json ? ""
            : json.TryGetValue(out string? text) && text is not null ? text
            : json.TryGetValue(out bool flag) ? flag ? "true" : "false"
            : json.TryGetValue(out double number) ? number.ToString(CultureInfo.InvariantCulture)
            : json.TryGetValue(out int whole) ? whole.ToString(CultureInfo.InvariantCulture)
            : "";
    }

    private static MauiReactor.Label Label(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.Label().Text(Text(value));

    private static MauiReactor.Button Button(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.Button().Text(Text(value));

    private static MauiReactor.Image Image(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.Image().Source(Text(value));

    private static MauiReactor.Entry Entry(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.Entry().Text(Text(value));

    private static MauiReactor.ImageButton ImageButton(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var button = Component.ImageButton();
        var source = Text(value);
        return source.Length == 0 ? button : button.Source(source);
    }

    private static MauiReactor.Editor Editor(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.Editor().Text(Text(value));

    private static MauiReactor.SearchBar SearchBar(JsonNode? value, IReadOnlyList<VisualNode> _) =>
        Component.SearchBar().Text(Text(value));

    private static MauiReactor.CheckBox CheckBox(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var box = Component.CheckBox();
        return TryFlag(value, out var flag) ? box.IsChecked(flag) : box;
    }

    private static MauiReactor.Switch Switch(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var toggle = Component.Switch();
        return TryFlag(value, out var flag) ? toggle.IsToggled(flag) : toggle;
    }

    private static MauiReactor.Slider Slider(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var slider = Component.Slider();
        return TryNumber(value, out var number) ? slider.Value(number) : slider;
    }

    private static MauiReactor.Stepper Stepper(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var stepper = Component.Stepper();
        return TryNumber(value, out var number) ? stepper.Value(number) : stepper;
    }

    private static MauiReactor.DatePicker DatePicker(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var picker = Component.DatePicker();
        return TryDate(value, out var date) ? picker.Date(date) : picker;
    }

    private static MauiReactor.TimePicker TimePicker(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var picker = Component.TimePicker();
        return TryTime(value, out var time) ? picker.Time(time) : picker;
    }

    private static MauiReactor.Picker Picker(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var picker = Component.Picker();
        var title = Text(value);
        return title.Length == 0 ? picker : picker.Title(title);
    }

    private static MauiReactor.RadioButton RadioButton(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var button = Component.RadioButton();
        var content = Text(value);
        return content.Length == 0 ? button : button.Content(content);
    }

    private static MauiReactor.ProgressBar ProgressBar(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        var bar = Component.ProgressBar();
        return TryNumber(value, out var number) ? bar.Progress(number) : bar;
    }

    private static MauiReactor.BoxView BoxView(JsonNode? value, IReadOnlyList<VisualNode> children) =>
        Component.BoxView();

    private static MauiReactor.ActivityIndicator ActivityIndicator(JsonNode? value, IReadOnlyList<VisualNode> children) =>
        Component.ActivityIndicator();

    private static MauiReactor.GraphicsView GraphicsView(JsonNode? value, IReadOnlyList<VisualNode> children) =>
        Component.GraphicsView();

    private static MauiReactor.IndicatorView IndicatorView(JsonNode? value, IReadOnlyList<VisualNode> children) =>
        Component.IndicatorView();

    private static MauiReactor.WebView WebView(JsonNode? value, IReadOnlyList<VisualNode> children) =>
        Component.WebView();

    private static MauiReactor.HybridWebView HybridWebView(JsonNode? value, IReadOnlyList<VisualNode> children) =>
        Component.HybridWebView();

    private static bool TryFlag(JsonNode? value, out bool flag)
    {
        if (value is JsonValue json && json.TryGetValue(out flag))
        {
            return true;
        }

        flag = false;
        return false;
    }

    private static bool TryNumber(JsonNode? value, out double number)
    {
        if (value is JsonValue json && json.TryGetValue(out number))
        {
            return true;
        }

        if (value is JsonValue whole && whole.TryGetValue(out int integer))
        {
            number = integer;
            return true;
        }

        number = 0;
        return false;
    }

    private static bool TryDate(JsonNode? value, out DateTime date)
    {
        if (value is JsonValue json && json.TryGetValue(out date))
        {
            return true;
        }

        date = default;
        return false;
    }

    private static bool TryTime(JsonNode? value, out TimeSpan time)
    {
        if (value is JsonValue json && json.TryGetValue(out time))
        {
            return true;
        }

        time = default;
        return false;
    }
}
