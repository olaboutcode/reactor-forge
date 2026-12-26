namespace ReactorForge.DSL;

/// <summary>
/// One tab. The value is the state literal and the caption is the button text.
/// </summary>
public sealed class Tab
{
    private Tab(string value, string caption, ComponentNode content)
    {
        Value = value;
        Caption = caption;
        Content = content;
    }

    internal string Value { get; }

    internal string Caption { get; }

    internal ComponentNode Content { get; }

    internal static Tab Create(string value, string caption, ComponentNode content) =>
        new(value, caption, content);
}
