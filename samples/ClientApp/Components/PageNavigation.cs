namespace ClientApp.Components;

/// <summary>
/// Pushes, presents, and pops sample pages from a synchronous tap.
/// A sheet is a modal. Pop dismisses a modal when one is open.
/// The handler is <see cref="Action"/>, so the task is observed here.
/// </summary>
internal static class PageNavigation
{
    /// <summary>
    /// The navigation stack for the sample. Set when the host page is created.
    /// </summary>
    internal static class SampleNavigation
    {
        public static INavigation? Current { get; set; }
    }

    public static void Push<TPage>()
        where TPage : Component, new()
    {
        var navigation = SampleNavigation.Current;
        if (navigation is null)
        {
            return;
        }

        Run(() => navigation.PushAsync<TPage>());
    }

    public static void Push<TPage, TProps>(Action<TProps> configure)
        where TPage : Component, new()
        where TProps : class, new()
    {
        var navigation = SampleNavigation.Current;
        if (navigation is null)
        {
            return;
        }

        Run(() => navigation.PushAsync<TPage, TProps>(configure));
    }

    public static void PushModal<TPage, TProps>(Action<TProps> configure)
        where TPage : Component, new()
        where TProps : class, new()
    {
        var navigation = SampleNavigation.Current;
        if (navigation is null)
        {
            return;
        }

        Run(() => navigation.PushModalAsync<TPage, TProps>(configure));
    }

    public static void Pop()
    {
        var navigation = SampleNavigation.Current;
        if (navigation is null)
        {
            return;
        }

        if (navigation.ModalStack.Count > 0)
        {
            Run(() => navigation.PopModalAsync());
            return;
        }

        Run(() => navigation.PopAsync());
    }

    public static void Run(Func<Task> navigate)
    {
        _ = Observe(navigate());

        static async Task Observe(Task task)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }
    }
}
