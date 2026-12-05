namespace ReactorForge.DSL;

/// <summary>Primitive factories. A string argument is a key path.</summary>
public static partial class ForgeDsl
{
    public static ComponentNode Page(params ComponentNode[] children) => Layout("page", children);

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

    public static ComponentNode CollectionView(string items, params ComponentNode[] children) => Repeat("collectionView", items, children);

    public static ComponentNode CarouselView(string items, params ComponentNode[] children) => Repeat("carouselView", items, children);

    public static ComponentNode Label(string path) => Leaf("label", path);

    public static ComponentNode Label(Expr value) => Leaf("label", value);

    public static ComponentNode Button(string path) => Leaf("button", path);

    public static ComponentNode Button(Expr value) => Leaf("button", value);

    public static ComponentNode Image(string path) => Leaf("image", path);

    public static ComponentNode Image(Expr value) => Leaf("image", value);

    public static ComponentNode ImageButton(string path) => Leaf("imageButton", path);

    public static ComponentNode ImageButton(Expr value) => Leaf("imageButton", value);

    public static ComponentNode Entry(string path) => Leaf("entry", path);

    public static ComponentNode Entry(Expr value) => Leaf("entry", value);

    public static ComponentNode Editor(string path) => Leaf("editor", path);

    public static ComponentNode Editor(Expr value) => Leaf("editor", value);

    public static ComponentNode SearchBar(string path) => Leaf("searchBar", path);

    public static ComponentNode SearchBar(Expr value) => Leaf("searchBar", value);

    public static ComponentNode CheckBox(string path) => Leaf("checkBox", path);

    public static ComponentNode CheckBox(Expr value) => Leaf("checkBox", value);

    public static ComponentNode Switch(string path) => Leaf("switch", path);

    public static ComponentNode Switch(Expr value) => Leaf("switch", value);

    public static ComponentNode Slider(string path) => Leaf("slider", path);

    public static ComponentNode Slider(Expr value) => Leaf("slider", value);

    public static ComponentNode Stepper(string path) => Leaf("stepper", path);

    public static ComponentNode Stepper(Expr value) => Leaf("stepper", value);

    public static ComponentNode DatePicker(string path) => Leaf("datePicker", path);

    public static ComponentNode DatePicker(Expr value) => Leaf("datePicker", value);

    public static ComponentNode TimePicker(string path) => Leaf("timePicker", path);

    public static ComponentNode TimePicker(Expr value) => Leaf("timePicker", value);

    public static ComponentNode Picker(string path) => Leaf("picker", path);

    public static ComponentNode Picker(Expr value) => Leaf("picker", value);

    public static ComponentNode RadioButton(string path) => Leaf("radioButton", path);

    public static ComponentNode RadioButton(Expr value) => Leaf("radioButton", value);

    public static ComponentNode ProgressBar(string path) => Leaf("progressBar", path);

    public static ComponentNode ProgressBar(Expr value) => Leaf("progressBar", value);

    public static ComponentNode BoxView() => Component("boxView");

    public static ComponentNode ActivityIndicator() => Component("activityIndicator");

    public static ComponentNode GraphicsView() => Component("graphicsView");

    public static ComponentNode IndicatorView() => Component("indicatorView");

    public static ComponentNode WebView() => Component("webView");

    public static ComponentNode HybridWebView() => Component("hybridWebView");

    private static ComponentNode Layout(string name, params ComponentNode[] children) => Component(name).With(children);

    private static ComponentNode Leaf(string name, string path) => Component(name).Value(path);

    private static ComponentNode Leaf(string name, Expr value) => Component(name).Value(value);

    private static ComponentNode Repeat(string name, string items, ComponentNode[] children)
    {
        ArgumentException.ThrowIfNullOrEmpty(items);
        return Component(name).With(children) with { Items = new Path(items) };
    }
}
