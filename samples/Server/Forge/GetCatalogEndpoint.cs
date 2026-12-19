namespace Server.Forge;

/// <summary>
/// Maps one catalog document per primitive.
/// </summary>
public static class GetCatalogEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Catalog.VStack.Map(routes);
        Catalog.HStack.Map(routes);
        Catalog.Grid.Map(routes);
        Catalog.ScrollView.Map(routes);
        Catalog.VScrollView.Map(routes);
        Catalog.HScrollView.Map(routes);
        Catalog.Border.Map(routes);
        Catalog.ContentView.Map(routes);
        Catalog.AbsoluteLayout.Map(routes);
        Catalog.FlexLayout.Map(routes);
        Catalog.RefreshView.Map(routes);
        Catalog.CollectionView.Map(routes);
        Catalog.Key.Map(routes);
        Catalog.CarouselView.Map(routes);
        Catalog.Label.Map(routes);
        Catalog.Button.Map(routes);
        Catalog.Image.Map(routes);
        Catalog.ImageButton.Map(routes);
        Catalog.Entry.Map(routes);
        Catalog.Editor.Map(routes);
        Catalog.SearchBar.Map(routes);
        Catalog.CheckBox.Map(routes);
        Catalog.Switch.Map(routes);
        Catalog.Slider.Map(routes);
        Catalog.Stepper.Map(routes);
        Catalog.DatePicker.Map(routes);
        Catalog.TimePicker.Map(routes);
        Catalog.Picker.Map(routes);
        Catalog.RadioButton.Map(routes);
        Catalog.ProgressBar.Map(routes);
        Catalog.BoxView.Map(routes);
        Catalog.ActivityIndicator.Map(routes);
        Catalog.IndicatorView.Map(routes);
    }
}
