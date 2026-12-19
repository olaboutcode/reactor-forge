namespace ClientApp.Components.Properties;

/// <summary>
/// Typed values and paths. Each row opens that property.
/// </summary>
internal sealed class PropertiesHome : Component
{
    public override VisualNode Render()
    {
        var ink = GroupList.Text();
        return GroupList.Page(
            "Properties",
            GroupList.List(
                GroupList.Section("Value"),
                GroupList.Row("Font size", () => PageNavigation.Push<FontSizeExample>(), ink),
                GroupList.Row("Text color", () => PageNavigation.Push<TextColorExample>(), ink),
                GroupList.Row("Is visible", () => PageNavigation.Push<IsVisibleExample>(), ink),
                GroupList.Row("Corner radius", () => PageNavigation.Push<CornerRadiusExample>(), ink),
                GroupList.Section("Items"),
                GroupList.Row("Picker", () => PageNavigation.Push<PickerExample>(), ink),
                GroupList.Row("Collection", () => PageNavigation.Push<CollectionExample>(), ink),
                GroupList.Row("Empty", () => PageNavigation.Push<EmptyExample>(), ink),
                GroupList.Row("Items layout", () => PageNavigation.Push<ItemsLayoutExample>(), ink),
                GroupList.Section("Drawing"),
                GroupList.Row("Indicator", () => PageNavigation.Push<IndicatorExample>(), ink),
                GroupList.Row("Stroke", () => PageNavigation.Push<StrokeExample>(), ink),
                GroupList.Row("Clip", () => PageNavigation.Push<ClipExample>(), ink),
                GroupList.Row("Content layout", () => PageNavigation.Push<ContentLayoutExample>(), ink),
                GroupList.Row("Safe area", () => PageNavigation.Push<SafeAreaExample>(), ink),
                GroupList.Section("Reading"),
                GroupList.Row("Heading", () => PageNavigation.Push<HeadingExample>(), ink)));
    }
}
