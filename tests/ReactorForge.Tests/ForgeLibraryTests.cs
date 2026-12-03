namespace ReactorForge.Tests;

public sealed class ForgeLibraryTests
{
    [Fact]
    public void Name_is_reactor_forge()
    {
        Assert.Equal("Reactor.Forge", ForgeLibrary.Name);
        Assert.Equal("page", ForgeLibrary.TypeName(new Component { Type = "page" }));
    }
}
