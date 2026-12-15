namespace ReactorForge;

/// <summary>
/// Configuration for an app that renders Reactor.Forge documents.
/// The catalog primitives are already registered. The callback adds the app's components.
/// Motion is a later call on this builder from Reactor.Forge.Motion.
/// </summary>
public sealed class ForgeBuilder
{
    internal ForgeBuilder()
    {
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
}
