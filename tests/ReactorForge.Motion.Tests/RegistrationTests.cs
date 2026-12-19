using System.Runtime.CompilerServices;
using Microsoft.Maui.Hosting;
using ReactorForge.Document;

namespace ReactorForge.Motion.Tests;

public sealed class RegistrationTests
{
    private static readonly ForgeDocument Unread = Forge.Parse(Document("motion-registration-off"));

    [ModuleInitializer]
    internal static void ReadBeforePlayback() => _ = Unread;

    [Fact]
    public void ConfigureMotion_keeps_the_motions_array()
    {
        Assert.Empty(Unread.Pages["show"].Motions());

        var builder = MauiApp.CreateBuilder();
        builder.UseReactorForge(forge => forge.ConfigureMotion());

        var kept = Forge.Parse(Document(Guid.NewGuid().ToString("N")));
        var motion = Assert.Single(kept.Pages["show"].Motions());
        Assert.True(motion.Steps[0] is FadeIn);
    }

    private static string Document(string version) => $$"""
        {
          "version": "{{version}}",
          "pages": {
            "show": {
              "name": "label",
              "value": "title",
              "motions": [
                { "steps": [ { "fadeIn": true } ] }
              ]
            }
          }
        }
        """;
}
