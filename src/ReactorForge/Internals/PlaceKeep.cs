using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Remembers a collection offset, an entry's focus, and a carousel index while a page renders.
/// The next render of that page writes them back onto the node with the same id.
/// </summary>
internal static class PlaceKeep
{
    [ThreadStatic]
    private static PlaceTable? _table;

    internal static void Use(PlaceTable table) => _table = table;

    internal static void Clear() => _table = null;

    internal static VisualNode Attach(VisualNode visual, ComponentNode node)
    {
        if (_table is not { } table || string.IsNullOrEmpty(node.Id))
        {
            return visual;
        }

        var id = node.Id;
        return visual switch
        {
            MauiReactor.CollectionView collection => Collection(collection, id, table),
            MauiReactor.CarouselView carousel => Carousel(carousel, id, table),
            MauiReactor.Entry entry => Entry(entry, id, table),
            _ => visual,
        };
    }

    private static MauiReactor.CollectionView Collection(MauiReactor.CollectionView collection, string id, PlaceTable table)
    {
        var view = collection.WithKey(id).OnScrolled((ItemsViewScrolledEventArgs args) =>
            table.Scroll(id, args.HorizontalOffset, args.VerticalOffset, args.FirstVisibleItemIndex));
        if (table.ScrollOf(id) is not PlaceTable.ScrollPlace scroll)
        {
            return view;
        }

        DebugHook.Report(ForgeDebugKind.PositionRestored, path: id, place: ForgePlace.Scroll);
        view.SetProperty(PlaceMark.HorizontalOffsetProperty, scroll.Horizontal);
        view.SetProperty(PlaceMark.VerticalOffsetProperty, scroll.Vertical);
        // ItemsView has no pixel scroll. The item index is what the loaded control can take.
        return view
            .ItemsUpdatingScrollMode(Microsoft.Maui.Controls.ItemsUpdatingScrollMode.KeepScrollOffset)
            .OnLoaded((object? sender, EventArgs _) => Later(sender, () => Scroll(sender, scroll.FirstVisible)));
    }

    private static MauiReactor.CarouselView Carousel(MauiReactor.CarouselView carousel, string id, PlaceTable table)
    {
        var view = carousel.WithKey(id).OnPositionChanged((PositionChangedEventArgs args) => table.Index(id, args.CurrentPosition));
        if (table.IndexOf(id) is not { } index)
        {
            return view;
        }

        DebugHook.Report(ForgeDebugKind.PositionRestored, path: id, place: ForgePlace.Carousel);
        return view.Position(index).OnLoaded((object? sender, EventArgs _) => Later(sender, () => Move(sender, index)));
    }

    private static MauiReactor.Entry Entry(MauiReactor.Entry entry, string id, PlaceTable table)
    {
        var view = entry
            .WithKey(id)
            .OnFocused((FocusEventArgs args) => table.Focus(id, args.IsFocused))
            .OnUnfocused((FocusEventArgs _) => table.Focus(id, false));
        if (!table.IsFocused(id))
        {
            return view;
        }

        DebugHook.Report(ForgeDebugKind.PositionRestored, path: id, place: ForgePlace.Focus);
        view.SetProperty(PlaceMark.FocusedProperty, true);
        return view.OnLoaded((object? sender, EventArgs _) => Later(sender, () => Focus(sender)));
    }

    private static void Scroll(object? sender, int first)
    {
        if (first < 0 || sender is not ItemsView items)
        {
            return;
        }

        items.ScrollTo(first, position: ScrollToPosition.Start, animate: false);
    }

    private static void Move(object? sender, int index)
    {
        if (sender is Microsoft.Maui.Controls.CarouselView carousel)
        {
            carousel.Position = index;
        }
    }

    private static void Focus(object? sender)
    {
        if (sender is VisualElement element)
        {
            element.Focus();
        }
    }

    private static void Later(object? sender, System.Action action)
    {
        if (sender is not BindableObject element)
        {
            return;
        }

        var dispatcher = element.Dispatcher;
        if (dispatcher is null)
        {
            action();
            return;
        }

        dispatcher.Dispatch(action);
    }
}
