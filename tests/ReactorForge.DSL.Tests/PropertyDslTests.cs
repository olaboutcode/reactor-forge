using System.Text.Json;
using ReactorForge.DSL.Semantics;

namespace ReactorForge.DSL.Tests;

public sealed class PropertyDslTests
{
    [Fact]
    public void Slider_value_is_the_number_property()
    {
        var slider = ForgeDsl.Slider(ForgeDsl.Path("volume")).Value(0.4);

        Assert.True(slider.Value is Path { Key: "volume" });
        Assert.True(slider.Properties?["value"] is Literal literal && literal is Number { Value: 0.4 });
    }

    [Fact]
    public void Class_auto_size_and_on_color_store_text()
    {
        var editor = ForgeDsl.Editor(ForgeDsl.Path("body")).Class("title").AutoSize(EditorAutoSizeOption.TextChanges);
        var toggle = ForgeDsl.Switch(ForgeDsl.Path("ready")).OnColor("#512BD4");

        Assert.True(editor.Properties?["class"] is Literal className && className is Text { Value: "title" });
        Assert.True(editor.Properties?["autoSize"] is Literal size && size is Text { Value: "TextChanges" });
        Assert.True(toggle.Properties?["onColor"] is Literal color && color is Text { Value: "#512BD4" });
    }

    [Fact]
    public void Theme_key_stores_its_key()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title")).ThemeKey("card");

        Assert.True(label.Properties?["themeKey"] is Literal literal && literal is Text { Value: "card" });
    }

    [Fact]
    public void Margin_overloads_write_thickness()
    {
        var uniform = ForgeDsl.Label(ForgeDsl.Path("title")).Margin(4);
        var axes = ForgeDsl.Label(ForgeDsl.Path("title")).Margin(4, 8);
        var sides = ForgeDsl.Label(ForgeDsl.Path("title")).Margin(1, 2, 3, 4);

        Assert.True(uniform.Properties?["margin"] is Thickness { Left: 4, Top: 4, Right: 4, Bottom: 4 });
        Assert.True(axes.Properties?["margin"] is Thickness { Left: 4, Top: 8, Right: 4, Bottom: 8 });
        Assert.True(sides.Properties?["margin"] is Thickness { Left: 1, Top: 2, Right: 3, Bottom: 4 });
    }

    [Fact]
    public void Center_writes_both_options()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title")).Center();

        Assert.True(label.Properties?["horizontalOptions"] is Literal horizontal && horizontal is Text { Value: "Center" });
        Assert.True(label.Properties?["verticalOptions"] is Literal vertical && vertical is Text { Value: "Center" });
    }

    [Fact]
    public void Absolute_layout_bounds_write_a_rectangle()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title")).AbsoluteLayoutBounds(12, 16, 180, 100);

        var bounds = label.Properties?["absoluteLayoutBounds"] is Fields fields
            ? fields
            : throw new InvalidOperationException("absoluteLayoutBounds is not an object.");
        Assert.Equal(12, Number(bounds, "x"));
        Assert.Equal(16, Number(bounds, "y"));
        Assert.Equal(180, Number(bounds, "width"));
        Assert.Equal(100, Number(bounds, "height"));
    }

    [Fact]
    public void Shadow_writes_brush_radius_opacity_and_offset()
    {
        var box = ForgeDsl.BoxView().Shadow("#000000", 12, 0.16, 0, 6);

        var shadow = box.Properties?["shadow"] is Fields fields
            ? fields
            : throw new InvalidOperationException("shadow is not an object.");
        Assert.True(shadow.Values["brush"] is Literal brush && brush is Text { Value: "#000000" });
        Assert.Equal(12, Number(shadow, "radius"));
        Assert.Equal(0.16, Number(shadow, "opacity"));
        var offset = shadow.Values["offset"] is Fields point
            ? point
            : throw new InvalidOperationException("offset is not an object.");
        Assert.Equal(0, Number(offset, "x"));
        Assert.Equal(6, Number(offset, "y"));
    }

    [Fact]
    public void Safe_area_edges_accept_one_region_or_four()
    {
        var uniform = ForgeDsl.VStack().SafeAreaEdges(SafeAreaEdges.Container);
        var sides = ForgeDsl.VStack().SafeAreaEdges(new SafeAreaEdges(SafeAreaRegions.None, SafeAreaRegions.Container, SafeAreaRegions.SoftInput | SafeAreaRegions.Container, SafeAreaRegions.All));

        Assert.True(uniform.Properties?["safeAreaEdges"] is Literal region && region is Text { Value: "Container" });
        var edges = sides.Properties?["safeAreaEdges"] is Fields fields
            ? fields
            : throw new InvalidOperationException("safeAreaEdges is not an object.");
        Assert.True(edges.Values["left"] is Literal left && left is Text { Value: "None" });
        Assert.True(edges.Values["top"] is Literal top && top is Text { Value: "Container" });
        Assert.True(edges.Values["right"] is Literal right && right is Text { Value: "SoftInput, Container" });
        Assert.True(edges.Values["bottom"] is Literal bottom && bottom is Text { Value: "All" });
    }

    [Fact]
    public void Object_setters_write_their_fields()
    {
        var border = ForgeDsl.Border().StrokeShape(new RoundRectangle().CornerRadius(8)).StrokeDashArray(4, 2);
        var button = ForgeDsl.Button(ForgeDsl.Path("save")).ContentLayout(new ButtonContentLayout(ButtonContentLayout.ImagePosition.Top, 8));
        var list = ForgeDsl.CollectionView(ForgeDsl.Path("rows")).ItemsLayout(new VerticalGridItemsLayout(2)).SelectedItem("Ada").SelectedItems("Ada,Grace");
        var label = ForgeDsl.Label(ForgeDsl.Path("title")).FormattedText(ForgeDsl.Object().Set("name", ForgeDsl.Object().Set("text", "Ada")));
        var swipe = ForgeDsl.Component("swipeView").LeftItems(ForgeDsl.Object().Set("delete", ForgeDsl.Object().Set("text", "Delete")));
        var radio = ForgeDsl.RadioButton(ForgeDsl.Path("choice")).Property("value", "red");

        var shape = border.Properties?["strokeShape"] is Fields stroke
            ? stroke
            : throw new InvalidOperationException("strokeShape is not an object.");
        var content = button.Properties?["contentLayout"] is Fields layout
            ? layout
            : throw new InvalidOperationException("contentLayout is not an object.");
        var itemsLayout = list.Properties?["itemsLayout"] is Fields tracks
            ? tracks
            : throw new InvalidOperationException("itemsLayout is not an object.");
        var span = label.Properties?["formattedText"] is Fields formatted && formatted.Values["name"] is Fields name
            ? name
            : throw new InvalidOperationException("formattedText is not an object.");
        var action = swipe.Properties?["leftItems"] is Fields items && items.Values["delete"] is Fields delete
            ? delete
            : throw new InvalidOperationException("leftItems is not an object.");

        Assert.True(shape.Values["type"] is Literal kind && kind is Text { Value: "RoundRectangle" });
        Assert.Equal(8, Number(shape, "cornerRadius"));
        Assert.True(border.Properties?["strokeDashArray"] is Literal dashes && dashes is Text { Value: "4,2" });
        Assert.True(content.Values["position"] is Literal position && position is Text { Value: "Top" });
        Assert.Equal(8, Number(content, "spacing"));
        Assert.True(itemsLayout.Values["orientation"] is Literal orientation && orientation is Text { Value: "Vertical" });
        Assert.Equal(2, Number(itemsLayout, "span"));
        Assert.True(list.Properties?["selectedItem"] is Literal selected && selected is Text { Value: "Ada" });
        Assert.True(list.Properties?["selectedItems"] is Literal many && many is Text { Value: "Ada,Grace" });
        Assert.True(span.Values["text"] is Literal text && text is Text { Value: "Ada" });
        Assert.True(action.Values["text"] is Literal actionText && actionText is Text { Value: "Delete" });
        Assert.True(radio.Value is Path { Key: "choice" });
        Assert.True(radio.Properties?["value"] is Literal value && value is Text { Value: "red" });
    }

    [Fact]
    public void Column_and_row_lists_join_into_one_string()
    {
        var grid = ForgeDsl.Grid().Columns("*", "Auto", "100").Rows("Auto", "*");

        Assert.True(grid.Properties?["columns"] is Literal columns && columns is Text { Value: "*,Auto,100" });
        Assert.True(grid.Properties?["rows"] is Literal rows && rows is Text { Value: "Auto,*" });
    }

    [Fact]
    public void Is_enabled_accepts_a_formula()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title")).IsEnabled(ForgeDsl.Path("state.on"));

        Assert.True(label.Properties?["isEnabled"] is Expr enabled && enabled is Path { Key: "state.on" });
    }

    [Fact]
    public void Distinct_corners_store_each_radius()
    {
        var box = ForgeDsl.BoxView().CornerRadius(8, 4, 2, 0);
        var border = ForgeDsl.Border().StrokeCornerRadius(1, 2, 3, 4);

        var boxCorners = box.Properties?["cornerRadius"] is Fields radii
            ? radii
            : throw new InvalidOperationException("cornerRadius is not an object.");
        var stroke = border.Properties?["strokeCornerRadius"] is Fields outline
            ? outline
            : throw new InvalidOperationException("strokeCornerRadius is not an object.");
        Assert.Equal(8, Number(boxCorners, "topLeft"));
        Assert.Equal(4, Number(boxCorners, "topRight"));
        Assert.Equal(2, Number(boxCorners, "bottomLeft"));
        Assert.Equal(0, Number(boxCorners, "bottomRight"));
        Assert.Equal(1, Number(stroke, "topLeft"));
        Assert.Equal(4, Number(stroke, "bottomRight"));
    }

    [Fact]
    public void Visual_and_item_display_binding_store_their_names()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title")).Visual(VisualMarker.MatchParent);
        var picker = ForgeDsl.Picker(ForgeDsl.Path("city")).ItemDisplayBinding("name");
        var carousel = ForgeDsl.CarouselView(ForgeDsl.Path("pages")).Threshold(2u);

        Assert.True(label.Properties?["visual"] is Literal visual && visual is Text { Value: "MatchParent" });
        Assert.True(picker.Properties?["itemDisplayBinding"] is Literal binding && binding is Text { Value: "name" });
        Assert.True(carousel.Properties?["threshold"] is Literal threshold && threshold is Number { Value: 2 });
    }

    [Fact]
    public void Header_footer_and_indicator_template_store_a_component()
    {
        var list = ForgeDsl.CollectionView(ForgeDsl.Path("rows"))
            .Header(ForgeDsl.Label(ForgeDsl.Lit("Cities")))
            .Footer(ForgeDsl.Label(ForgeDsl.Lit("End")))
            .EmptyView(ForgeDsl.Label(ForgeDsl.Lit("None")));
        var dots = ForgeDsl.IndicatorView().IndicatorTemplate(ForgeDsl.BoxView());

        Assert.True(list.Properties?["header"] is ComponentNode header && header.Value is Literal caption && caption is Text { Value: "Cities" });
        var json = JsonSerializer.Serialize(list, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);
        Assert.NotNull(restored);
        Assert.True(restored.Properties?["footer"] is ComponentNode footer && footer.Value is Literal end && end is Text { Value: "End" });
        var empty = restored.Properties?["emptyView"] is ComponentNode emptyView
            ? emptyView
            : throw new InvalidOperationException("emptyView is not a component.");
        var template = dots.Properties?["indicatorTemplate"] is ComponentNode indicator
            ? indicator
            : throw new InvalidOperationException("indicatorTemplate is not a component.");
        Assert.Equal("label", empty.Name);
        Assert.Equal("boxView", template.Name);
    }

    [Fact]
    public void Description_and_heading_round_trip()
    {
        var label = ForgeDsl.Label(ForgeDsl.Lit("Prayers"))
            .Heading(HeadingLevel.Level1)
            .SemanticDescription(ForgeDsl.Lit("Closes this page"));

        var json = JsonSerializer.Serialize(label, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Contains("\"headingLevel\":\"level1\"", json, StringComparison.Ordinal);
        Assert.Contains("\"semanticDescription\":\"Closes this page\"", json, StringComparison.Ordinal);
        Assert.True(restored.Properties?["headingLevel"] is Literal heading && heading is Text { Value: "level1" });
        Assert.True(restored.Properties?["semanticDescription"] is Literal description && description is Text { Value: "Closes this page" });
    }

    [Fact]
    public void Check_rejects_an_unknown_heading_level()
    {
        var document = JsonSerializer.Deserialize<ForgeDocument>(
            """{"version":"1","pages":{"home":{"name":"label","properties":{"headingLevel":"title"}}}}""",
            JsonSerializerOptions.Web);

        var error = Assert.Throws<FormatException>(() => ForgeDsl.Check(document!));

        Assert.Equal("pages.home.properties.headingLevel: 'title' is not a heading level.", error.Message);
    }

    private static double Number(Fields fields, string name)
    {
        return fields.Values[name] is Literal literal && literal is Number number
            ? number.Value
            : throw new InvalidOperationException($"{name} is not a number.");
    }
}
