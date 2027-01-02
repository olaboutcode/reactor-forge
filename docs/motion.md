# Motion

Motion is an adapter.

- `Reactor.Forge`, `Reactor.Forge.Document`, and `Reactor.Forge.DSL` do not read or play a recipe.
- `Reactor.Forge.Motion.DSL` records Reactor.Motion calls, including `Timeline`, and reads and writes the `motions` array. An unknown call fails there.
- `Reactor.Forge.Motion` replays a recipe through `Motion.Define` or `Motion.Timeline` after the children exist.

An app that skips `ConfigureMotion` leaves the array unread.

## Attach a recipe

Call `ConfigureMotion` inside `UseReactorForge` before the first parse. `ForgeView` uses `Forge.Parse`, so the callback has to be in place before that view loads.

Call `Motion` on the instance the document stores, after a page title or any other `with`. A later `with` drops the attachment. The same rule applies to `OnTap` for a player call.

`ForgeMotionDsl.Write` emits the `motions` array and the `player` object, and sets `version` from that JSON. The core serializer leaves both out. A document with no motions has the same hex either way. A changed motion changes the hex `Write` returns.

```csharp
using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

var card = ForgeDsl.VStack(
        ForgeDsl.Label(ForgeDsl.Path("title")).Id("title"),
        ForgeDsl.Label(ForgeDsl.Path("note")).Id("note"))
    .Motion(
        ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(280).WithDelay(80)).Target("title"),
        ForgeMotionDsl.Timeline(duration: 280, easing: "cubicOut", delay: 300)
            .Add(ForgeMotionDsl.Define(motion => motion.FadeIn().SlideIn(SlideFrom.Left, 48)), id: "intro")
            .Then(ForgeMotionDsl.Define(motion => motion.Scale(1, 1.12).WithDuration(200)), "pulse")
            .Target("note"));

var json = ForgeMotionDsl.Write(ForgeDsl.Document().Page("show", card));
```

`id` on the recipe names its `MotionPlayer`. A beat `id` is a different name. `target` is the child `id` that `Bind` uses as the view name. When `target` is omitted, the recipe binds to the node that carries it. `timeline` calls `Motion.Timeline`. Without it, `steps` run through `Motion.Define`.

## Control the player

`BindMotion` does not start playback. `ForgeMotion.OnBind` receives the `MotionPlayer` when the view loads. The first argument is the motion `id`, or null when the recipe has none. Call `Forward`, `Reverse`, `Pause`, `Reset`, or `Resume` on that player. `Forward` on a finished player does nothing until `Reset`. A node the next render reuses is not bound again, so a player already started keeps running. A node built again binds and stays stopped. A reused child still satisfies a parent target.

```csharp
using Reactor.Motion;
using ReactorForge.Motion;

MotionPlayer? player;
ForgeMotion.OnBind((id, bound) =>
{
    if (id == "intro")
    {
        player = bound;
    }
});

builder.UseReactorForge(c => c.ConfigureMotion());
```

A document button carries a `player` object with one call: `forward`, `reverse`, `pause`, `reset`, or `resume`. The value is the motion id. `OnTap` is the last call on the button. A tap before the view loads does nothing.

```csharp
var intro = ForgeMotionDsl.Player("intro", ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(280)));
var page = ForgeDsl.VStack(
    ForgeDsl.Label(ForgeDsl.Path("title")).Motion(intro),
    ForgeDsl.Button(ForgeDsl.Lit("Play")).OnTap(ForgeMotionDsl.Forward(intro)),
    ForgeDsl.Button(ForgeDsl.Lit("Reverse")).OnTap(ForgeMotionDsl.Reverse(intro)),
    ForgeDsl.Button(ForgeDsl.Lit("Reset")).OnTap(ForgeMotionDsl.Reset(intro)));
```

`Transform`, `OnBeat`, and the other recipe callbacks are not document calls. Drag, pinch, press, and scrub stay in the app. The step keys, easings, and springs are listed in the [reference](reference.md#motion).
