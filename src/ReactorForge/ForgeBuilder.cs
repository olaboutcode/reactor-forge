namespace ReactorForge;

/// <summary>
/// Configuration for an app that renders Reactor.Forge documents.
/// The catalog primitives are already registered. <c>RegisterComponent</c> adds a name or replaces one, including a built-in.
/// <see cref="ConfigureClient"/> overrides the client <c>UseReactorForge</c> creates for <see cref="IForgeService"/>.
/// <see cref="ConfigureCache"/> sets the document store and the policy for <c>Load</c>.
/// <c>ConfigureDocumentValidator</c> accepts or rejects a document before it is drawn.
/// <see cref="ConfigureDebug"/> sets the optional callback for parse, render, place, and bag decisions. It is off until the app sets it.
/// <see cref="ConfigureTokens"/> passes an empty map. The callback returns the map a <c>token</c> name reads when a node renders.
/// Motion is a later call on this builder from Reactor.Forge.Motion.
/// </summary>
public sealed class ForgeBuilder
{
    private Action<HttpClient>? _configureClient;

    private ForgeCache? _cache;

    private Func<string, ForgeDocument, CancellationToken, ValueTask<bool>>? _validate;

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
    /// Sets the check that runs after <c>Parse</c> and before a page is drawn.
    /// The hook receives the raw JSON, the parsed document, and the call's <see cref="CancellationToken"/>.
    /// <see langword="false"/> fails that load or render. A later call replaces this hook.
    /// </summary>
    public ForgeBuilder ConfigureDocumentValidator(Func<string, ForgeDocument, CancellationToken, bool> validate)
    {
        ArgumentNullException.ThrowIfNull(validate);
        return ConfigureDocumentValidator((json, document, cancellation) => new ValueTask<bool>(validate(json, document, cancellation)));
    }

    /// <summary>
    /// Sets the check that runs after <c>Parse</c> and before a page is drawn.
    /// The hook receives the raw JSON, the parsed document, and the call's <see cref="CancellationToken"/>.
    /// <see langword="false"/> fails that load or render. A later call replaces this hook.
    /// </summary>
    public ForgeBuilder ConfigureDocumentValidator(Func<string, ForgeDocument, CancellationToken, ValueTask<bool>> validate)
    {
        ArgumentNullException.ThrowIfNull(validate);
        _validate = validate;
        return this;
    }

    /// <summary>
    /// Sets the callback that observes parse, render, place, and bag decisions.
    /// The callback receives one <see cref="ForgeDebugEvent"/>. A later call replaces this callback.
    /// The callback stays off until the app sets it, and a null handler builds no event.
    /// </summary>
    public ForgeBuilder ConfigureDebug(Action<ForgeDebugEvent> onDebug)
    {
        ArgumentNullException.ThrowIfNull(onDebug);
        Internals.DebugHook.Handler = onDebug;
        return this;
    }

    /// <summary>
    /// Adds a factory for <paramref name="name"/>, or replaces the one already registered.
    /// The factory receives the resolved value and the rendered children.
    /// It does not receive the properties map.
    /// </summary>
    public ForgeBuilder RegisterComponent(string name, ComponentFactory factory)
    {
        Forge.Component(name, factory);
        return this;
    }

    /// <summary>
    /// Adds a factory for <paramref name="name"/>, or replaces the one already registered.
    /// The factory receives the resolved value, the rendered children, and the evaluated properties.
    /// A catalog name still applies its packed properties. The map then holds the custom properties.
    /// A name that is not a catalog primitive receives its properties and its custom properties.
    /// </summary>
    public ForgeBuilder RegisterComponent(string name, ComponentPropertiesFactory factory)
    {
        Forge.Component(name, factory);
        return this;
    }

    /// <summary>
    /// Replaces the token map. The callback receives one empty map and returns the map Render reads.
    /// Render resolves a <c>token</c> name to the literal stored here.
    /// A later call replaces the map, and the next render uses the new literals.
    /// </summary>
    public ForgeBuilder ConfigureTokens(Func<Dictionary<string, string>, Dictionary<string, string>> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        var tokens = new Dictionary<string, string>(StringComparer.Ordinal);
        Internals.Tokens.Replace(configure(tokens) ?? throw new ArgumentNullException(nameof(configure)));
        return this;
    }

    internal void ApplyClient(HttpClient client) => _configureClient?.Invoke(client);

    internal ForgeCache? CacheSettings => _cache;

    internal Func<string, ForgeDocument, CancellationToken, ValueTask<bool>>? DocumentValidator => _validate;
}
