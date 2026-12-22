namespace ReactorForge.DSL;

/// <summary>
/// Primitive factories. A value is an expression. <see cref="ForgeDsl.Path"/> reads the data document. <see cref="ForgeDsl.Lit(string)"/> writes characters.
/// </summary>
public static partial class ForgeDsl
{
    public static ComponentNode VStack(params ComponentNode[] children) => Layout("vStack", children);

    public static ComponentNode HStack(params ComponentNode[] children) => Layout("hStack", children);

    public static ComponentNode Grid(params ComponentNode[] children) => Layout("grid", children);

    public static ComponentNode ScrollView(params ComponentNode[] children) => Layout("scrollView", children);

    public static ComponentNode VScrollView(params ComponentNode[] children) => Layout("vScrollView", children);

    public static ComponentNode HScrollView(params ComponentNode[] children) => Layout("hScrollView", children);

    public static ComponentNode Border(params ComponentNode[] children) => Layout("border", children);

    public static ComponentNode ContentView(params ComponentNode[] children) => Layout("contentView", children);

    public static ComponentNode AbsoluteLayout(params ComponentNode[] children) => Layout("absoluteLayout", children);

    public static ComponentNode FlexLayout(params ComponentNode[] children) => Layout("flexLayout", children);

    public static ComponentNode RefreshView(params ComponentNode[] children) => Layout("refreshView", children);

    public static ComponentNode CollectionView(Path items, params ComponentNode[] children) => Repeat("collectionView", items, children);

    public static ComponentNode CarouselView(Path items, params ComponentNode[] children) => Repeat("carouselView", items, children);

    public static ComponentNode Label(Expr value) => Leaf("label", value);

    public static ComponentNode Button(Expr value) => Leaf("button", value);

    public static ComponentNode Image(Expr value) => Leaf("image", value);

    public static ComponentNode ImageButton(Expr value) => Leaf("imageButton", value);

    public static ComponentNode Entry(Expr value) => Leaf("entry", value);

    public static ComponentNode Editor(Expr value) => Leaf("editor", value);

    public static ComponentNode SearchBar(Expr value) => Leaf("searchBar", value);

    public static ComponentNode CheckBox(Expr value) => Leaf("checkBox", value);

    public static ComponentNode Switch(Expr value) => Leaf("switch", value);

    public static ComponentNode Slider(Expr value) => Leaf("slider", value);

    public static ComponentNode Stepper(Expr value) => Leaf("stepper", value);

    public static ComponentNode DatePicker(Expr value) => Leaf("datePicker", value);

    public static ComponentNode TimePicker(Expr value) => Leaf("timePicker", value);

    public static ComponentNode Picker(Expr value) => Leaf("picker", value);

    public static ComponentNode RadioButton(Expr value) => Leaf("radioButton", value);

    public static ComponentNode ProgressBar(Expr value) => Leaf("progressBar", value);

    public static ComponentNode BoxView() => Component("boxView");

    public static ComponentNode ActivityIndicator() => Component("activityIndicator");

    public static ComponentNode IndicatorView() => Component("indicatorView");

    private static ComponentNode Layout(string name, params ComponentNode[] children) => Component(name).With(children);

    private static ComponentNode Leaf(string name, Expr value) => Component(name).Value(value);

    private static ComponentNode Repeat(string name, Path items, ComponentNode[] children)
    {
        ArgumentNullException.ThrowIfNull(items);
        return Component(name).With(children) with { Items = items };
    }
}
