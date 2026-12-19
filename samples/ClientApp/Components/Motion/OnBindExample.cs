using Microsoft.Maui.ApplicationModel;
using Reactor.Motion;
using ReactorForge.Motion;

namespace ClientApp.Components.Motion;

/// <summary>
/// OnBind receives the player named on-bind and calls Forward. The label starts at Waiting and reads Bound.
/// </summary>
internal sealed class OnBindExample : Component
{
    private const string Id = "on-bind";

    private string _status = "Waiting";

    private bool _started;

    public override VisualNode Render()
    {
        ForgeMotion.OnBind(Bound);
        return MotionChrome.Page("On bind", "/motion/on-bind", notice: _status);
    }

    protected override void OnWillUnmount() => ForgeMotion.OnBind(null);

    private void Bound(string? id, MotionPlayer player)
    {
        if (!string.Equals(id, Id, StringComparison.Ordinal) || _started)
        {
            return;
        }

        _started = true;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _status = "Bound";
            Invalidate();
            player.Forward();
        });
    }
}
