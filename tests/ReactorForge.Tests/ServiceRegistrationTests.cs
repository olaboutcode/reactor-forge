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

    private static ServiceProvider Provider(Action<ForgeBuilder>? configure = null)
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseReactorForge(configure);
        return builder.Services.BuildServiceProvider();
    }
}
