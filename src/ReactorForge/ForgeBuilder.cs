namespace ReactorForge;

/// <summary>
/// Configuration for an app that renders Reactor.Forge documents.
/// The catalog primitives are already registered. The callback adds the app's components.
/// <see cref="ConfigureClient"/> overrides the client <c>UseReactorForge</c> creates for <see cref="IForgeService"/>.
/// <see cref="ConfigureCache"/> sets the document store and the policy for <c>Load</c>.
/// Motion is a later call on this builder from Reactor.Forge.Motion.
/// </summary>
public sealed class ForgeBuilder
{
    private Action<HttpClient>? _configureClient;

    private ForgeCache? _cache;

    internal ForgeBuilder()
    {
    }

    /// <summary>
    /// Overrides the client <c>UseReactorForge</c> creates, or sets its base address and default headers.
    /// That client already times out after 10 seconds. A later call replaces this action.
    /// </summary>
    public ForgeBuilder ConfigureClient(Action<HttpClient> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        _configureClient = configure;
        return this;
    }

    /// <summary>
    /// Sets the document cache. The callback receives one <see cref="ForgeCache"/> and each call returns that same instance.
    /// A later call replaces this configuration. The policy starts at <see cref="ForgeCachePolicy.None"/>.
    /// A policy other than <see cref="ForgeCachePolicy.None"/> with no store uses <see cref="ForgeFileCacheStore"/> under the MAUI cache directory.
    /// </summary>
    public ForgeBuilder ConfigureCache(Action<ForgeCache> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        var cache = new ForgeCache();
        configure(cache);
        _cache = cache;
        return this;
    }

    /// <summary>
    /// Adds a factory for <paramref name="name"/>, or replaces the one already registered.
    /// The factory receives the resolved value and the rendered children.
    /// It does not receive the properties map.
    /// </summary>
    public ForgeBuilder Component(string name, ComponentFactory factory)
    {
        Forge.Component(name, factory);
        return this;
    }

    /// <summary>
    /// Adds a factory for <paramref name="name"/>, or replaces the one already registered.
    /// The factory receives the resolved value, the rendered children, and the evaluated properties.
    /// </summary>
    public ForgeBuilder Component(string name, ComponentPropertiesFactory factory)
    {
        Forge.Component(name, factory);
        return this;
    }

    internal void ApplyClient(HttpClient client) => _configureClient?.Invoke(client);

    internal ForgeCache? CacheSettings => _cache;
}
