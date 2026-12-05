namespace ReactorForge.DSL;

/// <summary>
/// Property methods for the built-in primitives.
/// A string is a literal, including a color, an enum name, a date, and a time.
/// </summary>
public static partial class ForgeDsl
{
    public static ComponentNode AbsoluteLayoutFlags(this ComponentNode component, string value) => SetText(component, "absoluteLayoutFlags", value);

    public static ComponentNode AbsoluteLayoutFlags(this ComponentNode component, Expr value) => SetProperty(component, "absoluteLayoutFlags", value);

    public static ComponentNode AlignContent(this ComponentNode component, string value) => SetText(component, "alignContent", value);

    public static ComponentNode AlignContent(this ComponentNode component, Expr value) => SetProperty(component, "alignContent", value);

    public static ComponentNode AlignItems(this ComponentNode component, string value) => SetText(component, "alignItems", value);

    public static ComponentNode AlignItems(this ComponentNode component, Expr value) => SetProperty(component, "alignItems", value);

    public static ComponentNode AllowDrop(this ComponentNode component, bool value) => SetFlag(component, "allowDrop", value);

    public static ComponentNode AllowDrop(this ComponentNode component, Expr value) => SetProperty(component, "allowDrop", value);

    public static ComponentNode AnchorX(this ComponentNode component, double value) => SetNumber(component, "anchorX", value);

    public static ComponentNode AnchorX(this ComponentNode component, Expr value) => SetProperty(component, "anchorX", value);

    public static ComponentNode AnchorY(this ComponentNode component, double value) => SetNumber(component, "anchorY", value);

    public static ComponentNode AnchorY(this ComponentNode component, Expr value) => SetProperty(component, "anchorY", value);

    public static ComponentNode Aspect(this ComponentNode component, string value) => SetText(component, "aspect", value);

    public static ComponentNode Aspect(this ComponentNode component, Expr value) => SetProperty(component, "aspect", value);

    public static ComponentNode AutomationId(this ComponentNode component, string value) => SetText(component, "automationId", value);

    public static ComponentNode AutomationId(this ComponentNode component, Expr value) => SetProperty(component, "automationId", value);

    public static ComponentNode Background(this ComponentNode component, string value) => SetText(component, "background", value);

    public static ComponentNode Background(this ComponentNode component, Expr value) => SetProperty(component, "background", value);

    public static ComponentNode BackgroundColor(this ComponentNode component, string value) => SetText(component, "backgroundColor", value);

    public static ComponentNode BackgroundColor(this ComponentNode component, Expr value) => SetProperty(component, "backgroundColor", value);

    public static ComponentNode BackgroundImageSource(this ComponentNode component, string value) => SetText(component, "backgroundImageSource", value);

    public static ComponentNode BackgroundImageSource(this ComponentNode component, Expr value) => SetProperty(component, "backgroundImageSource", value);

    public static ComponentNode BorderColor(this ComponentNode component, string value) => SetText(component, "borderColor", value);

    public static ComponentNode BorderColor(this ComponentNode component, Expr value) => SetProperty(component, "borderColor", value);

    public static ComponentNode BorderWidth(this ComponentNode component, double value) => SetNumber(component, "borderWidth", value);

    public static ComponentNode BorderWidth(this ComponentNode component, Expr value) => SetProperty(component, "borderWidth", value);

    public static ComponentNode CanDrag(this ComponentNode component, bool value) => SetFlag(component, "canDrag", value);

    public static ComponentNode CanDrag(this ComponentNode component, Expr value) => SetProperty(component, "canDrag", value);

    public static ComponentNode CanMixGroups(this ComponentNode component, bool value) => SetFlag(component, "canMixGroups", value);

    public static ComponentNode CanMixGroups(this ComponentNode component, Expr value) => SetProperty(component, "canMixGroups", value);

    public static ComponentNode CanReorderItems(this ComponentNode component, bool value) => SetFlag(component, "canReorderItems", value);

    public static ComponentNode CanReorderItems(this ComponentNode component, Expr value) => SetProperty(component, "canReorderItems", value);

    public static ComponentNode CancelButtonColor(this ComponentNode component, string value) => SetText(component, "cancelButtonColor", value);

    public static ComponentNode CancelButtonColor(this ComponentNode component, Expr value) => SetProperty(component, "cancelButtonColor", value);

    public static ComponentNode CascadeInputTransparent(this ComponentNode component, bool value) => SetFlag(component, "cascadeInputTransparent", value);

    public static ComponentNode CascadeInputTransparent(this ComponentNode component, Expr value) => SetProperty(component, "cascadeInputTransparent", value);

    public static ComponentNode Center(this ComponentNode component) => component.HCenter().VCenter();

    public static ComponentNode CharacterSpacing(this ComponentNode component, double value) => SetNumber(component, "characterSpacing", value);

    public static ComponentNode CharacterSpacing(this ComponentNode component, Expr value) => SetProperty(component, "characterSpacing", value);

    public static ComponentNode ClassId(this ComponentNode component, string value) => SetText(component, "classId", value);

    public static ComponentNode ClassId(this ComponentNode component, Expr value) => SetProperty(component, "classId", value);

    public static ComponentNode ClearButtonVisibility(this ComponentNode component, string value) => SetText(component, "clearButtonVisibility", value);

    public static ComponentNode ClearButtonVisibility(this ComponentNode component, Expr value) => SetProperty(component, "clearButtonVisibility", value);

    public static ComponentNode Color(this ComponentNode component, string value) => SetText(component, "color", value);

    public static ComponentNode Color(this ComponentNode component, Expr value) => SetProperty(component, "color", value);

    public static ComponentNode ColumnSpacing(this ComponentNode component, double value) => SetNumber(component, "columnSpacing", value);

    public static ComponentNode ColumnSpacing(this ComponentNode component, Expr value) => SetProperty(component, "columnSpacing", value);

    public static ComponentNode Columns(this ComponentNode component, string value) => SetText(component, "columns", value);

    public static ComponentNode Columns(this ComponentNode component, Expr value) => SetProperty(component, "columns", value);

    public static ComponentNode Content(this ComponentNode component, string value) => SetText(component, "content", value);

    public static ComponentNode Content(this ComponentNode component, Expr value) => SetProperty(component, "content", value);

    public static ComponentNode CornerRadius(this ComponentNode component, double value) => SetNumber(component, "cornerRadius", value);

    public static ComponentNode CornerRadius(this ComponentNode component, Expr value) => SetProperty(component, "cornerRadius", value);

    public static ComponentNode Count(this ComponentNode component, double value) => SetNumber(component, "count", value);

    public static ComponentNode Count(this ComponentNode component, Expr value) => SetProperty(component, "count", value);

    public static ComponentNode CursorPosition(this ComponentNode component, double value) => SetNumber(component, "cursorPosition", value);

    public static ComponentNode CursorPosition(this ComponentNode component, Expr value) => SetProperty(component, "cursorPosition", value);

    public static ComponentNode Date(this ComponentNode component, string value) => SetText(component, "date", value);

    public static ComponentNode Date(this ComponentNode component, Expr value) => SetProperty(component, "date", value);

    public static ComponentNode DefaultFile(this ComponentNode component, string value) => SetText(component, "defaultFile", value);

    public static ComponentNode DefaultFile(this ComponentNode component, Expr value) => SetProperty(component, "defaultFile", value);

    public static ComponentNode Direction(this ComponentNode component, string value) => SetText(component, "direction", value);

    public static ComponentNode Direction(this ComponentNode component, Expr value) => SetProperty(component, "direction", value);

    public static ComponentNode EmptyView(this ComponentNode component, string value) => SetText(component, "emptyView", value);

    public static ComponentNode EmptyView(this ComponentNode component, Expr value) => SetProperty(component, "emptyView", value);

    public static ComponentNode Fill(this ComponentNode component, string value) => SetText(component, "fill", value);

    public static ComponentNode Fill(this ComponentNode component, Expr value) => SetProperty(component, "fill", value);

    public static ComponentNode FlowDirection(this ComponentNode component, string value) => SetText(component, "flowDirection", value);

    public static ComponentNode FlowDirection(this ComponentNode component, Expr value) => SetProperty(component, "flowDirection", value);

    public static ComponentNode FontAttributes(this ComponentNode component, string value) => SetText(component, "fontAttributes", value);

    public static ComponentNode FontAttributes(this ComponentNode component, Expr value) => SetProperty(component, "fontAttributes", value);

    public static ComponentNode FontAutoScalingEnabled(this ComponentNode component, bool value) => SetFlag(component, "fontAutoScalingEnabled", value);

    public static ComponentNode FontAutoScalingEnabled(this ComponentNode component, Expr value) => SetProperty(component, "fontAutoScalingEnabled", value);

    public static ComponentNode FontFamily(this ComponentNode component, string value) => SetText(component, "fontFamily", value);

    public static ComponentNode FontFamily(this ComponentNode component, Expr value) => SetProperty(component, "fontFamily", value);

    public static ComponentNode FontSize(this ComponentNode component, double value) => SetNumber(component, "fontSize", value);

    public static ComponentNode FontSize(this ComponentNode component, Expr value) => SetProperty(component, "fontSize", value);

    public static ComponentNode Format(this ComponentNode component, string value) => SetText(component, "format", value);

    public static ComponentNode Format(this ComponentNode component, Expr value) => SetProperty(component, "format", value);

    public static ComponentNode GridColumn(this ComponentNode component, double value) => SetNumber(component, "gridColumn", value);

    public static ComponentNode GridColumn(this ComponentNode component, Expr value) => SetProperty(component, "gridColumn", value);

    public static ComponentNode GridColumnSpan(this ComponentNode component, double value) => SetNumber(component, "gridColumnSpan", value);

    public static ComponentNode GridColumnSpan(this ComponentNode component, Expr value) => SetProperty(component, "gridColumnSpan", value);

    public static ComponentNode GridRow(this ComponentNode component, double value) => SetNumber(component, "gridRow", value);

    public static ComponentNode GridRow(this ComponentNode component, Expr value) => SetProperty(component, "gridRow", value);

    public static ComponentNode GridRowSpan(this ComponentNode component, double value) => SetNumber(component, "gridRowSpan", value);

    public static ComponentNode GridRowSpan(this ComponentNode component, Expr value) => SetProperty(component, "gridRowSpan", value);

    public static ComponentNode GroupName(this ComponentNode component, string value) => SetText(component, "groupName", value);

    public static ComponentNode GroupName(this ComponentNode component, Expr value) => SetProperty(component, "groupName", value);

    public static ComponentNode HCenter(this ComponentNode component) => SetText(component, "horizontalOptions", "Center");

    public static ComponentNode HEnd(this ComponentNode component) => SetText(component, "horizontalOptions", "End");

    public static ComponentNode HFill(this ComponentNode component) => SetText(component, "horizontalOptions", "Fill");

    public static ComponentNode HStart(this ComponentNode component) => SetText(component, "horizontalOptions", "Start");

    public static ComponentNode Height(this ComponentNode component, double value) => SetNumber(component, "height", value);

    public static ComponentNode Height(this ComponentNode component, Expr value) => SetProperty(component, "height", value);

    public static ComponentNode HeightRequest(this ComponentNode component, double value) => SetNumber(component, "heightRequest", value);

    public static ComponentNode HeightRequest(this ComponentNode component, Expr value) => SetProperty(component, "heightRequest", value);

    public static ComponentNode HideSingle(this ComponentNode component, bool value) => SetFlag(component, "hideSingle", value);

    public static ComponentNode HideSingle(this ComponentNode component, Expr value) => SetProperty(component, "hideSingle", value);

    public static ComponentNode HideSoftInputOnTapped(this ComponentNode component, bool value) => SetFlag(component, "hideSoftInputOnTapped", value);

    public static ComponentNode HideSoftInputOnTapped(this ComponentNode component, Expr value) => SetProperty(component, "hideSoftInputOnTapped", value);

    public static ComponentNode HorizontalItemSpacing(this ComponentNode component, double value) => SetNumber(component, "horizontalItemSpacing", value);

    public static ComponentNode HorizontalItemSpacing(this ComponentNode component, Expr value) => SetProperty(component, "horizontalItemSpacing", value);

    public static ComponentNode HorizontalOptions(this ComponentNode component, string value) => SetText(component, "horizontalOptions", value);

    public static ComponentNode HorizontalOptions(this ComponentNode component, Expr value) => SetProperty(component, "horizontalOptions", value);

    public static ComponentNode HorizontalScrollBarVisibility(this ComponentNode component, string value) => SetText(component, "horizontalScrollBarVisibility", value);

    public static ComponentNode HorizontalScrollBarVisibility(this ComponentNode component, Expr value) => SetProperty(component, "horizontalScrollBarVisibility", value);

    public static ComponentNode HorizontalTextAlignment(this ComponentNode component, string value) => SetText(component, "horizontalTextAlignment", value);

    public static ComponentNode HorizontalTextAlignment(this ComponentNode component, Expr value) => SetProperty(component, "horizontalTextAlignment", value);

    public static ComponentNode HybridRoot(this ComponentNode component, string value) => SetText(component, "hybridRoot", value);

    public static ComponentNode HybridRoot(this ComponentNode component, Expr value) => SetProperty(component, "hybridRoot", value);

    public static ComponentNode IconImageSource(this ComponentNode component, string value) => SetText(component, "iconImageSource", value);

    public static ComponentNode IconImageSource(this ComponentNode component, Expr value) => SetProperty(component, "iconImageSource", value);

    public static ComponentNode ImageSource(this ComponentNode component, string value) => SetText(component, "imageSource", value);

    public static ComponentNode ImageSource(this ComponentNode component, Expr value) => SetProperty(component, "imageSource", value);

    public static ComponentNode Increment(this ComponentNode component, double value) => SetNumber(component, "increment", value);

    public static ComponentNode Increment(this ComponentNode component, Expr value) => SetProperty(component, "increment", value);

    public static ComponentNode IndicatorColor(this ComponentNode component, string value) => SetText(component, "indicatorColor", value);

    public static ComponentNode IndicatorColor(this ComponentNode component, Expr value) => SetProperty(component, "indicatorColor", value);

    public static ComponentNode IndicatorSize(this ComponentNode component, double value) => SetNumber(component, "indicatorSize", value);

    public static ComponentNode IndicatorSize(this ComponentNode component, Expr value) => SetProperty(component, "indicatorSize", value);

    public static ComponentNode IndicatorsShape(this ComponentNode component, string value) => SetText(component, "indicatorsShape", value);

    public static ComponentNode IndicatorsShape(this ComponentNode component, Expr value) => SetProperty(component, "indicatorsShape", value);

    public static ComponentNode InputTransparent(this ComponentNode component, bool value) => SetFlag(component, "inputTransparent", value);

    public static ComponentNode InputTransparent(this ComponentNode component, Expr value) => SetProperty(component, "inputTransparent", value);

    public static ComponentNode IsAnimationPlaying(this ComponentNode component, bool value) => SetFlag(component, "isAnimationPlaying", value);

    public static ComponentNode IsAnimationPlaying(this ComponentNode component, Expr value) => SetProperty(component, "isAnimationPlaying", value);

    public static ComponentNode IsBounceEnabled(this ComponentNode component, bool value) => SetFlag(component, "isBounceEnabled", value);

    public static ComponentNode IsBounceEnabled(this ComponentNode component, Expr value) => SetProperty(component, "isBounceEnabled", value);

    public static ComponentNode IsBusy(this ComponentNode component, bool value) => SetFlag(component, "isBusy", value);

    public static ComponentNode IsBusy(this ComponentNode component, Expr value) => SetProperty(component, "isBusy", value);

    public static ComponentNode IsChecked(this ComponentNode component, bool value) => SetFlag(component, "isChecked", value);

    public static ComponentNode IsChecked(this ComponentNode component, Expr value) => SetProperty(component, "isChecked", value);

    public static ComponentNode IsClippedToBounds(this ComponentNode component, bool value) => SetFlag(component, "isClippedToBounds", value);

    public static ComponentNode IsClippedToBounds(this ComponentNode component, Expr value) => SetProperty(component, "isClippedToBounds", value);

    public static ComponentNode IsEnabled(this ComponentNode component, bool value) => SetFlag(component, "isEnabled", value);

    public static ComponentNode IsEnabled(this ComponentNode component, Expr value) => SetProperty(component, "isEnabled", value);

    public static ComponentNode IsGrouped(this ComponentNode component, bool value) => SetFlag(component, "isGrouped", value);

    public static ComponentNode IsGrouped(this ComponentNode component, Expr value) => SetProperty(component, "isGrouped", value);

    public static ComponentNode IsOpaque(this ComponentNode component, bool value) => SetFlag(component, "isOpaque", value);

    public static ComponentNode IsOpaque(this ComponentNode component, Expr value) => SetProperty(component, "isOpaque", value);

    public static ComponentNode IsOpen(this ComponentNode component, bool value) => SetFlag(component, "isOpen", value);

    public static ComponentNode IsOpen(this ComponentNode component, Expr value) => SetProperty(component, "isOpen", value);

    public static ComponentNode IsPassword(this ComponentNode component, bool value) => SetFlag(component, "isPassword", value);

    public static ComponentNode IsPassword(this ComponentNode component, Expr value) => SetProperty(component, "isPassword", value);

    public static ComponentNode IsReadOnly(this ComponentNode component, bool value) => SetFlag(component, "isReadOnly", value);

    public static ComponentNode IsReadOnly(this ComponentNode component, Expr value) => SetProperty(component, "isReadOnly", value);

    public static ComponentNode IsRefreshEnabled(this ComponentNode component, bool value) => SetFlag(component, "isRefreshEnabled", value);

    public static ComponentNode IsRefreshEnabled(this ComponentNode component, Expr value) => SetProperty(component, "isRefreshEnabled", value);

    public static ComponentNode IsRefreshing(this ComponentNode component, bool value) => SetFlag(component, "isRefreshing", value);

    public static ComponentNode IsRefreshing(this ComponentNode component, Expr value) => SetProperty(component, "isRefreshing", value);

    public static ComponentNode IsRunning(this ComponentNode component, bool value) => SetFlag(component, "isRunning", value);

    public static ComponentNode IsRunning(this ComponentNode component, Expr value) => SetProperty(component, "isRunning", value);

    public static ComponentNode IsScrollAnimated(this ComponentNode component, bool value) => SetFlag(component, "isScrollAnimated", value);

    public static ComponentNode IsScrollAnimated(this ComponentNode component, Expr value) => SetProperty(component, "isScrollAnimated", value);

    public static ComponentNode IsSpellCheckEnabled(this ComponentNode component, bool value) => SetFlag(component, "isSpellCheckEnabled", value);

    public static ComponentNode IsSpellCheckEnabled(this ComponentNode component, Expr value) => SetProperty(component, "isSpellCheckEnabled", value);

    public static ComponentNode IsSwipeEnabled(this ComponentNode component, bool value) => SetFlag(component, "isSwipeEnabled", value);

    public static ComponentNode IsSwipeEnabled(this ComponentNode component, Expr value) => SetProperty(component, "isSwipeEnabled", value);

    public static ComponentNode IsTextPredictionEnabled(this ComponentNode component, bool value) => SetFlag(component, "isTextPredictionEnabled", value);

    public static ComponentNode IsTextPredictionEnabled(this ComponentNode component, Expr value) => SetProperty(component, "isTextPredictionEnabled", value);

    public static ComponentNode IsToggled(this ComponentNode component, bool value) => SetFlag(component, "isToggled", value);

    public static ComponentNode IsToggled(this ComponentNode component, Expr value) => SetProperty(component, "isToggled", value);

    public static ComponentNode IsVisible(this ComponentNode component, bool value) => SetFlag(component, "isVisible", value);

    public static ComponentNode IsVisible(this ComponentNode component, Expr value) => SetProperty(component, "isVisible", value);

    public static ComponentNode ItemSizingStrategy(this ComponentNode component, string value) => SetText(component, "itemSizingStrategy", value);

    public static ComponentNode ItemSizingStrategy(this ComponentNode component, Expr value) => SetProperty(component, "itemSizingStrategy", value);

    public static ComponentNode ItemSpacing(this ComponentNode component, double value) => SetNumber(component, "itemSpacing", value);

    public static ComponentNode ItemSpacing(this ComponentNode component, Expr value) => SetProperty(component, "itemSpacing", value);

    public static ComponentNode ItemsUpdatingScrollMode(this ComponentNode component, string value) => SetText(component, "itemsUpdatingScrollMode", value);

    public static ComponentNode ItemsUpdatingScrollMode(this ComponentNode component, Expr value) => SetProperty(component, "itemsUpdatingScrollMode", value);

    public static ComponentNode JustifyContent(this ComponentNode component, string value) => SetText(component, "justifyContent", value);

    public static ComponentNode JustifyContent(this ComponentNode component, Expr value) => SetProperty(component, "justifyContent", value);

    public static ComponentNode Keyboard(this ComponentNode component, string value) => SetText(component, "keyboard", value);

    public static ComponentNode Keyboard(this ComponentNode component, Expr value) => SetProperty(component, "keyboard", value);

    public static ComponentNode LineBreakMode(this ComponentNode component, string value) => SetText(component, "lineBreakMode", value);

    public static ComponentNode LineBreakMode(this ComponentNode component, Expr value) => SetProperty(component, "lineBreakMode", value);

    public static ComponentNode LineHeight(this ComponentNode component, double value) => SetNumber(component, "lineHeight", value);

    public static ComponentNode LineHeight(this ComponentNode component, Expr value) => SetProperty(component, "lineHeight", value);

    public static ComponentNode Loop(this ComponentNode component, bool value) => SetFlag(component, "loop", value);

    public static ComponentNode Loop(this ComponentNode component, Expr value) => SetProperty(component, "loop", value);

    public static ComponentNode Margin(this ComponentNode component, double uniform) => SetThickness(component, "margin", uniform, uniform, uniform, uniform);

    public static ComponentNode Margin(this ComponentNode component, double horizontal, double vertical) => SetThickness(component, "margin", horizontal, vertical, horizontal, vertical);

    public static ComponentNode Margin(this ComponentNode component, double left, double top, double right, double bottom) => SetThickness(component, "margin", left, top, right, bottom);

    public static ComponentNode Margin(this ComponentNode component, Expr value) => SetProperty(component, "margin", value);

    public static ComponentNode MaxLength(this ComponentNode component, double value) => SetNumber(component, "maxLength", value);

    public static ComponentNode MaxLength(this ComponentNode component, Expr value) => SetProperty(component, "maxLength", value);

    public static ComponentNode MaxLines(this ComponentNode component, double value) => SetNumber(component, "maxLines", value);

    public static ComponentNode MaxLines(this ComponentNode component, Expr value) => SetProperty(component, "maxLines", value);

    public static ComponentNode Maximum(this ComponentNode component, double value) => SetNumber(component, "maximum", value);

    public static ComponentNode Maximum(this ComponentNode component, Expr value) => SetProperty(component, "maximum", value);

    public static ComponentNode MaximumDate(this ComponentNode component, string value) => SetText(component, "maximumDate", value);

    public static ComponentNode MaximumDate(this ComponentNode component, Expr value) => SetProperty(component, "maximumDate", value);

    public static ComponentNode MaximumHeightRequest(this ComponentNode component, double value) => SetNumber(component, "maximumHeightRequest", value);

    public static ComponentNode MaximumHeightRequest(this ComponentNode component, Expr value) => SetProperty(component, "maximumHeightRequest", value);

    public static ComponentNode MaximumTrackColor(this ComponentNode component, string value) => SetText(component, "maximumTrackColor", value);

    public static ComponentNode MaximumTrackColor(this ComponentNode component, Expr value) => SetProperty(component, "maximumTrackColor", value);

    public static ComponentNode MaximumVisible(this ComponentNode component, double value) => SetNumber(component, "maximumVisible", value);

    public static ComponentNode MaximumVisible(this ComponentNode component, Expr value) => SetProperty(component, "maximumVisible", value);

    public static ComponentNode MaximumWidthRequest(this ComponentNode component, double value) => SetNumber(component, "maximumWidthRequest", value);

    public static ComponentNode MaximumWidthRequest(this ComponentNode component, Expr value) => SetProperty(component, "maximumWidthRequest", value);

    public static ComponentNode Minimum(this ComponentNode component, double value) => SetNumber(component, "minimum", value);

    public static ComponentNode Minimum(this ComponentNode component, Expr value) => SetProperty(component, "minimum", value);

    public static ComponentNode MinimumDate(this ComponentNode component, string value) => SetText(component, "minimumDate", value);

    public static ComponentNode MinimumDate(this ComponentNode component, Expr value) => SetProperty(component, "minimumDate", value);

    public static ComponentNode MinimumHeightRequest(this ComponentNode component, double value) => SetNumber(component, "minimumHeightRequest", value);

    public static ComponentNode MinimumHeightRequest(this ComponentNode component, Expr value) => SetProperty(component, "minimumHeightRequest", value);

    public static ComponentNode MinimumTrackColor(this ComponentNode component, string value) => SetText(component, "minimumTrackColor", value);

    public static ComponentNode MinimumTrackColor(this ComponentNode component, Expr value) => SetProperty(component, "minimumTrackColor", value);

    public static ComponentNode MinimumWidthRequest(this ComponentNode component, double value) => SetNumber(component, "minimumWidthRequest", value);

    public static ComponentNode MinimumWidthRequest(this ComponentNode component, Expr value) => SetProperty(component, "minimumWidthRequest", value);

    public static ComponentNode OffColor(this ComponentNode component, string value) => SetText(component, "offColor", value);

    public static ComponentNode OffColor(this ComponentNode component, Expr value) => SetProperty(component, "offColor", value);

    public static ComponentNode Opacity(this ComponentNode component, double value) => SetNumber(component, "opacity", value);

    public static ComponentNode Opacity(this ComponentNode component, Expr value) => SetProperty(component, "opacity", value);

    public static ComponentNode Orientation(this ComponentNode component, string value) => SetText(component, "orientation", value);

    public static ComponentNode Orientation(this ComponentNode component, Expr value) => SetProperty(component, "orientation", value);

    public static ComponentNode Padding(this ComponentNode component, double uniform) => SetThickness(component, "padding", uniform, uniform, uniform, uniform);

    public static ComponentNode Padding(this ComponentNode component, double horizontal, double vertical) => SetThickness(component, "padding", horizontal, vertical, horizontal, vertical);

    public static ComponentNode Padding(this ComponentNode component, double left, double top, double right, double bottom) => SetThickness(component, "padding", left, top, right, bottom);

    public static ComponentNode Padding(this ComponentNode component, Expr value) => SetProperty(component, "padding", value);

    public static ComponentNode PeekAreaInsets(this ComponentNode component, double uniform) => SetThickness(component, "peekAreaInsets", uniform, uniform, uniform, uniform);

    public static ComponentNode PeekAreaInsets(this ComponentNode component, double horizontal, double vertical) => SetThickness(component, "peekAreaInsets", horizontal, vertical, horizontal, vertical);

    public static ComponentNode PeekAreaInsets(this ComponentNode component, double left, double top, double right, double bottom) => SetThickness(component, "peekAreaInsets", left, top, right, bottom);

    public static ComponentNode PeekAreaInsets(this ComponentNode component, Expr value) => SetProperty(component, "peekAreaInsets", value);

    public static ComponentNode Placeholder(this ComponentNode component, string value) => SetText(component, "placeholder", value);

    public static ComponentNode Placeholder(this ComponentNode component, Expr value) => SetProperty(component, "placeholder", value);

    public static ComponentNode PlaceholderColor(this ComponentNode component, string value) => SetText(component, "placeholderColor", value);

    public static ComponentNode PlaceholderColor(this ComponentNode component, Expr value) => SetProperty(component, "placeholderColor", value);

    public static ComponentNode Position(this ComponentNode component, double value) => SetNumber(component, "position", value);

    public static ComponentNode Position(this ComponentNode component, string value) => SetText(component, "position", value);

    public static ComponentNode Position(this ComponentNode component, Expr value) => SetProperty(component, "position", value);

    public static ComponentNode Progress(this ComponentNode component, double value) => SetNumber(component, "progress", value);

    public static ComponentNode Progress(this ComponentNode component, Expr value) => SetProperty(component, "progress", value);

    public static ComponentNode ProgressColor(this ComponentNode component, string value) => SetText(component, "progressColor", value);

    public static ComponentNode ProgressColor(this ComponentNode component, Expr value) => SetProperty(component, "progressColor", value);

    public static ComponentNode RefreshColor(this ComponentNode component, string value) => SetText(component, "refreshColor", value);

    public static ComponentNode RefreshColor(this ComponentNode component, Expr value) => SetProperty(component, "refreshColor", value);

    public static ComponentNode RemainingItemsThreshold(this ComponentNode component, double value) => SetNumber(component, "remainingItemsThreshold", value);

    public static ComponentNode RemainingItemsThreshold(this ComponentNode component, Expr value) => SetProperty(component, "remainingItemsThreshold", value);

    public static ComponentNode ReturnType(this ComponentNode component, string value) => SetText(component, "returnType", value);

    public static ComponentNode ReturnType(this ComponentNode component, Expr value) => SetProperty(component, "returnType", value);

    public static ComponentNode Rotation(this ComponentNode component, double value) => SetNumber(component, "rotation", value);

    public static ComponentNode Rotation(this ComponentNode component, Expr value) => SetProperty(component, "rotation", value);

    public static ComponentNode RotationX(this ComponentNode component, double value) => SetNumber(component, "rotationX", value);

    public static ComponentNode RotationX(this ComponentNode component, Expr value) => SetProperty(component, "rotationX", value);

    public static ComponentNode RotationY(this ComponentNode component, double value) => SetNumber(component, "rotationY", value);

    public static ComponentNode RotationY(this ComponentNode component, Expr value) => SetProperty(component, "rotationY", value);

    public static ComponentNode RowSpacing(this ComponentNode component, double value) => SetNumber(component, "rowSpacing", value);

    public static ComponentNode RowSpacing(this ComponentNode component, Expr value) => SetProperty(component, "rowSpacing", value);

    public static ComponentNode Rows(this ComponentNode component, string value) => SetText(component, "rows", value);

    public static ComponentNode Rows(this ComponentNode component, Expr value) => SetProperty(component, "rows", value);

    public static ComponentNode SafeAreaEdges(this ComponentNode component, string value) => SetText(component, "safeAreaEdges", value);

    public static ComponentNode SafeAreaEdges(this ComponentNode component, Expr value) => SetProperty(component, "safeAreaEdges", value);

    public static ComponentNode Scale(this ComponentNode component, double value) => SetNumber(component, "scale", value);

    public static ComponentNode Scale(this ComponentNode component, Expr value) => SetProperty(component, "scale", value);

    public static ComponentNode ScaleX(this ComponentNode component, double value) => SetNumber(component, "scaleX", value);

    public static ComponentNode ScaleX(this ComponentNode component, Expr value) => SetProperty(component, "scaleX", value);

    public static ComponentNode ScaleY(this ComponentNode component, double value) => SetNumber(component, "scaleY", value);

    public static ComponentNode ScaleY(this ComponentNode component, Expr value) => SetProperty(component, "scaleY", value);

    public static ComponentNode SearchIconColor(this ComponentNode component, string value) => SetText(component, "searchIconColor", value);

    public static ComponentNode SearchIconColor(this ComponentNode component, Expr value) => SetProperty(component, "searchIconColor", value);

    public static ComponentNode SelectedIndex(this ComponentNode component, double value) => SetNumber(component, "selectedIndex", value);

    public static ComponentNode SelectedIndex(this ComponentNode component, Expr value) => SetProperty(component, "selectedIndex", value);

    public static ComponentNode SelectedIndicatorColor(this ComponentNode component, string value) => SetText(component, "selectedIndicatorColor", value);

    public static ComponentNode SelectedIndicatorColor(this ComponentNode component, Expr value) => SetProperty(component, "selectedIndicatorColor", value);

    public static ComponentNode SelectionLength(this ComponentNode component, double value) => SetNumber(component, "selectionLength", value);

    public static ComponentNode SelectionLength(this ComponentNode component, Expr value) => SetProperty(component, "selectionLength", value);

    public static ComponentNode SelectionMode(this ComponentNode component, string value) => SetText(component, "selectionMode", value);

    public static ComponentNode SelectionMode(this ComponentNode component, Expr value) => SetProperty(component, "selectionMode", value);

    public static ComponentNode Source(this ComponentNode component, string value) => SetText(component, "source", value);

    public static ComponentNode Source(this ComponentNode component, Expr value) => SetProperty(component, "source", value);

    public static ComponentNode Spacing(this ComponentNode component, double value) => SetNumber(component, "spacing", value);

    public static ComponentNode Spacing(this ComponentNode component, Expr value) => SetProperty(component, "spacing", value);

    public static ComponentNode Span(this ComponentNode component, double value) => SetNumber(component, "span", value);

    public static ComponentNode Span(this ComponentNode component, Expr value) => SetProperty(component, "span", value);

    public static ComponentNode Stroke(this ComponentNode component, string value) => SetText(component, "stroke", value);

    public static ComponentNode Stroke(this ComponentNode component, Expr value) => SetProperty(component, "stroke", value);

    public static ComponentNode StrokeCornerRadius(this ComponentNode component, double value) => SetNumber(component, "strokeCornerRadius", value);

    public static ComponentNode StrokeCornerRadius(this ComponentNode component, Expr value) => SetProperty(component, "strokeCornerRadius", value);

    public static ComponentNode StrokeDashOffset(this ComponentNode component, double value) => SetNumber(component, "strokeDashOffset", value);

    public static ComponentNode StrokeDashOffset(this ComponentNode component, Expr value) => SetProperty(component, "strokeDashOffset", value);

    public static ComponentNode StrokeLineCap(this ComponentNode component, string value) => SetText(component, "strokeLineCap", value);

    public static ComponentNode StrokeLineCap(this ComponentNode component, Expr value) => SetProperty(component, "strokeLineCap", value);

    public static ComponentNode StrokeLineJoin(this ComponentNode component, string value) => SetText(component, "strokeLineJoin", value);

    public static ComponentNode StrokeLineJoin(this ComponentNode component, Expr value) => SetProperty(component, "strokeLineJoin", value);

    public static ComponentNode StrokeMiterLimit(this ComponentNode component, double value) => SetNumber(component, "strokeMiterLimit", value);

    public static ComponentNode StrokeMiterLimit(this ComponentNode component, Expr value) => SetProperty(component, "strokeMiterLimit", value);

    public static ComponentNode StrokeThickness(this ComponentNode component, double value) => SetNumber(component, "strokeThickness", value);

    public static ComponentNode StrokeThickness(this ComponentNode component, Expr value) => SetProperty(component, "strokeThickness", value);

    public static ComponentNode Text(this ComponentNode component, string value) => SetText(component, "text", value);

    public static ComponentNode Text(this ComponentNode component, Expr value) => SetProperty(component, "text", value);

    public static ComponentNode TextColor(this ComponentNode component, string value) => SetText(component, "textColor", value);

    public static ComponentNode TextColor(this ComponentNode component, Expr value) => SetProperty(component, "textColor", value);

    public static ComponentNode TextDecorations(this ComponentNode component, string value) => SetText(component, "textDecorations", value);

    public static ComponentNode TextDecorations(this ComponentNode component, Expr value) => SetProperty(component, "textDecorations", value);

    public static ComponentNode TextTransform(this ComponentNode component, string value) => SetText(component, "textTransform", value);

    public static ComponentNode TextTransform(this ComponentNode component, Expr value) => SetProperty(component, "textTransform", value);

    public static ComponentNode TextType(this ComponentNode component, string value) => SetText(component, "textType", value);

    public static ComponentNode TextType(this ComponentNode component, Expr value) => SetProperty(component, "textType", value);

    public static ComponentNode ThumbColor(this ComponentNode component, string value) => SetText(component, "thumbColor", value);

    public static ComponentNode ThumbColor(this ComponentNode component, Expr value) => SetProperty(component, "thumbColor", value);

    public static ComponentNode ThumbImageSource(this ComponentNode component, string value) => SetText(component, "thumbImageSource", value);

    public static ComponentNode ThumbImageSource(this ComponentNode component, Expr value) => SetProperty(component, "thumbImageSource", value);

    public static ComponentNode Time(this ComponentNode component, string value) => SetText(component, "time", value);

    public static ComponentNode Time(this ComponentNode component, Expr value) => SetProperty(component, "time", value);

    public static ComponentNode Title(this ComponentNode component, string value) => SetText(component, "title", value);

    public static ComponentNode Title(this ComponentNode component, Expr value) => SetProperty(component, "title", value);

    public static ComponentNode TitleColor(this ComponentNode component, string value) => SetText(component, "titleColor", value);

    public static ComponentNode TitleColor(this ComponentNode component, Expr value) => SetProperty(component, "titleColor", value);

    public static ComponentNode TranslationX(this ComponentNode component, double value) => SetNumber(component, "translationX", value);

    public static ComponentNode TranslationX(this ComponentNode component, Expr value) => SetProperty(component, "translationX", value);

    public static ComponentNode TranslationY(this ComponentNode component, double value) => SetNumber(component, "translationY", value);

    public static ComponentNode TranslationY(this ComponentNode component, Expr value) => SetProperty(component, "translationY", value);

    public static ComponentNode UserAgent(this ComponentNode component, string value) => SetText(component, "userAgent", value);

    public static ComponentNode UserAgent(this ComponentNode component, Expr value) => SetProperty(component, "userAgent", value);

    public static ComponentNode VCenter(this ComponentNode component) => SetText(component, "verticalOptions", "Center");

    public static ComponentNode VEnd(this ComponentNode component) => SetText(component, "verticalOptions", "End");

    public static ComponentNode VFill(this ComponentNode component) => SetText(component, "verticalOptions", "Fill");

    public static ComponentNode VStart(this ComponentNode component) => SetText(component, "verticalOptions", "Start");

    public static ComponentNode VerticalItemSpacing(this ComponentNode component, double value) => SetNumber(component, "verticalItemSpacing", value);

    public static ComponentNode VerticalItemSpacing(this ComponentNode component, Expr value) => SetProperty(component, "verticalItemSpacing", value);

    public static ComponentNode VerticalOptions(this ComponentNode component, string value) => SetText(component, "verticalOptions", value);

    public static ComponentNode VerticalOptions(this ComponentNode component, Expr value) => SetProperty(component, "verticalOptions", value);

    public static ComponentNode VerticalScrollBarVisibility(this ComponentNode component, string value) => SetText(component, "verticalScrollBarVisibility", value);

    public static ComponentNode VerticalScrollBarVisibility(this ComponentNode component, Expr value) => SetProperty(component, "verticalScrollBarVisibility", value);

    public static ComponentNode VerticalTextAlignment(this ComponentNode component, string value) => SetText(component, "verticalTextAlignment", value);

    public static ComponentNode VerticalTextAlignment(this ComponentNode component, Expr value) => SetProperty(component, "verticalTextAlignment", value);

    public static ComponentNode Width(this ComponentNode component, double value) => SetNumber(component, "width", value);

    public static ComponentNode Width(this ComponentNode component, Expr value) => SetProperty(component, "width", value);

    public static ComponentNode WidthRequest(this ComponentNode component, double value) => SetNumber(component, "widthRequest", value);

    public static ComponentNode WidthRequest(this ComponentNode component, Expr value) => SetProperty(component, "widthRequest", value);

    public static ComponentNode Wrap(this ComponentNode component, string value) => SetText(component, "wrap", value);

    public static ComponentNode Wrap(this ComponentNode component, Expr value) => SetProperty(component, "wrap", value);

    public static ComponentNode ZIndex(this ComponentNode component, double value) => SetNumber(component, "zIndex", value);

    public static ComponentNode ZIndex(this ComponentNode component, Expr value) => SetProperty(component, "zIndex", value);

    private static ComponentNode SetNumber(ComponentNode component, string name, double value) => SetProperty(component, name, new Literal(new Number(value)));

    private static ComponentNode SetFlag(ComponentNode component, string name, bool value) => SetProperty(component, name, new Literal(new Flag(value)));

    private static ComponentNode SetText(ComponentNode component, string name, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return SetProperty(component, name, new Literal(new Text(value)));
    }

    private static ComponentNode SetThickness(ComponentNode component, string name, double left, double top, double right, double bottom) => SetProperty(component, name, new Thickness(left, top, right, bottom));
}
