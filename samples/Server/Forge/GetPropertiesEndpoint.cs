namespace Server.Forge;

/// <summary>
/// Maps one property document per example.
/// </summary>
public static class GetPropertiesEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Properties.FontSize.Map(routes);
        Properties.TextColor.Map(routes);
        Properties.IsVisible.Map(routes);
        Properties.CornerRadius.Map(routes);
        Properties.Picker.Map(routes);
        Properties.Collection.Map(routes);
        Properties.Empty.Map(routes);
        Properties.Indicator.Map(routes);
        Properties.Stroke.Map(routes);
        Properties.Clip.Map(routes);
        Properties.ContentLayout.Map(routes);
        Properties.ItemsLayout.Map(routes);
        Properties.SafeArea.Map(routes);
        Properties.Heading.Map(routes);
    }
}
