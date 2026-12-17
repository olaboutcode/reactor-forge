namespace ReactorForge;

/// <summary>
/// The policy, the scope, and the store for document loads.
/// <see cref="ForgeBuilder.ConfigureCache"/> passes one instance to the configuration callback.
/// Each call returns that same instance. A later <c>ConfigureCache</c> call replaces the whole configuration.
/// </summary>
public sealed class ForgeCache
{
    private ForgeCachePolicy _policy = ForgeCachePolicy.None;

    private string _scope = string.Empty;

    private IForgeCacheStore? _store;

    private Func<IServiceProvider, IForgeCacheStore>? _factory;

    internal ForgeCache()
    {
    }

    /// <summary>
    /// Uses <paramref name="policy"/> for loads that do not pass one of their own.
    /// The policy starts at <see cref="ForgeCachePolicy.None"/>.
    /// </summary>
    public ForgeCache Policy(ForgeCachePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        _policy = policy;
        return this;
    }

    /// <summary>
    /// Labels whose copy of a URL is stored.
    /// The default is an empty string. A load uses this label. The view does not replace it.
    /// </summary>
    public ForgeCache Scope(string scope)
    {
        ArgumentNullException.ThrowIfNull(scope);
        _scope = scope;
        return this;
    }

    /// <summary>
    /// Stores structure JSON in <paramref name="store"/>.
    /// A later call replaces the store. The service does not dispose it.
    /// </summary>
    public ForgeCache Store(IForgeCacheStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _store = store;
        _factory = null;
        return this;
    }

    /// <summary>
    /// Stores structure JSON in the store <paramref name="store"/> returns.
    /// The service calls the delegate when it is created. A later call replaces the store.
    /// </summary>
    public ForgeCache Store(Func<IServiceProvider, IForgeCacheStore> store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _factory = store;
        _store = null;
        return this;
    }

    internal ForgeCachePolicy PolicyValue => _policy;

    internal string ScopeValue => _scope;

    internal IForgeCacheStore? Resolve(IServiceProvider services)
    {
        return _factory is not { } factory
            ? _store
            : factory(services) ?? throw new InvalidOperationException("The cache store is missing.");
    }
}
