namespace Api.Forge;

/// <summary>
/// Maps one property document per example.
/// </summary>
public static class GetPropertiesEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.Properties.FontSize.Map(routes);
        global::Api.Forge.Properties.TextColor.Map(routes);
        global::Api.Forge.Properties.IsVisible.Map(routes);
        global::Api.Forge.Properties.CornerRadius.Map(routes);
        global::Api.Forge.Properties.Picker.Map(routes);
        global::Api.Forge.Properties.Collection.Map(routes);
        global::Api.Forge.Properties.Empty.Map(routes);
        global::Api.Forge.Properties.Indicator.Map(routes);
        global::Api.Forge.Properties.Stroke.Map(routes);
        global::Api.Forge.Properties.Clip.Map(routes);
        global::Api.Forge.Properties.ContentLayout.Map(routes);
        global::Api.Forge.Properties.ItemsLayout.Map(routes);
        global::Api.Forge.Properties.SafeArea.Map(routes);
    }
}
