namespace ClientApp.Components.Catalog;

/// <summary>
/// The catalog primitives. Each row opens that primitive.
/// </summary>
internal sealed class CatalogHome : Component
{
    public override VisualNode Render()
    {
        var ink = GroupList.Text();
        return GroupList.Page("Catalog", GroupList.List([..Layout(ink), ..Lists(ink), ..Controls(ink)]));
    }

    private static VisualNode[] Layout(Color ink)
        =>
        [
            GroupList.Section("Layout"),
            GroupList.Row("Vertical stack", () => PageNavigation.Push<VStackExample>(), ink),
            GroupList.Row("Horizontal stack", () => PageNavigation.Push<HStackExample>(), ink),
            GroupList.Row("Grid", () => PageNavigation.Push<GridExample>(), ink),
            GroupList.Row("Scroll view", () => PageNavigation.Push<ScrollViewExample>(), ink),
            GroupList.Row("Vertical scroll", () => PageNavigation.Push<VScrollViewExample>(), ink),
            GroupList.Row("Horizontal scroll", () => PageNavigation.Push<HScrollViewExample>(), ink),
            GroupList.Row("Border", () => PageNavigation.Push<BorderExample>(), ink),
            GroupList.Row("Content view", () => PageNavigation.Push<ContentViewExample>(), ink),
            GroupList.Row("Absolute layout", () => PageNavigation.Push<AbsoluteLayoutExample>(), ink),
            GroupList.Row("Flex layout", () => PageNavigation.Push<FlexLayoutExample>(), ink),
            GroupList.Row("Refresh view", () => PageNavigation.Push<RefreshViewExample>(), ink),
        ];

    private static VisualNode[] Lists(Color ink)
        =>
        [
            GroupList.Section("Lists"),
            GroupList.Row("Collection view", () => PageNavigation.Push<CollectionViewExample>(), ink),
            GroupList.Row("Key", () => PageNavigation.Push<KeyExample>(), ink),
            GroupList.Row("Carousel view", () => PageNavigation.Push<CarouselViewExample>(), ink),
        ];

    private static VisualNode[] Controls(Color ink)
        =>
        [
            GroupList.Section("Controls"),
            GroupList.Row("Label", () => PageNavigation.Push<LabelExample>(), ink),
            GroupList.Row("Button", () => PageNavigation.Push<ButtonExample>(), ink),
            GroupList.Row("Image", () => PageNavigation.Push<ImageExample>(), ink),
            GroupList.Row("Image button", () => PageNavigation.Push<ImageButtonExample>(), ink),
            GroupList.Row("Entry", () => PageNavigation.Push<EntryExample>(), ink),
            GroupList.Row("Editor", () => PageNavigation.Push<EditorExample>(), ink),
            GroupList.Row("Search bar", () => PageNavigation.Push<SearchBarExample>(), ink),
            GroupList.Row("Check box", () => PageNavigation.Push<CheckBoxExample>(), ink),
            GroupList.Row("Switch", () => PageNavigation.Push<SwitchExample>(), ink),
            GroupList.Row("Slider", () => PageNavigation.Push<SliderExample>(), ink),
            GroupList.Row("Stepper", () => PageNavigation.Push<StepperExample>(), ink),
            GroupList.Row("Date picker", () => PageNavigation.Push<DatePickerExample>(), ink),
            GroupList.Row("Time picker", () => PageNavigation.Push<TimePickerExample>(), ink),
            GroupList.Row("Picker", () => PageNavigation.Push<PickerExample>(), ink),
            GroupList.Row("Radio button", () => PageNavigation.Push<RadioButtonExample>(), ink),
            GroupList.Row("Progress bar", () => PageNavigation.Push<ProgressBarExample>(), ink),
            GroupList.Row("Box view", () => PageNavigation.Push<BoxViewExample>(), ink),
            GroupList.Row("Activity indicator", () => PageNavigation.Push<ActivityIndicatorExample>(), ink),
            GroupList.Row("Indicator view", () => PageNavigation.Push<IndicatorViewExample>(), ink),
        ];
}
