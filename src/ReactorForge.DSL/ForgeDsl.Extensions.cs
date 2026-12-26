namespace ReactorForge.DSL;

/// <summary>
/// Primitive factories. The argument is an expression. <see cref="ForgeDsl.Path"/> reads the data document. <see cref="ForgeDsl.Lit(string)"/> writes characters.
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

    public static ComponentNode CollectionView(Expr items, params ComponentNode[] children) => Repeat("collectionView", items, children);

    public static ComponentNode CarouselView(Expr items, params ComponentNode[] children) => Repeat("carouselView", items, children);

    public static ComponentNode Label(Expr expression) => Leaf("label", expression);

    public static ComponentNode Button(Expr expression) => Leaf("button", expression);

    public static ComponentNode Image(Expr expression) => Leaf("image", expression);

    public static ComponentNode ImageButton(Expr expression) => Leaf("imageButton", expression);

    public static ComponentNode Entry(Expr expression) => Leaf("entry", expression);

    public static ComponentNode Editor(Expr expression) => Leaf("editor", expression);

    public static ComponentNode SearchBar(Expr expression) => Leaf("searchBar", expression);

    public static ComponentNode CheckBox(Expr expression) => Leaf("checkBox", expression);

    public static ComponentNode Switch(Expr expression) => Leaf("switch", expression);

    public static ComponentNode Slider(Expr expression) => Leaf("slider", expression);

    public static ComponentNode Stepper(Expr expression) => Leaf("stepper", expression);

    public static ComponentNode DatePicker(Expr expression) => Leaf("datePicker", expression);

    public static ComponentNode TimePicker(Expr expression) => Leaf("timePicker", expression);

    public static ComponentNode Picker(Expr expression) => Leaf("picker", expression);

    public static ComponentNode RadioButton(Expr expression) => Leaf("radioButton", expression);

    public static ComponentNode ProgressBar(Expr expression) => Leaf("progressBar", expression);

    public static ComponentNode BoxView() => Component("boxView");

    public static ComponentNode ActivityIndicator() => Component("activityIndicator");

    public static ComponentNode IndicatorView() => Component("indicatorView");

    private static ComponentNode Layout(string name, params ComponentNode[] children) => Component(name).With(children);

    private static ComponentNode Leaf(string name, Expr expression) => Component(name).Value(expression);

    private static ComponentNode Repeat(string name, Expr items, ComponentNode[] children) =>
        Component(name).With(children) with { Items = items };
}
