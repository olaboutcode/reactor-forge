using System.Collections;
using System.Reflection;
using System.Text.Json.Nodes;

namespace ReactorForge.Tests;

public sealed class PrimitiveTests
{
    public PrimitiveTests() => Forge.ClearDocuments();

    public static TheoryData<string, Type> Catalog { get; } = new()
    {
        { "vStack", typeof(MauiReactor.VStack) },
        { "hStack", typeof(MauiReactor.HStack) },
        { "grid", typeof(MauiReactor.Grid) },
        { "scrollView", typeof(MauiReactor.ScrollView) },
        { "vScrollView", typeof(MauiReactor.ScrollView) },
        { "hScrollView", typeof(MauiReactor.ScrollView) },
        { "border", typeof(MauiReactor.Border) },
        { "contentView", typeof(MauiReactor.ContentView) },
        { "absoluteLayout", typeof(MauiReactor.AbsoluteLayout) },
        { "flexLayout", typeof(MauiReactor.FlexLayout) },
        { "refreshView", typeof(MauiReactor.RefreshView) },
        { "collectionView", typeof(MauiReactor.CollectionView) },
        { "carouselView", typeof(MauiReactor.CarouselView) },
        { "label", typeof(MauiReactor.Label) },
        { "button", typeof(MauiReactor.Button) },
        { "image", typeof(MauiReactor.Image) },
        { "imageButton", typeof(MauiReactor.ImageButton) },
        { "entry", typeof(MauiReactor.Entry) },
        { "editor", typeof(MauiReactor.Editor) },
        { "searchBar", typeof(MauiReactor.SearchBar) },
        { "checkBox", typeof(MauiReactor.CheckBox) },
        { "switch", typeof(MauiReactor.Switch) },
        { "slider", typeof(MauiReactor.Slider) },
        { "stepper", typeof(MauiReactor.Stepper) },
        { "datePicker", typeof(MauiReactor.DatePicker) },
        { "timePicker", typeof(MauiReactor.TimePicker) },
        { "picker", typeof(MauiReactor.Picker) },
        { "radioButton", typeof(MauiReactor.RadioButton) },
        { "progressBar", typeof(MauiReactor.ProgressBar) },
        { "boxView", typeof(MauiReactor.BoxView) },
        { "activityIndicator", typeof(MauiReactor.ActivityIndicator) },
        { "indicatorView", typeof(MauiReactor.IndicatorView) },
    };

    [Theory]
    [MemberData(nameof(Catalog))]
    public void Render_maps_each_catalog_primitive(string name, Type type)
    {
        Forge.ClearComponents();
        var document = Forge.Parse(Document(name));

        var node = Forge.Render(document, "home", Data("{}"));

        Assert.IsType(type, node);
        Assert.Equal(Color.FromArgb("#FFFFFF"), Assigned(node, Microsoft.Maui.Controls.VisualElement.BackgroundColorProperty));
    }

    [Theory]
    [InlineData("graphicsView")]
    [InlineData("webView")]
    [InlineData("hybridWebView")]
    public void Render_rejects_a_runtime_the_catalog_does_not_own(string name)
    {
        Forge.ClearComponents();
        var document = Forge.Parse($$"""
            {
              "version": "runtime-{{name}}",
              "pages": { "home": { "name": "{{name}}" } }
            }
            """);

        var error = Assert.Throws<InvalidOperationException>(() => Forge.Render(document, "home", Data("{}")));
        Assert.Contains(name, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_returns_the_named_page_and_its_title()
    {
        Forge.ClearComponents();
        using var client = new HttpClient();
        var phase = new ForgeService(client).Render("""
            {
              "version": "page-title",
              "pages": {
                "home": {
                  "name": "label",
                  "title": "Home",
                  "value": { "lit": "Body" }
                },
                "detail": {
                  "name": "label",
                  "title": "Detail",
                  "value": { "lit": "More" }
                }
              }
            }
            """, Data("{}"), "home");

        var loaded = phase is ForgeLoaded body ? body : throw new InvalidOperationException("Expected a loaded document.");
        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(loaded.Document, "home", Data("{}")));
        Assert.Equal("Body", Assigned(label, Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Home", loaded.Title);
        Assert.False(phase is Rendered);
    }

    [Fact]
    public void Render_maps_a_value_onto_the_matching_control()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "primitive-values",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "editor", "value": { "lit": "Note" } },
                    { "name": "searchBar", "value": { "lit": "Find" } },
                    { "name": "checkBox", "value": { "lit": true } },
                    { "name": "switch", "value": { "lit": true } },
                    { "name": "slider", "value": { "lit": 0.4 } },
                    { "name": "stepper", "value": { "lit": 2 } },
                    { "name": "picker", "value": { "lit": "City" } },
                    { "name": "radioButton", "value": { "lit": "Choice" } },
                    { "name": "progressBar", "value": { "lit": 0.6 } },
                    { "name": "imageButton", "value": { "lit": "cover.png" } }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(stack);
        Assert.Equal("Note", Assigned(children[0], Microsoft.Maui.Controls.InputView.TextProperty));
        Assert.Equal("Find", Assigned(children[1], Microsoft.Maui.Controls.InputView.TextProperty));
        Assert.Equal(true, Assigned(children[2], Microsoft.Maui.Controls.CheckBox.IsCheckedProperty));
        Assert.Equal(true, Assigned(children[3], Microsoft.Maui.Controls.Switch.IsToggledProperty));
        Assert.Equal(0.4, Assigned(children[4], Microsoft.Maui.Controls.Slider.ValueProperty));
        Assert.Equal(2d, Assigned(children[5], Microsoft.Maui.Controls.Stepper.ValueProperty));
        Assert.Equal("City", Assigned(children[6], Microsoft.Maui.Controls.Picker.TitleProperty));
        var content = ((MauiReactor.IRadioButton)children[7]).ContentString;
        Assert.NotNull(content);
        Assert.Equal("Choice", content.Value);
        Assert.Equal(0.6, Assigned(children[8], Microsoft.Maui.Controls.ProgressBar.ProgressProperty));
        Assert.Equal("cover.png", Assert.IsType<Microsoft.Maui.Controls.FileImageSource>(Assigned(children[9], Microsoft.Maui.Controls.ImageButton.SourceProperty)).File);
    }

    [Fact]
    public void Render_fills_a_picker_from_a_string_array()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "picker-items",
              "pages": {
                "home": {
                  "name": "picker",
                  "items": "choices",
                  "value": { "lit": "Two" }
                }
              }
            }
            """);

        var picker = Assert.IsType<MauiReactor.Picker>(Forge.Render(
            document,
            "home",
            Data("""{ "choices": ["One", "Two", "Three"] }""")));
        var source = ((MauiReactor.IPicker)picker).ItemsSource;
        Assert.NotNull(source);
        var choices = new List<string>();
        foreach (var item in source)
        {
            choices.Add(Assert.IsType<string>(item));
        }

        Assert.Equal(["One", "Two", "Three"], choices);
        Assert.Equal(1, Assigned(picker, Microsoft.Maui.Controls.Picker.SelectedIndexProperty));
        Assert.Equal("Two", Assigned(picker, Microsoft.Maui.Controls.Picker.TitleProperty));
    }

    [Fact]
    public void Render_fills_a_picker_from_an_items_expression()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "picker-expression",
              "pages": {
                "home": {
                  "name": "picker",
                  "items": { "map": [ { "path": "choices" }, { "path": "name" } ] },
                  "value": { "lit": "Two" }
                }
              }
            }
            """);

        var picker = Assert.IsType<MauiReactor.Picker>(Forge.Render(
            document,
            "home",
            Data("""{ "choices": [ { "name": "One" }, { "name": "Two" }, { "name": "Three" } ] }""")));
        var source = ((MauiReactor.IPicker)picker).ItemsSource;
        Assert.NotNull(source);
        var choices = new List<string>();
        foreach (var item in source)
        {
            choices.Add(Assert.IsType<string>(item));
        }

        Assert.Equal(["One", "Two", "Three"], choices);
        Assert.Equal(1, Assigned(picker, Microsoft.Maui.Controls.Picker.SelectedIndexProperty));
    }

    [Fact]
    public void Render_shows_new_picker_choices_when_the_items_change()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "picker-items-change",
              "pages": {
                "home": {
                  "name": "picker",
                  "items": "choices",
                  "value": { "lit": "Two" }
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");

        var first = Assert.IsType<MauiReactor.Picker>(Forge.Render(
            document,
            "home",
            Data("""{ "choices": ["One", "Two"] }"""),
            state));
        Assert.Equal(["One", "Two"], Choices(first));

        var second = Assert.IsType<MauiReactor.Picker>(Forge.Render(
            document,
            "home",
            Data("""{ "choices": ["Two", "Four"] }"""),
            state));
        Assert.NotSame(first, second);
        Assert.Equal(["Two", "Four"], Choices(second));
        Assert.Equal(0, Assigned(second, Microsoft.Maui.Controls.Picker.SelectedIndexProperty));
        Assert.Equal("Two", Assigned(second, Microsoft.Maui.Controls.Picker.TitleProperty));

        var third = Assert.IsType<MauiReactor.Picker>(Forge.Render(
            document,
            "home",
            Data("""{ "choices": ["Two", "Four"] }"""),
            state));
        Assert.Same(second, third);
    }

    [Fact]
    public void Render_loads_an_image_address_from_the_server()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "remote-image",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "image", "value": { "lit": "http://localhost:5257/images/gallery_flower.jpg" } },
                    { "name": "imageButton", "value": { "lit": "http://localhost:5257/images/gallery_disc.jpg" } }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(stack);
        var image = Assert.IsType<UriImageSource>(Assigned(children[0], Microsoft.Maui.Controls.Image.SourceProperty));
        var button = Assert.IsType<UriImageSource>(Assigned(children[1], Microsoft.Maui.Controls.ImageButton.SourceProperty));
        Assert.Equal("http://localhost:5257/images/gallery_flower.jpg", image.Uri.AbsoluteUri);
        Assert.Equal("http://localhost:5257/images/gallery_disc.jpg", button.Uri.AbsoluteUri);
    }

    [Fact]
    public async Task Render_draws_an_svg_address()
    {
        var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "reactorforge-icon.svg");
        await File.WriteAllTextAsync(path, """
            <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 32 32">
              <rect width="32" height="32" fill="#f2eded"/>
            </svg>
            """);
        try
        {
            Forge.ClearComponents();
            var document = Forge.Parse($$"""
                {
                  "version": "svg-image",
                  "pages": {
                    "home": {
                      "name": "vStack",
                      "children": [
                        { "name": "image", "value": { "lit": "{{path}}" } },
                        { "name": "imageButton", "value": { "lit": "http://localhost:5257/images/play_fill.svg" } }
                      ]
                    }
                  }
                }
                """);

            var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
            var children = Nodes(stack);
            var image = Assert.IsType<StreamImageSource>(Assigned(children[0], Microsoft.Maui.Controls.Image.SourceProperty));
            var button = Assert.IsType<StreamImageSource>(Assigned(children[1], Microsoft.Maui.Controls.ImageButton.SourceProperty));
            Assert.NotNull(image.Stream);
            await using var stream = await image.Stream(CancellationToken.None);
            var header = new byte[8];
            Assert.Equal(8, await stream.ReadAsync(header));
            Assert.Equal(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, header);
            Assert.NotNull(button.Stream);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Render_places_several_grid_children_in_two_columns()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "grid-four",
              "pages": {
                "home": {
                  "name": "grid",
                  "children": [
                    { "name": "label", "value": { "lit": "A" } },
                    { "name": "label", "value": { "lit": "B" } },
                    { "name": "label", "value": { "lit": "C" } },
                    { "name": "label", "value": { "lit": "D" } }
                  ]
                }
              }
            }
            """);

        var grid = Assert.IsType<MauiReactor.Grid>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(grid);
        Assert.Equal(4, children.Length);
        Assert.Equal(0, Assigned(children[0], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(0, Assigned(children[0], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(0, Assigned(children[1], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(1, Assigned(children[1], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(1, Assigned(children[2], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(0, Assigned(children[2], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(1, Assigned(children[3], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(1, Assigned(children[3], Microsoft.Maui.Controls.Grid.ColumnProperty));
    }

    [Fact]
    public void Render_keeps_a_grid_cell_the_document_set()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "grid-cells",
              "pages": {
                "home": {
                  "name": "grid",
                  "properties": { "columns": "*,*", "rows": "Auto,Auto" },
                  "children": [
                    {
                      "name": "label",
                      "value": { "lit": "Right" },
                      "properties": { "gridColumn": 1, "gridRow": 0 }
                    },
                    {
                      "name": "label",
                      "value": { "lit": "Left" },
                      "properties": { "gridColumn": 0, "gridRow": 0 }
                    },
                    {
                      "name": "label",
                      "value": { "lit": "Span" },
                      "properties": { "gridColumn": 0, "gridRow": 1, "gridColumnSpan": 2 }
                    }
                  ]
                }
              }
            }
            """);

        var grid = Assert.IsType<MauiReactor.Grid>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(grid);
        Assert.Equal(1, Assigned(children[0], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(0, Assigned(children[0], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(0, Assigned(children[1], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(0, Assigned(children[1], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(0, Assigned(children[2], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(1, Assigned(children[2], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(2, Assigned(children[2], Microsoft.Maui.Controls.Grid.ColumnSpanProperty));
    }

    [Fact]
    public void Render_keeps_a_grid_row_span()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "grid-row-span",
              "pages": {
                "home": {
                  "name": "grid",
                  "properties": { "columns": "*,*", "rows": "Auto,Auto" },
                  "children": [
                    {
                      "name": "label",
                      "value": { "lit": "Tall" },
                      "properties": { "gridColumn": 0, "gridRow": 0, "gridRowSpan": 2 }
                    },
                    {
                      "name": "label",
                      "value": { "lit": "Top" },
                      "properties": { "gridColumn": 1, "gridRow": 0 }
                    },
                    {
                      "name": "label",
                      "value": { "lit": "Bottom" },
                      "properties": { "gridColumn": 1, "gridRow": 1 }
                    }
                  ]
                }
              }
            }
            """);

        var grid = Assert.IsType<MauiReactor.Grid>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(grid);
        Assert.Equal(0, Assigned(children[0], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(0, Assigned(children[0], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(2, Assigned(children[0], Microsoft.Maui.Controls.Grid.RowSpanProperty));
        Assert.Equal(1, Assigned(children[1], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(1, Assigned(children[2], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(1, Assigned(children[2], Microsoft.Maui.Controls.Grid.RowProperty));
    }

    [Fact]
    public void Render_places_a_rebuilt_grid_child_by_its_index()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "grid-rebuilt-cell",
              "pages": {
                "home": {
                  "name": "grid",
                  "children": [
                    { "name": "label", "value": { "lit": "A" } },
                    { "name": "label", "value": { "lit": "B" } },
                    { "name": "label", "value": "title" }
                  ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.Grid>(Forge.Render(document, "home", Data("""{ "title": "One" }"""), state));
        var laid = Nodes(first);

        var second = Assert.IsType<MauiReactor.Grid>(Forge.Render(document, "home", Data("""{ "title": "Two" }"""), state));
        var again = Nodes(second);

        Assert.NotSame(first, second);
        Assert.Same(laid[0], again[0]);
        Assert.Same(laid[1], again[1]);
        Assert.NotSame(laid[2], again[2]);
        Assert.Equal(0, Assigned(again[0], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(0, Assigned(again[0], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(0, Assigned(again[1], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(1, Assigned(again[1], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(1, Assigned(again[2], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal(0, Assigned(again[2], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal("Two", Assigned(again[2], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_keeps_a_document_grid_cell_when_a_sibling_is_rebuilt()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "grid-authored-reuse",
              "pages": {
                "home": {
                  "name": "grid",
                  "children": [
                    {
                      "name": "label",
                      "value": { "lit": "A" },
                      "properties": { "gridColumn": 1, "gridRow": 0 }
                    },
                    { "name": "label", "value": "title" }
                  ]
                }
              }
            }
            """);
        var state = ScreenState.From(document, "home");
        var first = Assert.IsType<MauiReactor.Grid>(Forge.Render(document, "home", Data("""{ "title": "One" }"""), state));
        var laid = Nodes(first);

        var second = Assert.IsType<MauiReactor.Grid>(Forge.Render(document, "home", Data("""{ "title": "Two" }"""), state));
        var again = Nodes(second);

        Assert.NotSame(first, second);
        Assert.Same(laid[0], again[0]);
        Assert.Equal(1, Assigned(again[0], Microsoft.Maui.Controls.Grid.ColumnProperty));
        Assert.Equal(0, Assigned(again[0], Microsoft.Maui.Controls.Grid.RowProperty));
        Assert.Equal("Two", Assigned(again[1], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_sets_absolute_layout_flags()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "absolute-flags",
              "pages": {
                "home": {
                  "name": "absoluteLayout",
                  "children": [
                    {
                      "name": "label",
                      "value": { "lit": "None" },
                      "properties": { "absoluteLayoutFlags": "None" }
                    },
                    {
                      "name": "label",
                      "value": { "lit": "PositionProportional" },
                      "properties": { "absoluteLayoutFlags": "PositionProportional" }
                    }
                  ]
                }
              }
            }
            """);

        var layout = Assert.IsType<MauiReactor.AbsoluteLayout>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(layout);
        Assert.Equal(Microsoft.Maui.Layouts.AbsoluteLayoutFlags.None, Assigned(children[0], Microsoft.Maui.Controls.AbsoluteLayout.LayoutFlagsProperty));
        Assert.Equal(Microsoft.Maui.Layouts.AbsoluteLayoutFlags.PositionProportional, Assigned(children[1], Microsoft.Maui.Controls.AbsoluteLayout.LayoutFlagsProperty));
    }

    [Fact]
    public void Render_places_an_absolute_child_and_builds_its_shadow()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "absolute-shadow",
              "pages": {
                "home": {
                  "name": "absoluteLayout",
                  "children": [
                    {
                      "name": "boxView",
                      "properties": {
                        "absoluteLayoutBounds": { "x": 12, "y": 16, "width": 180, "height": 100 },
                        "shadow": {
                          "brush": "#000000",
                          "radius": 12,
                          "opacity": 0.16,
                          "offset": { "x": 0, "y": 6 }
                        }
                      }
                    }
                  ]
                }
              }
            }
            """);

        var layout = Assert.IsType<MauiReactor.AbsoluteLayout>(Forge.Render(document, "home", Data("{}")));
        var box = Assert.IsType<MauiReactor.BoxView>(Nodes(layout)[0]);
        Assert.Equal(new Rect(12, 16, 180, 100), Assigned(box, Microsoft.Maui.Controls.AbsoluteLayout.LayoutBoundsProperty));
        var shadow = Assert.IsType<MauiReactor.Shadow>(((MauiReactor.IVisualElement)box).Shadow);
        Assert.Equal(Color.FromArgb("#000000"), Assert.IsType<SolidColorBrush>(Assigned(shadow, Microsoft.Maui.Controls.Shadow.BrushProperty)).Color);
        Assert.Equal(12f, Assigned(shadow, Microsoft.Maui.Controls.Shadow.RadiusProperty));
        Assert.Equal(0.16f, Assigned(shadow, Microsoft.Maui.Controls.Shadow.OpacityProperty));
        Assert.Equal(new Point(0, 6), Assigned(shadow, Microsoft.Maui.Controls.Shadow.OffsetProperty));
    }

    [Fact]
    public void Render_builds_column_and_row_collections()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "grid-tracks",
              "pages": {
                "home": {
                  "name": "grid",
                  "properties": { "columns": "*,Auto,100", "rows": "Auto,*" }
                }
              }
            }
            """);

        var grid = Assert.IsType<MauiReactor.Grid>(Forge.Render(document, "home", Data("{}")));
        Assert.Equal("*,Auto,100", ((MauiReactor.IGrid)grid).ColumnDefinitions);
        Assert.Equal("Auto,*", ((MauiReactor.IGrid)grid).RowDefinitions);
    }

    [Fact]
    public void Render_sets_a_round_stroke_and_a_dash_list()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "border-stroke",
              "pages": {
                "home": {
                  "name": "border",
                  "properties": {
                    "strokeShape": { "type": "RoundRectangle", "cornerRadius": 8 },
                    "strokeDashArray": "4,2"
                  }
                }
              }
            }
            """);

        var border = Assert.IsType<MauiReactor.Border>(Forge.Render(document, "home", Data("{}")));
        var shape = Assert.IsType<MauiReactor.Shapes.RoundRectangle>(((MauiReactor.IBorder)border).StrokeShape);
        Assert.Equal(new CornerRadius(8), Assigned(shape, Microsoft.Maui.Controls.Shapes.RoundRectangle.CornerRadiusProperty));
        var dashes = Assert.IsType<DoubleCollection>(Assigned(border, Microsoft.Maui.Controls.Border.StrokeDashArrayProperty));
        Assert.Equal([4d, 2d], dashes);
    }

    [Fact]
    public void Render_clips_a_visual_to_a_rectangle()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "clip",
              "pages": {
                "home": {
                  "name": "boxView",
                  "properties": {
                    "clip": { "type": "Rectangle", "x": 1, "y": 2, "width": 40, "height": 20 }
                  }
                }
              }
            }
            """);

        var box = Assert.IsType<MauiReactor.BoxView>(Forge.Render(document, "home", Data("{}")));
        var clip = Assert.IsType<MauiReactor.Shapes.RectangleGeometry>(((MauiReactor.IVisualElement)box).Clip);
        Assert.Equal(new Rect(1, 2, 40, 20), Assigned(clip, Microsoft.Maui.Controls.Shapes.RectangleGeometry.RectProperty));
    }

    [Fact]
    public void Render_builds_formatted_text()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "formatted",
              "pages": {
                "home": {
                  "name": "label",
                  "properties": {
                    "formattedText": {
                      "lead": { "text": "Hello ", "textColor": "#111111" },
                      "name": { "text": "Ada", "fontAttributes": "Bold", "fontSize": 18 }
                    }
                  }
                }
              }
            }
            """);

        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(document, "home", Data("{}")));
        var formatted = Assert.IsType<Microsoft.Maui.Controls.FormattedString>(Assigned(label, Microsoft.Maui.Controls.Label.FormattedTextProperty));
        Assert.Equal("Hello ", formatted.Spans[0].Text);
        Assert.Equal(Color.FromArgb("#111111"), formatted.Spans[0].TextColor);
        Assert.Equal("Ada", formatted.Spans[1].Text);
        Assert.Equal(Microsoft.Maui.Controls.FontAttributes.Bold, formatted.Spans[1].FontAttributes);
        Assert.Equal(18, formatted.Spans[1].FontSize);
    }

    [Fact]
    public void Render_sets_button_content_layout()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "content-layout",
              "pages": {
                "home": {
                  "name": "button",
                  "properties": { "contentLayout": { "position": "Top", "spacing": 8 } }
                }
              }
            }
            """);

        var button = Assert.IsType<MauiReactor.Button>(Forge.Render(document, "home", Data("{}")));
        var layout = (Microsoft.Maui.Controls.Button.ButtonContentLayout)Assigned(button, Microsoft.Maui.Controls.Button.ContentLayoutProperty)!;
        Assert.Equal(Microsoft.Maui.Controls.Button.ButtonContentLayout.ImagePosition.Top, layout.Position);
        Assert.Equal(8, layout.Spacing);
    }

    [Fact]
    public void Render_sets_a_grid_items_layout()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "items-layout",
              "pages": {
                "home": {
                  "name": "collectionView",
                  "properties": {
                    "itemsLayout": { "orientation": "Vertical", "span": 2, "verticalItemSpacing": 6 }
                  }
                }
              }
            }
            """);

        var view = Assert.IsType<MauiReactor.CollectionView>(Forge.Render(document, "home", Data("{}")));
        var layout = Assert.IsType<MauiReactor.VerticalGridItemsLayout>(((MauiReactor.IStructuredItemsView)view).ItemsLayout);
        Assert.Equal(2, Assigned(layout, Microsoft.Maui.Controls.GridItemsLayout.SpanProperty));
        Assert.Equal(6d, Assigned(layout, Microsoft.Maui.Controls.GridItemsLayout.VerticalItemSpacingProperty));
    }

    [Fact]
    public void Render_sets_picker_items_and_a_radio_value()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "choices",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "picker", "properties": { "itemsSource": "Red,Green" } },
                    { "name": "radioButton", "properties": { "value": "red" } },
                    { "name": "indicatorView", "properties": { "itemsSource": { "path": "dots" } } }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("""{ "dots": ["One", "Two"] }""")));
        var children = Nodes(stack);
        Assert.Equal(["Red", "Green"], ((MauiReactor.IPicker)children[0]).ItemsSource);
        Assert.Equal("red", Assigned(children[1], Microsoft.Maui.Controls.RadioButton.ValueProperty));
        var dots = ((MauiReactor.IIndicatorView)children[2]).ItemsSource;
        Assert.Equal<object?>(["One", "Two"], dots!.Value!.Cast<object?>());
    }

    [Fact]
    public void Render_sets_selection_and_the_current_item()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "selection",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    {
                      "name": "collectionView",
                      "properties": { "selectedItem": "Ada", "selectedItems": "Ada,Grace" }
                    },
                    { "name": "carouselView", "properties": { "currentItem": 2 } }
                  ]
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
        var children = Nodes(stack);
        Assert.Equal("Ada", Assigned(children[0], Microsoft.Maui.Controls.SelectableItemsView.SelectedItemProperty));
        var selected = Assert.IsAssignableFrom<System.Collections.IEnumerable>(((MauiReactor.ISelectableItemsView)children[0]).SelectedItems);
        Assert.Equal<object?>(["Ada", "Grace"], selected.Cast<object?>());
        Assert.Equal(2d, Assigned(children[1], Microsoft.Maui.Controls.CarouselView.CurrentItemProperty));
    }

    [Fact]
    public void Render_applies_safe_area_edges()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "safe-area",
              "pages": {
                "home": {
                  "name": "vStack",
                  "properties": {
                    "safeAreaEdges": { "left": "None", "top": "Container", "right": "SoftInput, Container", "bottom": "All" }
                  }
                }
              }
            }
            """);

        var stack = Assert.IsType<MauiReactor.VStack>(Forge.Render(document, "home", Data("{}")));
        var edges = Assert.IsType<Microsoft.Maui.SafeAreaEdges>(Assigned(stack, Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty));
        Assert.Equal(Microsoft.Maui.SafeAreaRegions.None, edges.Left);
        Assert.Equal(Microsoft.Maui.SafeAreaRegions.Container, edges.Top);
        Assert.Equal(Microsoft.Maui.SafeAreaRegions.SoftInput | Microsoft.Maui.SafeAreaRegions.Container, edges.Right);
        Assert.Equal(Microsoft.Maui.SafeAreaRegions.All, edges.Bottom);
    }

    [Theory]
    [InlineData("vScrollView", Microsoft.Maui.ScrollOrientation.Vertical)]
    [InlineData("hScrollView", Microsoft.Maui.ScrollOrientation.Horizontal)]
    public void Render_sets_scroll_orientation(string name, Microsoft.Maui.ScrollOrientation orientation)
    {
        Forge.ClearComponents();
        var view = Assert.IsType<MauiReactor.ScrollView>(Forge.Render(Forge.Parse(Document(name)), "home", Data("{}")));
        Assert.Equal(orientation, Assigned(view, Microsoft.Maui.Controls.ScrollView.OrientationProperty));
    }

    [Fact]
    public void Render_wraps_several_border_children()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "border-two",
              "pages": {
                "home": {
                  "name": "border",
                  "children": [
                    { "name": "label", "value": { "lit": "One" } },
                    { "name": "label", "value": { "lit": "Two" } }
                  ]
                }
              }
            }
            """);

        var border = Assert.IsType<MauiReactor.Border>(Forge.Render(document, "home", Data("{}")));
        var stack = Assert.IsType<MauiReactor.VStack>(Assert.Single(Nodes(border)));
        Assert.Equal(2, Nodes(stack).Length);
    }

    [Fact]
    public void Render_repeats_a_carousel_row()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "carousel-rows",
              "pages": {
                "home": {
                  "name": "carouselView",
                  "items": "rows",
                  "children": [ { "name": "label", "value": "title" } ]
                }
              }
            }
            """);

        var carousel = Assert.IsType<MauiReactor.CarouselView>(Forge.Render(document, "home", Data("""
            { "rows": [ { "title": "One" }, { "title": "Two" } ] }
            """)));
        var items = ((MauiReactor.IItemsView)carousel).ItemsSource;
        Assert.NotNull(items);
        var rows = items.Cast<object>().Select(item => item is RowCache.Slot slot ? slot.Visual : (VisualNode)item).ToArray();
        Assert.Equal(2, rows.Length);
        Assert.Equal("One", Assigned(rows[0], Microsoft.Maui.Controls.Label.TextProperty));
        Assert.Equal("Two", Assigned(rows[1], Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_does_not_let_a_template_replace_a_border()
    {
        Forge.ClearComponents();
        Forge.Component("mark", (_, _) => new MauiReactor.Label().Text("replaced"));
        var document = Forge.Parse("""
            {
              "version": "border-template",
              "components": { "border": { "name": "mark" } },
              "pages": {
                "home": {
                  "name": "border",
                  "children": [ { "name": "mark" } ]
                }
              }
            }
            """);

        var border = Assert.IsType<MauiReactor.Border>(Forge.Render(document, "home", Data("{}")));
        var child = Assert.IsType<MauiReactor.Label>(Assert.Single(Nodes(border)));
        Assert.Equal("replaced", Assigned(child, Microsoft.Maui.Controls.Label.TextProperty));
    }

    [Fact]
    public void Render_sets_a_description_and_a_heading_level()
    {
        Forge.ClearComponents();
        var document = Forge.Parse("""
            {
              "version": "semantics",
              "pages": {
                "home": {
                  "name": "label",
                  "value": { "lit": "Prayers" },
                  "properties": {
                    "headingLevel": "level1",
                    "semanticDescription": { "path": "hint" }
                  }
                }
              }
            }
            """);

        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(document, "home", Data("""{ "hint": "Closes this page" }""")));
        Assert.Equal("Closes this page", Assigned(label, SemanticProperties.DescriptionProperty));
        Assert.Equal(Microsoft.Maui.SemanticHeadingLevel.Level1, Assigned(label, SemanticProperties.HeadingLevelProperty));

        var literal = Forge.Parse("""
            {
              "version": "semantics-literal",
              "pages": {
                "home": {
                  "name": "label",
                  "properties": {
                    "headingLevel": "none",
                    "semanticDescription": "Closes this page"
                  }
                }
              }
            }
            """);
        var plain = Assert.IsType<MauiReactor.Label>(Forge.Render(literal, "home", Data("{}")));
        Assert.Equal("Closes this page", Assigned(plain, SemanticProperties.DescriptionProperty));
        Assert.Equal(Microsoft.Maui.SemanticHeadingLevel.None, Assigned(plain, SemanticProperties.HeadingLevelProperty));
    }

    private static string Document(string name) => $$"""
        {
          "version": "primitive-{{name}}",
          "pages": {
            "home": {
              "name": "{{name}}",
              "value": { "lit": "Sample" },
              "properties": { "backgroundColor": "#FFFFFF" },
              "children": [ { "name": "label", "value": { "lit": "Child" } } ]
            }
          }
        }
        """;

    private static List<string> Choices(MauiReactor.Picker picker)
    {
        var source = ((MauiReactor.IPicker)picker).ItemsSource;
        Assert.NotNull(source);
        var choices = new List<string>();
        foreach (var item in source)
        {
            choices.Add(Assert.IsType<string>(item));
        }

        return choices;
    }

    private static JsonNode Data(string json) =>
        JsonNode.Parse(json) ?? throw new InvalidOperationException("Expected a JSON document.");

    private static object? Assigned(MauiReactor.VisualNode node, BindableProperty property)
    {
        var bag = Bag(node);
        return bag.Contains(property) ? bag[property] : null;
    }

    private static IDictionary Bag(MauiReactor.VisualNode node)
    {
        var field = typeof(MauiReactor.VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) as IDictionary
            ?? throw new InvalidOperationException("MauiReactor did not keep the property bag.");
    }

    private static MauiReactor.VisualNode[] Nodes(MauiReactor.VisualNode node)
    {
        var value = ChildField(node.GetType())?.GetValue(node);
        return value is System.Collections.IEnumerable items
            ? [.. items.Cast<MauiReactor.VisualNode>()]
            : throw new InvalidOperationException("MauiReactor did not keep the child list.");
    }

    private static FieldInfo? ChildField(Type? type)
    {
        while (type is not null)
        {
            var field = type.GetField("_internalChildren", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field is not null)
            {
                return field;
            }

            type = type.BaseType;
        }

        return null;
    }
}
