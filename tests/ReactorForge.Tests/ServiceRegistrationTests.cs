using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;

namespace ReactorForge.Tests;

public sealed class ServiceRegistrationTests
{
    [Fact]
    public void UseReactorForge_registers_the_service()
    {
        using var provider = Provider();
        var service = Assert.IsType<ForgeService>(provider.GetRequiredService<IForgeService>());
        Assert.Equal(TimeSpan.FromSeconds(10), service.Client.Timeout);
    }

    [Fact]
    public void ConfigureClient_sets_the_client()
    {
        using var provider = Provider(forge => forge.ConfigureClient(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.BaseAddress = new Uri("http://localhost:5257/");
        }));
        var service = Assert.IsType<ForgeService>(provider.GetRequiredService<IForgeService>());
        Assert.Equal(TimeSpan.FromSeconds(30), service.Client.Timeout);
        Assert.Equal(new Uri("http://localhost:5257/"), service.Client.BaseAddress);
    }

    [Fact]
    public void ConfigureClient_rejects_a_null_action()
    {
        var error = Assert.Throws<ArgumentNullException>(() =>
            MauiApp.CreateBuilder().UseReactorForge(forge => forge.ConfigureClient(null!)));
        Assert.Equal("configure", error.ParamName);
    }

    [Fact]
    public void Cache_rejects_a_null_action()
    {
        var error = Assert.Throws<ArgumentNullException>(() =>
            MauiApp.CreateBuilder().UseReactorForge(forge => forge.ConfigureCache(null!)));
        Assert.Equal("configure", error.ParamName);
    }

    [Fact]
    public void Cache_resolves_the_store_when_the_service_is_created()
    {
        var store = new DictionaryCacheStore();
        var resolved = false;
        using var provider = Provider(forge => forge.ConfigureCache(fc => fc
            .Policy(ForgeCachePolicy.CacheFirst(TimeSpan.FromHours(1)))
            .Scope("ada")
            .Store(services =>
            {
                resolved = services is not null;
                return store;
            })));

        Assert.False(resolved);
        var service = Assert.IsType<ForgeService>(provider.GetRequiredService<IForgeService>());

        Assert.True(resolved);
        Assert.Same(store, service.Store);
        Assert.Equal("ada", service.Scope);
        Assert.Equal(ForgeCachePolicy.CacheFirst(TimeSpan.FromHours(1)), service.Policy);
    }

    [Fact]
    public void A_later_cache_call_replaces_the_configuration()
    {
        var first = new DictionaryCacheStore();
        var second = new DictionaryCacheStore();
        using var provider = Provider(forge => forge
            .ConfigureCache(cache => cache.Policy(ForgeCachePolicy.CacheOnly()).Scope("one").Store(first))
            .ConfigureCache(cache => cache.Policy(ForgeCachePolicy.NetworkFirst()).Scope("two").Store(second)));
        var service = Assert.IsType<ForgeService>(provider.GetRequiredService<IForgeService>());

        Assert.Same(second, service.Store);
        Assert.Equal("two", service.Scope);
        Assert.Equal(ForgeCachePolicy.NetworkFirst(), service.Policy);
    }

    [Fact]
    public void Cache_rejects_a_store_delegate_that_returns_null()
    {
        using var provider = Provider(forge => forge.ConfigureCache(cache => cache.Store(_ => null!)));

        var error = Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IForgeService>());

        Assert.Equal("The cache store is missing.", error.Message);
    }

    [Fact]
    public void Cache_without_a_store_reads_the_maui_cache_directory()
    {
        using var provider = Provider(forge => forge.ConfigureCache(cache => cache.Policy(ForgeCachePolicy.CacheOnly())));

        var error = Record.Exception(() => provider.GetRequiredService<IForgeService>());

        Assert.NotNull(error);
        Assert.Equal("NotImplementedInReferenceAssemblyException", error.GetType().Name);
    }

    [Fact]
    public void Validator_rejects_a_null_hook()
    {
        var error = Assert.Throws<ArgumentNullException>(() =>
            MauiApp.CreateBuilder().UseReactorForge(forge => forge.ConfigureDocumentValidator((Func<string, ForgeDocument, CancellationToken, bool>)null!)));

        Assert.Equal("validate", error.ParamName);
    }

    [Fact]
    public void A_later_validator_replaces_the_hook()
    {
        var first = 0;
        var second = 0;
        using var provider = Provider(forge => forge
            .ConfigureDocumentValidator((string _, ForgeDocument _, CancellationToken _) =>
            {
                first++;
                return true;
            })
            .ConfigureDocumentValidator((string _, ForgeDocument _, CancellationToken _) =>
            {
                second++;
                return false;
            }));
        var service = provider.GetRequiredService<IForgeService>();

        var phase = service.Render(ValidatorDocument, ValidatorData());

        Assert.Equal(0, first);
        Assert.Equal(1, second);
        Assert.Equal("The document was rejected.", phase is Failed failed ? failed.Message : throw new InvalidOperationException("Expected a failed phase."));
    }

    [Fact]
    public void Cache_none_without_a_store_leaves_the_store_empty()
    {
        using var provider = Provider(forge => forge.ConfigureCache(cache => cache.Policy(ForgeCachePolicy.None)));
        var service = Assert.IsType<ForgeService>(provider.GetRequiredService<IForgeService>());

        Assert.Null(service.Store);
        Assert.Equal(ForgeCachePolicy.None, service.Policy);
    }

    private const string ValidatorDocument = """
        {
          "version": "89-replace",
          "pages": { "home": { "name": "label", "value": { "lit": "One" } } }
        }
        """;

    private static JsonNode ValidatorData() =>
        JsonNode.Parse("{}") ?? throw new InvalidOperationException("Expected a JSON document.");

    private static ServiceProvider Provider(Action<ForgeBuilder>? configure = null)
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseReactorForge(configure);
        return builder.Services.BuildServiceProvider();
    }
}
