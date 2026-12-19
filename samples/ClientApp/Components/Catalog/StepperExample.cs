namespace ClientApp.Components.Catalog;

/// <summary>
/// The stepper value is 2.
/// </summary>
internal sealed class StepperExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Stepper")
            .Path("/catalog/stepper");
    }
}
