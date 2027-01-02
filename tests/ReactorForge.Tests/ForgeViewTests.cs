using System.Collections;
using System.Net;
using System.Reflection;
using System.Text.Json.Nodes;
using MauiReactor.Internals;

namespace ReactorForge.Tests;

public sealed class ForgeViewTests
{
    public ForgeViewTests() => Forge.ClearDocuments();

    [Fact]
    public void Render_shows_the_loading_view_before_the_document_loads()
    {
        using var services = Services(new CountingHandler("{}"));
        var view = new ForgeView();

        Assert.Equal("Loading the document.", Text(view.Render()));
    }

    [Fact]
    public void Render_uses_the_loading_view_that_was_provided()
    {
        using var services = Services(new CountingHandler("{}"));
        var view = new ForgeView().Loading(() => new MauiReactor.Label().Text("Wait"));

        Assert.Equal("Wait", Text(view.Render()));
    }

    [Fact]
    public async Task Load_shows_the_label_from_the_data()
    {
        var handler = new CountingHandler(Page("42-one", "title"));
        using var services = Services(handler);
        var seen = false;
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .Page("home")
            .Rendered(page =>
            {
                seen = true;
                return page;
            });
        Mount(view);
        await Done(view);
        var node = view.Render();

        Assert.True(seen);
        Assert.Equal("One", Text(node));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_data_value_renders_the_loaded_structure_again()
    {
        var handler = new CountingHandler(Page("42-data", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .Page("home");
        Mount(view);
        await Done(view);
        view.Data(Data("""{"title":"Two"}"""));
        Changed(view);

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_data_callback_stays_loading_until_it_completes()
    {
        var handler = new CountingHandler(Page("64-wait", "title"));
        using var services = Services(handler);
        var gate = new TaskCompletionSource<JsonNode?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(gate.Task.WaitAsync)
            .Page("home");
        Mount(view);

        Assert.True(view.State.Phase is Loading);
        Assert.Equal("Loading the document.", Text(view.Render()));
        Assert.Equal(0, handler.Count);

        gate.SetResult(Data("""{"title":"One"}"""));
        await Done(view);

        Assert.Equal("One", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_data_key_cancels_the_one_still_running()
    {
        var handler = new CountingHandler(Page("64-replace", "title"));
        using var services = Services(handler);
        var gate = new TaskCompletionSource<JsonNode?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .DataKey("one")
            .Data(gate.Task.WaitAsync)
            .Page("home");
        Mount(view);
        var first = view.State.Work ?? throw new InvalidOperationException("Expected a load.");
        view.DataKey("two").Data(_ => Task.FromResult<JsonNode?>(Data("""{"title":"Two"}""")));
        Changed(view);
        await Done(view);
        await first.WaitAsync(TimeSpan.FromSeconds(5));
        gate.SetResult(Data("""{"title":"One"}"""));

        Assert.Equal("Two", Text(view.Render()));
        Assert.True(view.State.Phase is Rendered);
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_url_cancels_the_data_callback()
    {
        var handler = new CountingHandler(Page("64-url", "title"));
        using var services = Services(handler);
        var gate = new TaskCompletionSource<JsonNode?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var view = new ForgeView()
            .Url("http://localhost/a")
            .Data(token =>
            {
                calls++;
                return calls == 1
                    ? gate.Task.WaitAsync(token)
                    : Task.FromResult<JsonNode?>(Data("""{"title":"Two"}"""));
            })
            .Page("home");
        Mount(view);
        var first = view.State.Work ?? throw new InvalidOperationException("Expected a load.");
        view.Url("http://localhost/b");
        Changed(view);
        await Done(view);
        await first.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal("Two", Text(view.Render()));
        Assert.True(view.State.Phase is Rendered);
        Assert.Equal(2, calls);
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_callback_exception_fails_the_view()
    {
        var handler = new CountingHandler(Page("64-fail", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(_ => Task.FromException<JsonNode?>(new InvalidOperationException("missing row")));
        Mount(view);
        await Done(view);

        Assert.Equal("missing row", FailedMessage(view));
        Assert.Equal(0, handler.Count);
    }

    [Fact]
    public async Task A_corrected_data_node_leaves_a_failed_callback()
    {
        var handler = new CountingHandler(Page("120-callback", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(_ => Task.FromException<JsonNode?>(new InvalidOperationException("missing row")));
        Mount(view);
        await Done(view);
        view.Data(Data("""{"title":"One"}"""));
        Changed(view);
        await Done(view);

        Assert.Equal("One", Text(view.Render()));
        Assert.True(view.State.Phase is Rendered);
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_failed_render_recovers_on_the_next_data_node()
    {
        var events = new List<ForgeDebugEvent>();
        DebugHook.Handler = events.Add;
        try
        {
            var handler = new CountingHandler(Lower("120-render"));
            using var services = Services(handler);
            var view = new ForgeView()
                .Url("http://localhost/forge")
                .Data(Data("""{"title":"One"}"""))
                .Page("home");
            Mount(view);
            await Done(view);
            view.Data(Data("""{"title":1}"""));
            Changed(view);
            Assert.Equal("toLower needs text.", FailedMessage(view));
            events.Clear();

            view.Data(Data("""{"title":"Three"}"""));
            Changed(view);

            Assert.Equal("three", Text(view.Render()));
            Assert.True(view.State.Phase is Rendered);
            Assert.Equal(1, handler.Count);
            Assert.Contains(
                events,
                static item => item.Kind == ForgeDebugKind.RenderStarted
                    && item.Reason is { } flags
                    && flags.HasFlag(ForgeRenderReason.DataChanged));
        }
        finally
        {
            DebugHook.Handler = null;
        }
    }

    [Fact]
    public async Task A_new_data_key_while_failed_fetches_again()
    {
        var handler = new CountingHandler(Lower("120-key"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .Page("home");
        Mount(view);
        await Done(view);
        view.Data(Data("""{"title":1}"""));
        Changed(view);
        Assert.Equal("toLower needs text.", FailedMessage(view));

        view.DataKey("retry").Data(_ => Task.FromResult<JsonNode?>(Data("""{"title":"Three"}""")));
        Changed(view);
        await Done(view);

        Assert.Equal("three", Text(view.Render()));
        Assert.True(view.State.Phase is Rendered);
        Assert.Equal(2, handler.Count);
    }

    [Fact]
    public async Task Refresh_after_failed_fetches_again()
    {
        var handler = new ScriptedHandler
        {
            Status = HttpStatusCode.InternalServerError,
            Body = "{}",
        };
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}"""));
        Mount(view);
        await Done(view);
        var failed = FailedMessage(view);
        Assert.Contains("500", failed, StringComparison.Ordinal);

        handler.Hold = true;
        handler.Status = HttpStatusCode.OK;
        handler.Body = Page("120-refresh", "title");
        view.Refresh();
        Assert.Equal(failed, FailedMessage(view));
        handler.Release();
        await Done(view);

        Assert.Equal("One", Text(view.Render()));
        Assert.True(view.State.Phase is Rendered);
        Assert.Equal(2, handler.Count);
    }

    [Fact]
    public async Task Refresh_replaces_a_second_failure()
    {
        var handler = new ScriptedHandler
        {
            Status = HttpStatusCode.InternalServerError,
            Body = "{}",
        };
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge");
        Mount(view);
        await Done(view);
        Assert.Contains("500", FailedMessage(view), StringComparison.Ordinal);

        handler.Status = HttpStatusCode.NotFound;
        view.Refresh();
        await Done(view);

        var message = FailedMessage(view);
        Assert.Contains("404", message, StringComparison.Ordinal);
        Assert.DoesNotContain("500", message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Refresh_cancels_the_callback_and_keeps_the_tree()
    {
        var handler = new CountingHandler(Page("120-keep", "title"));
        using var services = Services(handler);
        var waiting = new TaskCompletionSource<JsonNode?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var next = new TaskCompletionSource<JsonNode?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(token =>
            {
                calls++;
                return calls switch
                {
                    1 => Task.FromResult<JsonNode?>(Data("""{"title":"One"}""")),
                    2 => waiting.Task.WaitAsync(token),
                    _ => next.Task.WaitAsync(token),
                };
            })
            .Page("home");
        Mount(view);
        await Done(view);
        var tree = view.Render();
        view.Refresh();
        var running = view.State.Work ?? throw new InvalidOperationException("Expected a refresh.");
        Assert.Same(tree, view.Render());
        Assert.True(view.State.Phase is Rendered);

        view.Refresh();
        Assert.Same(tree, view.Render());
        Assert.True(view.State.Phase is Rendered);
        next.SetResult(Data("""{"title":"Two"}"""));
        await Done(view);
        await running.WaitAsync(TimeSpan.FromSeconds(5));
        waiting.SetResult(Data("""{"title":"Late"}"""));

        Assert.Equal("Two", Text(view.Render()));
        Assert.True(view.State.Phase is Rendered);
        Assert.Equal(3, calls);
        Assert.Equal(2, handler.Count);
    }

    [Fact]
    public async Task A_callback_that_returns_null_renders_an_empty_object()
    {
        var handler = new CountingHandler(Page("64-null", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(_ => Task.FromResult<JsonNode?>(null));
        Mount(view);
        await Done(view);

        Assert.Equal("", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_data_key_keeps_the_screen_state()
    {
        Forge.ClearComponents();
        var handler = new CountingHandler("""
            {
              "version": "64-keep",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "ready": "Off" },
                  "children": [
                    { "name": "label", "value": "state.ready" },
                    { "name": "label", "value": "title" },
                    {
                      "name": "button",
                      "actions": [ { "source": "tap", "set": { "ready": "On" } } ]
                    }
                  ]
                }
              }
            }
            """);
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .DataKey("one")
            .Data(_ => Task.FromResult<JsonNode?>(Data("""{"title":"One"}""")))
            .Page("home");
        Mount(view);
        await Done(view);
        Click(Nodes(view.Render())[2]);
        view.DataKey("two").Data(_ => Task.FromResult<JsonNode?>(Data("""{"title":"Two"}""")));
        Changed(view);
        await Done(view);
        var nodes = Nodes(view.Render());

        Assert.Equal("On", Value(nodes[0]));
        Assert.Equal("Two", Value(nodes[1]));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task The_same_data_key_does_not_run_a_new_lambda()
    {
        var handler = new CountingHandler(Page("119-same", "title"));
        using var services = Services(handler);
        var calls = 0;
        var first = LambdaView("show", () => calls++);
        Mount(first);
        await Done(first);
        var second = LambdaView("show", () => calls++);
        Adopt(first, second);

        Assert.Equal(1, calls);
        Assert.Equal("One", Text(second.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task The_same_data_key_does_not_cancel_the_callback_still_running()
    {
        var handler = new CountingHandler(Page("119-flight", "title"));
        using var services = Services(handler);
        var gate = new TaskCompletionSource<JsonNode?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var first = new ForgeView()
            .Url("http://localhost/forge")
            .DataKey("show")
            .Data(token =>
            {
                calls++;
                return gate.Task.WaitAsync(token);
            })
            .Page("home");
        Mount(first);
        var second = new ForgeView()
            .Url("http://localhost/forge")
            .DataKey("show")
            .Data(_ =>
            {
                calls++;
                return Task.FromResult<JsonNode?>(Data("""{"title":"Two"}"""));
            })
            .Page("home");
        Adopt(first, second);
        gate.SetResult(Data("""{"title":"One"}"""));
        await Done(second);

        Assert.Equal(1, calls);
        Assert.Equal("One", Text(second.Render()));
        Assert.True(second.State.Phase is Rendered);
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_missing_data_key_does_not_run_a_new_lambda()
    {
        var handler = new CountingHandler(Page("119-missing", "title"));
        using var services = Services(handler);
        var calls = 0;
        var first = LambdaView(null, () => calls++);
        Mount(first);
        await Done(first);
        var second = LambdaView(null, () => calls++);
        Adopt(first, second);

        Assert.Equal(1, calls);
        Assert.Equal("One", Text(second.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_data_key_on_a_loaded_page_completes_without_a_fetch()
    {
        var events = new List<ForgeDebugEvent>();
        DebugHook.Handler = events.Add;
        try
        {
            var handler = new CountingHandler(Page("119-key", "title"));
            using var services = Services(handler);
            var view = new ForgeView()
                .Url("http://localhost/forge")
                .DataKey("one")
                .Data(_ => Task.FromResult<JsonNode?>(Data("""{"title":"One"}""")))
                .Page("home");
            Mount(view);
            await Done(view);
            var gate = new TaskCompletionSource<JsonNode?>(TaskCreationOptions.RunContinuationsAsynchronously);
            view.DataKey("two").Data(async token =>
            {
                var node = await gate.Task.WaitAsync(token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                return node;
            });
            Changed(view);
            var running = view.State.Work ?? throw new InvalidOperationException("Expected a refresh.");
            events.Clear();
            view.DataKey("three").Data(_ => Task.FromResult<JsonNode?>(Data("""{"title":"Three"}""")));
            Changed(view);
            await Done(view);
            await running.WaitAsync(TimeSpan.FromSeconds(5));
            gate.SetResult(Data("""{"title":"Two"}"""));

            Assert.Equal("Three", Text(view.Render()));
            Assert.True(view.State.Phase is Rendered);
            Assert.Equal(1, handler.Count);
            Assert.Contains(events, static item => item.Kind == ForgeDebugKind.RenderStarted && item.Reason is { } flags && flags.HasFlag(ForgeRenderReason.CallbackCompleted));
        }
        finally
        {
            DebugHook.Handler = null;
        }
    }

    [Fact]
    public async Task OnTitle_with_the_same_data_key_does_not_load_again()
    {
        var handler = new CountingHandler("""
            {
              "version": "119-title",
              "pages": {
                "home": { "name": "label", "title": "Async", "value": "title" }
              }
            }
            """);
        using var services = Services(handler);
        var calls = 0;
        string? applied = null;
        ForgeView? shown = null;
        ForgeView Page()
        {
            return new ForgeView()
                .Url("http://localhost/forge")
                .DataKey("async")
                .Page("home")
                .Data(_ =>
                {
                    calls++;
                    return Task.FromResult<JsonNode?>(Data("""{"title":"One"}"""));
                })
                .OnTitle(title =>
                {
                    if (string.Equals(applied, title, StringComparison.Ordinal))
                    {
                        return;
                    }

                    applied = title;
                    var next = Page();
                    Adopt(shown ?? throw new InvalidOperationException("Expected the mounted view."), next);
                    shown = next;
                });
        }

        shown = Page();
        Mount(shown);
        await Done(shown);

        Assert.Equal("Async", applied);
        Assert.Equal(1, calls);
        Assert.Equal("One", Text(shown.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_data_node_replaces_a_callback_that_is_still_running()
    {
        var handler = new CountingHandler(Page("64-node", "title"));
        using var services = Services(handler);
        var gate = new TaskCompletionSource<JsonNode?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(async token =>
            {
                var node = await gate.Task.WaitAsync(token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                return node;
            });
        Mount(view);
        view.Data(Data("""{"title":"Two"}"""));
        Changed(view);
        gate.SetResult(Data("""{"title":"One"}"""));
        await Done(view);

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_data_node_wins_when_it_follows_a_callback()
    {
        var handler = new CountingHandler(Page("64-chain", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(_ => Task.FromResult<JsonNode?>(Data("""{"title":"One"}""")))
            .Data(Data("""{"title":"Two"}"""));
        Mount(view);
        await Done(view);

        Assert.Equal("Two", Text(view.Render()));
    }

    [Fact]
    public async Task A_data_callback_wins_when_it_follows_a_node()
    {
        var handler = new CountingHandler(Page("64-chain-callback", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .Data(_ => Task.FromResult<JsonNode?>(Data("""{"title":"Two"}""")));
        Mount(view);
        await Done(view);

        Assert.Equal("Two", Text(view.Render()));
    }

    [Fact]
    public async Task Unmount_cancels_the_data_callback()
    {
        var handler = new CountingHandler(Page("64-unmount", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(async token =>
            {
                await Task.Delay(Timeout.Infinite, token).ConfigureAwait(false);
                return Data("""{"title":"One"}""");
            });
        Mount(view);
        Unmount(view);
        await Done(view);

        Assert.True(view.State.Phase is Loading);
        Assert.Equal(0, handler.Count);
    }

    [Fact]
    public async Task A_new_screen_renders_the_loaded_structure_again()
    {
        var handler = new CountingHandler(NamedScreens);
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One","name":"Two"}"""))
            .Page("home");
        Mount(view);
        await Done(view);
        view.Page("detail");
        Changed(view);

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_data_change_during_the_load_uses_the_latest_value()
    {
        var handler = new GateHandler(Page("42-live", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .Page("home");
        Mount(view);
        view.Data(Data("""{"title":"Two"}"""));
        Changed(view);
        handler.Release();
        await Done(view);

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task A_new_url_cancels_the_previous_load()
    {
        var handler = new ReplaceHandler(Page("42-next", "title"));
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/a")
            .Data(Data("""{"title":"Two"}"""))
            .Page("home");
        Mount(view);
        var first = view.State.Work ?? throw new InvalidOperationException("Expected a load.");
        view.Url("http://localhost/b");
        Changed(view);
        await Done(view);
        await first.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(2, handler.Count);
    }

    [Fact]
    public async Task Load_shows_the_failed_view_when_the_request_fails()
    {
        var handler = new CountingHandler("{}", HttpStatusCode.InternalServerError);
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge");
        Mount(view);
        await Done(view);

        Assert.Contains("500", Text(view.Render()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Load_uses_the_failed_view_that_was_provided()
    {
        var handler = new CountingHandler("{}", HttpStatusCode.InternalServerError);
        using var services = Services(handler);
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Failed(message => new MauiReactor.Label().Text(message));
        Mount(view);
        await Done(view);

        Assert.Contains("500", Text(view.Render()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unmount_cancels_the_load()
    {
        var handler = new HoldHandler();
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}"""));
        Mount(view);
        Unmount(view);
        await Done(view);

        Assert.True(view.State.Phase is Loading);
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public void A_blank_url_fails_before_the_request()
    {
        var handler = new CountingHandler("{}");
        using var services = Services(handler);
        var missing = new ForgeView();
        var blank = new ForgeView().Url(" ");
        Mount(missing);
        Mount(blank);

        Assert.Equal("A document URL is required.", FailedMessage(missing));
        Assert.Equal("A document URL is required.", FailedMessage(blank));
        Assert.Equal(0, handler.Count);
    }

    [Fact]
    public async Task Load_uses_the_only_screen_when_the_name_is_omitted()
    {
        var handler = new CountingHandler(Page("42-only", "title"));
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}"""));
        Mount(view);
        await Done(view);

        Assert.Equal("One", Text(view.Render()));
    }

    [Fact]
    public async Task A_url_tap_calls_the_host_and_leaves_the_document_in_place()
    {
        Forge.ClearComponents();
        var handler = new RoutingHandler();
        handler.Page("http://localhost/forge", Page("43-self-home", "title", """{ "action": "navigate", "url": { "path": "href" } }"""));
        using var services = Services(handler);
        OpenUrl? opened = null;
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One","name":"Two","href":"detail"}"""))
            .Page("home")
            .OnNavigation(tap => opened = AddressOf(tap));
        Mount(view);
        await Done(view);
        Tap(Child(view));

        Assert.Equal("http://localhost/detail", opened?.Url);
        Assert.Equal("One", opened?.Row?["title"]?.GetValue<string>());
        Assert.Equal("One", Text(view.Render()));
        Assert.Equal(["http://localhost/forge"], handler.Urls);
    }

    [Fact]
    public async Task Back_calls_the_host_and_does_not_restore_a_previous_document()
    {
        Forge.ClearComponents();
        var handler = new RoutingHandler();
        handler.Page("http://localhost/forge", Page("43-shell-back", "title", """{ "action": "back" }"""));
        using var services = Services(handler);
        GoBack? returned = null;
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .OnNavigation(tap => returned = BackOf(tap));
        Mount(view);
        await Done(view);
        Tap(Child(view));

        Assert.Equal("One", returned?.Row?["title"]?.GetValue<string>());
        Assert.Equal("One", Text(view.Render()));
        Assert.Equal(["http://localhost/forge"], handler.Urls);
    }

    [Fact]
    public async Task A_popup_calls_the_host_and_does_not_open_it()
    {
        Forge.ClearComponents();
        var handler = new RoutingHandler();
        handler.Page("http://localhost/forge", Page("43-popup", "title", """{ "source": "tap", "popup": "confirm" }"""));
        using var services = Services(handler);
        ShowPopup? popup = null;
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Data(Data("""{"title":"One"}"""))
            .OnIntent(intent => popup = intent is ShowPopup shown ? shown : null);
        Mount(view);
        await Done(view);
        Tap(Child(view));

        Assert.Equal("confirm", popup?.Name);
        Assert.Equal("One", Text(view.Render()));
        Assert.Equal(["http://localhost/forge"], handler.Urls);
    }

    [Fact]
    public async Task A_tap_throws_when_the_host_has_no_handler()
    {
        Forge.ClearComponents();
        var handler = new RoutingHandler();
        handler.Page("http://localhost/forge", Page("43-empty-back", "title", """{ "action": "back" }"""));
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Data(Data("""{"title":"One"}"""));
        Mount(view);
        await Done(view);

        var error = Assert.Throws<InvalidOperationException>(() => Tap(Child(view)));
        Assert.Contains("navigator", error.Message, StringComparison.Ordinal);
        Assert.Equal(["http://localhost/forge"], handler.Urls);
    }

    [Fact]
    public async Task A_set_tap_keeps_the_screen_state_and_renders_again()
    {
        Forge.ClearComponents();
        var handler = new CountingHandler("""
            {
              "version": "view-set",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "ready": "Off" },
                  "children": [
                    { "name": "label", "value": "state.ready" },
                    {
                      "name": "button",
                      "actions": [ { "source": "tap", "set": { "ready": "On" } } ]
                    }
                  ]
                }
              }
            }
            """);
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Page("home");
        Mount(view);
        await Done(view);
        var first = view.Render();
        var button = Nodes(first)[1];
        Own(button, view);

        Click(button);

        Assert.Equal("On", Value(Nodes(view.Render())[0]));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task An_image_button_click_keeps_the_screen_state_and_renders_again()
    {
        Forge.ClearComponents();
        var handler = new CountingHandler("""
            {
              "version": "view-image-button-set",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "pressed": "Waiting" },
                  "children": [
                    { "name": "label", "value": "state.pressed" },
                    {
                      "name": "imageButton",
                      "value": { "lit": "cover.png" },
                      "actions": [ { "source": "tap", "set": { "pressed": "Clicked" } } ]
                    }
                  ]
                }
              }
            }
            """);
        using var services = Services(handler);
        var view = new ForgeView().Url("http://localhost/forge").Page("home");
        Mount(view);
        await Done(view);
        var first = view.Render();
        var button = Nodes(first)[1];
        Own(button, view);

        ClickImage(button);

        Assert.Equal("Clicked", Value(Nodes(view.Render())[0]));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task Cache_first_shows_the_stored_document_before_the_fetch_finishes()
    {
        const string url = "http://localhost/forge";
        const string stored = """
            {
              "version": "view-cache-old",
              "pages": { "home": { "name": "label", "value": { "lit": "One" } } }
            }
            """;
        const string fetched = """
            {
              "version": "view-cache-new",
              "pages": { "home": { "name": "label", "value": { "lit": "Two" } } }
            }
            """;
        var store = new DictionaryCacheStore();
        await store.WriteAsync(string.Empty, url, stored, DateTimeOffset.UtcNow);
        var handler = new GateHandler(fetched);
        using var services = new ServiceContext(collection => collection.AddSingleton<IForgeService>(_ =>
            new ForgeService(new HttpClient(handler), store, ForgeCachePolicy.None, string.Empty, TimeProvider.System)));
        var view = new ForgeView().Url(url).Cache(ForgeCachePolicy.CacheFirst());
        Mount(view);

        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (view.State.Phase is not Rendered && DateTime.UtcNow < deadline)
        {
            await Task.Delay(10);
        }

        Assert.Equal("One", Text(view.Render()));
        handler.Release();
        await Done(view);
        Assert.Equal("Two", Text(view.Render()));
        Assert.Equal(1, handler.Count);
    }

    [Fact]
    public async Task Cache_first_draws_data_that_changes_during_a_same_version_refresh()
    {
        const string url = "http://localhost/forge";
        var stored = Page("121-same", "title");
        var events = new List<ForgeDebugEvent>();
        DebugHook.Handler = events.Add;
        try
        {
            var store = new DictionaryCacheStore();
            await store.WriteAsync(string.Empty, url, stored, DateTimeOffset.UtcNow);
            var handler = new GateHandler(stored);
            using var services = Cached(handler, store);
            var view = new ForgeView().Url(url).Data(Data("""{"title":"One"}""")).Page("home").Cache(ForgeCachePolicy.CacheFirst());
            Mount(view);
            await Shown(view);
            Assert.Equal("One", Text(view.Render()));

            view.Data(Data("""{"title":"Two"}"""));
            Changed(view);
            Assert.Equal("One", Text(view.Render()));
            events.Clear();
            handler.Release();
            await Done(view);

            Assert.Equal("Two", Text(view.Render()));
            Assert.Contains(events, static item => Started(item, ForgeRenderReason.DataChanged));
            Assert.DoesNotContain(events, static item => Started(item, ForgeRenderReason.VersionUnchanged));
            Assert.Equal(1, handler.Count);
        }
        finally
        {
            DebugHook.Handler = null;
        }
    }

    [Fact]
    public async Task Cache_first_leaves_the_tree_when_the_same_version_returns_with_the_same_data()
    {
        const string url = "http://localhost/forge";
        var stored = Page("121-held", "title");
        var events = new List<ForgeDebugEvent>();
        DebugHook.Handler = events.Add;
        try
        {
            var store = new DictionaryCacheStore();
            await store.WriteAsync(string.Empty, url, stored, DateTimeOffset.UtcNow);
            var handler = new GateHandler(stored);
            using var services = Cached(handler, store);
            var view = new ForgeView().Url(url).Data(Data("""{"title":"One"}""")).Page("home").Cache(ForgeCachePolicy.CacheFirst());
            Mount(view);
            await Shown(view);
            var tree = view.Render();
            Assert.Equal("One", Text(tree));
            events.Clear();
            handler.Release();
            await Done(view);

            Assert.Same(tree, view.Render());
            Assert.Contains(events, static item => Started(item, ForgeRenderReason.VersionUnchanged));
            Assert.DoesNotContain(events, static item => Started(item, ForgeRenderReason.DataChanged));
            Assert.Equal(1, handler.Count);
        }
        finally
        {
            DebugHook.Handler = null;
        }
    }

    [Fact]
    public async Task Cache_first_draws_data_that_arrives_during_a_failed_fetch()
    {
        const string url = "http://localhost/forge";
        var events = new List<ForgeDebugEvent>();
        DebugHook.Handler = events.Add;
        try
        {
            var store = new DictionaryCacheStore();
            await store.WriteAsync(string.Empty, url, Page("121-fail", "title"), DateTimeOffset.UtcNow);
            var handler = new ScriptedHandler { Hold = true, Status = HttpStatusCode.InternalServerError };
            using var services = Cached(handler, store);
            var view = new ForgeView().Url(url).Data(Data("""{"title":"One"}""")).Page("home").Cache(ForgeCachePolicy.CacheFirst());
            Mount(view);
            await Shown(view);
            Assert.Equal("One", Text(view.Render()));

            view.Data(Data("""{"title":"Two"}"""));
            Changed(view);
            Assert.Equal("One", Text(view.Render()));
            events.Clear();
            handler.Release();
            await Done(view);

            Assert.True(view.State.Phase is Rendered);
            Assert.Equal("Two", Text(view.Render()));
            Assert.Contains(events, static item => item.Kind == ForgeDebugKind.RenderFailed);
            Assert.Contains(events, static item => Started(item, ForgeRenderReason.DataChanged));
            Assert.DoesNotContain(events, static item => Started(item, ForgeRenderReason.VersionUnchanged));
        }
        finally
        {
            DebugHook.Handler = null;
        }
    }

    [Fact]
    public async Task Cache_first_uses_the_fetched_body_when_the_version_and_the_data_both_change()
    {
        const string url = "http://localhost/forge";
        var events = new List<ForgeDebugEvent>();
        DebugHook.Handler = events.Add;
        try
        {
            var store = new DictionaryCacheStore();
            await store.WriteAsync(string.Empty, url, Page("121-old", "title"), DateTimeOffset.UtcNow);
            var handler = new GateHandler(Page("121-new", "name"));
            using var services = Cached(handler, store);
            var view = new ForgeView().Url(url).Data(Data("""{"title":"One"}""")).Page("home").Cache(ForgeCachePolicy.CacheFirst());
            Mount(view);
            await Shown(view);
            Assert.Equal("One", Text(view.Render()));

            view.Data(Data("""{"title":"Two","name":"Fetched"}"""));
            Changed(view);
            Assert.Equal("One", Text(view.Render()));
            events.Clear();
            handler.Release();
            await Done(view);

            Assert.Equal("Fetched", Text(view.Render()));
            Assert.Contains(events, static item => Started(item, ForgeRenderReason.DataChanged));
            Assert.DoesNotContain(events, static item => Started(item, ForgeRenderReason.VersionChanged));
            Assert.Equal(1, handler.Count);
        }
        finally
        {
            DebugHook.Handler = null;
        }
    }

    [Fact]
    public async Task A_version_change_keeps_the_scroll_offset_focus_and_carousel_index()
    {
        const string url = "http://localhost/forge";
        var store = new DictionaryCacheStore();
        await store.WriteAsync(string.Empty, url, PlacePage("place-1", "One", "gone"), DateTimeOffset.UtcNow);
        var handler = new GateHandler(PlacePage("place-2", "Two", "other"));
        using var services = new ServiceContext(collection => collection.AddSingleton<IForgeService>(_ =>
            new ForgeService(new HttpClient(handler), store, ForgeCachePolicy.None, string.Empty, TimeProvider.System)));
        var view = new ForgeView()
            .Url(url)
            .Data(Data("""{"rows":[{"name":"Ada"},{"name":"Grace"},{"name":"Lin"}]}"""))
            .Cache(ForgeCachePolicy.CacheFirst());
        Mount(view);

        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (view.State.Phase is not Rendered && DateTime.UtcNow < deadline)
        {
            await Task.Delay(10);
        }

        var first = Nodes(view.Render());
        Assert.Equal("One", Value(first[0]));
        var list = Assert.IsType<MauiReactor.CollectionView>(first[1]);
        var entry = Assert.IsType<MauiReactor.Entry>(first[2]);
        var carousel = Assert.IsType<MauiReactor.CarouselView>(first[3]);
        Assert.Null(Placed(list, PlaceMark.VerticalOffsetProperty));
        Assert.Null(Placed(entry, PlaceMark.FocusedProperty));
        Assert.Null(Placed(carousel, Microsoft.Maui.Controls.CarouselView.PositionProperty));

        Scroll(list, 16d, 180d, 2);
        Focused(entry);
        Move(carousel, 2);
        Scroll(Assert.IsType<MauiReactor.CollectionView>(first[4]), 4d, 900d, 5);

        handler.Release();
        await Done(view);
        var next = Nodes(view.Render());
        Assert.Equal("Two", Value(next[0]));
        var kept = Assert.IsType<MauiReactor.CollectionView>(next[1]);
        var field = Assert.IsType<MauiReactor.Entry>(next[2]);
        var pages = Assert.IsType<MauiReactor.CarouselView>(next[3]);
        var replaced = Assert.IsType<MauiReactor.CollectionView>(next[4]);
        Assert.Equal(16d, Assert.IsType<double>(Assigned(kept, PlaceMark.HorizontalOffsetProperty)));
        Assert.Equal(180d, Assert.IsType<double>(Assigned(kept, PlaceMark.VerticalOffsetProperty)));
        Assert.True(Assert.IsType<bool>(Assigned(field, PlaceMark.FocusedProperty)));
        Assert.Equal(2, Assert.IsType<int>(Assigned(pages, Microsoft.Maui.Controls.CarouselView.PositionProperty)));
        Assert.Null(Placed(replaced, PlaceMark.HorizontalOffsetProperty));
        Assert.Null(Placed(replaced, PlaceMark.VerticalOffsetProperty));
    }

    [Fact]
    public void A_tap_after_migration_shows_the_new_count()
    {
        Forge.ClearComponents();
        using var services = Services(new CountingHandler("{}"));
        var first = Loaded("""
            {
              "version": "114-migrate",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "count": 0 },
                  "children": [
                    { "name": "label", "value": "state.count" },
                    { "name": "button", "value": { "lit": "Add" }, "actions": [ { "increment": "count" } ] }
                  ]
                }
              }
            }
            """);
        var laid = Nodes(first.Render());
        Assert.Equal("0", Value(laid[0]));
        var button = Assert.IsType<MauiReactor.Button>(laid[1]);
        Own(button, first);

        Click(button);
        Assert.Equal("1", Value(Nodes(first.Render())[0]));

        var second = new ForgeView();
        Share(first, second);
        Migrate(first, second);
        Assert.Equal("1", Value(Nodes(second.Render())[0]));

        Click(button);
        Assert.Equal("2", Value(Nodes(second.Render())[0]));
    }

    [Fact]
    public void A_trigger_refreshes_the_node_that_reads_the_key_it_wrote()
    {
        Forge.ClearComponents();
        using var services = Services(new CountingHandler("{}"));
        var view = Loaded("""
            {
              "version": "114-trigger",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "count": 0, "label": "None" },
                  "triggers": { "count": { "set": { "label": "One" } } },
                  "children": [
                    { "name": "label", "value": "state.count" },
                    { "name": "label", "value": "state.label" },
                    { "name": "label", "value": { "lit": "Still" } },
                    { "name": "button", "value": { "lit": "Add" }, "actions": [ { "increment": "count" } ] }
                  ]
                }
              }
            }
            """);
        var laid = Nodes(view.Render());
        var count = Assert.IsType<MauiReactor.Label>(laid[0]);
        var caption = Assert.IsType<MauiReactor.Label>(laid[1]);
        var still = Assert.IsType<MauiReactor.Label>(laid[2]);
        Assert.Equal("0", Value(count));
        Assert.Equal("None", Value(caption));
        Assert.Equal("Still", Value(still));
        Own(Assert.IsType<MauiReactor.Button>(laid[3]), view);

        Click(laid[3]);
        var next = Nodes(view.Render());

        Assert.Equal("1", Value(next[0]));
        Assert.Equal("One", Value(next[1]));
        Assert.Equal("Still", Value(next[2]));
        Assert.NotSame(count, next[0]);
        Assert.NotSame(caption, next[1]);
        Assert.Same(still, next[2]);
    }

    [Fact]
    public void A_new_string_key_renders_its_initial_text()
    {
        Forge.ClearComponents();
        using var services = Services(new CountingHandler("{}"));
        var view = Loaded("""
            {
              "version": "116-caption-1",
              "pages": { "home": { "name": "label", "value": { "lit": "Ready" } } }
            }
            """);
        Assert.Equal("Ready", Text(view.Render()));
        var bag = view.State.Bag;

        var merged = Replace(view, """
            {
              "version": "116-caption-2",
              "pages": {
                "home": {
                  "name": "label",
                  "state": { "caption": { "type": "string", "value": "Hello" } },
                  "value": { "toLower": [ { "path": "state.caption" } ] }
                }
              }
            }
            """);

        Assert.Same(bag, view.State.Bag);
        Assert.Equal("hello", Text(merged));
    }

    [Fact]
    public void A_stored_string_survives_a_new_version()
    {
        Forge.ClearComponents();
        using var services = Services(new CountingHandler("{}"));
        var view = Loaded("""
            {
              "version": "116-title-1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "title": { "type": "string", "value": "Draft" } },
                  "children": [
                    { "name": "label", "value": "state.title" },
                    { "name": "button", "value": { "lit": "Save" }, "actions": [ { "set": { "title": "Kept" } } ] }
                  ]
                }
              }
            }
            """);
        var laid = Nodes(view.Render());
        Assert.Equal("Draft", Value(laid[0]));
        Own(laid[1], view);
        Click(laid[1]);
        Assert.Equal("Kept", Value(Nodes(view.Render())[0]));

        var merged = Replace(view, """
            {
              "version": "116-title-2",
              "pages": {
                "home": {
                  "name": "label",
                  "state": { "title": { "type": "string", "value": "Fresh" } },
                  "value": "state.title"
                }
              }
            }
            """);

        Assert.Equal("Kept", Text(merged));
    }

    [Fact]
    public void A_type_change_replaces_the_stored_number()
    {
        Forge.ClearComponents();
        using var services = Services(new CountingHandler("{}"));
        var view = Loaded("""
            {
              "version": "116-count-1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "count": { "type": "number", "value": 0 } },
                  "children": [
                    { "name": "label", "value": "state.count" },
                    { "name": "button", "value": { "lit": "Add" }, "actions": [ { "increment": "count" } ] }
                  ]
                }
              }
            }
            """);
        var laid = Nodes(view.Render());
        Assert.Equal("0", Value(laid[0]));
        Own(laid[1], view);
        Click(laid[1]);
        Assert.Equal("1", Value(Nodes(view.Render())[0]));

        var merged = Replace(view, """
            {
              "version": "116-count-2",
              "pages": {
                "home": {
                  "name": "label",
                  "state": { "count": { "type": "string", "value": "none" } },
                  "value": "state.count"
                }
              }
            }
            """);

        Assert.Equal("none", Text(merged));
    }

    [Fact]
    public void A_new_trigger_runs_on_the_next_toggle()
    {
        Forge.ClearComponents();
        using var services = Services(new CountingHandler("{}"));
        var view = Loaded("""
            {
              "version": "116-trigger-1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "count": { "type": "number", "value": 0 } },
                  "children": [
                    { "name": "label", "value": "state.count" },
                    { "name": "button", "value": { "lit": "Toggle" }, "actions": [ { "toggle": "open" } ] }
                  ]
                }
              }
            }
            """);
        Assert.Equal("0", Value(Nodes(view.Render())[0]));

        var merged = Nodes(Replace(view, """
            {
              "version": "116-trigger-2",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": {
                    "count": { "type": "number", "value": 0 },
                    "open": { "type": "bool", "value": false }
                  },
                  "triggers": { "open": { "increment": "count" } },
                  "children": [
                    { "name": "label", "value": "state.count" },
                    { "name": "button", "value": { "lit": "Toggle" }, "actions": [ { "toggle": "open" } ] }
                  ]
                }
              }
            }
            """));
        Assert.Equal("0", Value(merged[0]));
        Own(merged[1], view);

        Click(merged[1]);

        Assert.Equal("1", Value(Nodes(view.Render())[0]));
    }

    [Fact]
    public void A_removed_state_key_leaves_the_entry_id()
    {
        Forge.ClearComponents();
        using var services = Services(new CountingHandler("{}"));
        var view = Loaded("""
            {
              "version": "116-drop-1",
              "pages": {
                "home": {
                  "name": "vStack",
                  "state": { "gone": "Old" },
                  "children": [
                    { "name": "entry", "id": "note", "value": { "lit": "Ada" } }
                  ]
                }
              }
            }
            """);
        var entry = Assert.IsType<MauiReactor.Entry>(Assert.Single(Nodes(view.Render())));
        var bag = view.State.Bag ?? throw new InvalidOperationException("Expected a screen state.");
        Assert.True(bag.Holds("gone"));
        Type(entry, "Kept");

        var merged = Replace(view, """
            {
              "version": "116-drop-2",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "entry", "id": "note", "value": { "lit": "Seed" } }
                  ]
                }
              }
            }
            """);

        Assert.Same(bag, view.State.Bag);
        Assert.False(bag.Holds("gone"));
        Assert.Equal("Kept", Assigned(Assert.Single(Nodes(merged)), Microsoft.Maui.Controls.InputView.TextProperty));
        Assert.True(bag.Read("note") is JsonValue note && note.TryGetValue(out string? word) && string.Equals(word, "Kept", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_load_renders_the_fetch_once()
    {
        var renders = 0;
        Forge.Component("label", (_, _) =>
        {
            renders++;
            return new MauiReactor.Label();
        });
        try
        {
            const string document = """
                {
                  "version": "122-once",
                  "pages": { "home": { "name": "label", "value": { "lit": "Body" } } }
                }
                """;
            using var services = Services(new CountingHandler(document));
            var view = new ForgeView().Url("http://localhost/forge").Page("home");
            Mount(view);
            await Done(view);

            Assert.True(view.State.Phase is Rendered);
            Assert.Equal(1, renders);
        }
        finally
        {
            Forge.ClearComponents();
        }
    }

    [Fact]
    public async Task Cache_first_renders_the_stored_body_and_the_fetch()
    {
        var renders = 0;
        Forge.Component("label", (_, _) =>
        {
            renders++;
            return new MauiReactor.Label();
        });
        try
        {
            const string url = "http://localhost/forge";
            const string stored = """
                {
                  "version": "122-stored",
                  "pages": { "home": { "name": "label", "value": { "lit": "One" } } }
                }
                """;
            const string fetched = """
                {
                  "version": "122-fetched",
                  "pages": { "home": { "name": "label", "value": { "lit": "Two" } } }
                }
                """;
            var store = new DictionaryCacheStore();
            await store.WriteAsync(string.Empty, url, stored, DateTimeOffset.UtcNow);
            using var services = Cached(new CountingHandler(fetched), store);
            var view = new ForgeView().Url(url).Page("home").Cache(ForgeCachePolicy.CacheFirst());
            Mount(view);
            await Done(view);

            Assert.True(view.State.Phase is Rendered);
            Assert.Equal(2, renders);
        }
        finally
        {
            Forge.ClearComponents();
        }
    }

    [Fact]
    public async Task An_empty_page_fails_on_the_view()
    {
        const string document = """
            {
              "version": "122-empty",
              "pages": {
                "home": { "name": "contentView", "when": { "eq": [1, 0] } }
              }
            }
            """;
        using var services = Services(new CountingHandler(document));
        var view = new ForgeView().Url("http://localhost/forge").Page("home");
        Mount(view);
        await Done(view);

        Assert.Equal("The page is empty.", FailedMessage(view));
    }

    [Fact]
    public async Task A_cancelled_load_does_not_publish()
    {
        var renders = 0;
        Forge.Component("label", (_, _) =>
        {
            renders++;
            return new MauiReactor.Label();
        });
        using var host = new UiHost(hold: true);
        try
        {
            using var services = Services(new CountingHandler(Page("123-cancel", "title")));
            var titles = 0;
            var view = new ForgeView()
                .Url("http://localhost/forge")
                .Page("home")
                .OnTitle(_ => titles++);
            var phase = view.State.Phase is Loading loading
                ? loading
                : throw new InvalidOperationException("Expected the loading phase.");
            Mount(view);
            await Queued(host.Dispatcher);

            Assert.Equal(0, renders);
            var source = view.State.Load ?? throw new InvalidOperationException("Expected a load.");
            source.Cancel();
            Assert.Equal(0, titles);
            Assert.True(view.State.Phase is Loading held && ReferenceEquals(phase, held));
            host.Dispatcher.Run();
            await Done(view);

            Assert.Equal(0, renders);
            Assert.Equal(0, titles);
            Assert.True(view.State.Phase is Loading stayed && ReferenceEquals(phase, stayed));
        }
        finally
        {
            Forge.ClearComponents();
        }
    }

    [Fact]
    public async Task A_current_load_publishes_once_on_the_dispatcher()
    {
        var renders = 0;
        Forge.Component("label", (_, _) =>
        {
            renders++;
            return new MauiReactor.Label();
        });
        using var host = new UiHost(hold: false);
        try
        {
            using var services = Services(new CountingHandler(Page("123-dispatch", "title")));
            var titles = 0;
            var view = new ForgeView()
                .Url("http://localhost/forge")
                .Page("home")
                .OnTitle(_ => titles++);
            Mount(view);
            await Done(view);

            Assert.True(view.State.Phase is Rendered);
            Assert.Equal(1, renders);
            Assert.Equal(1, titles);
            Assert.Equal(1, host.Dispatcher.Posts);
        }
        finally
        {
            Forge.ClearComponents();
        }
    }

    [Fact]
    public async Task A_current_load_publishes_once_inline()
    {
        Assert.Null(Application.Current);
        var renders = 0;
        Forge.Component("label", (_, _) =>
        {
            renders++;
            return new MauiReactor.Label();
        });
        try
        {
            using var services = Services(new CountingHandler(Page("123-inline", "title")));
            var titles = 0;
            var view = new ForgeView()
                .Url("http://localhost/forge")
                .Page("home")
                .OnTitle(_ => titles++);
            Mount(view);
            await Done(view);

            Assert.True(view.State.Phase is Rendered);
            Assert.Equal(1, renders);
            Assert.Equal(1, titles);
        }
        finally
        {
            Forge.ClearComponents();
        }
    }

    [Fact]
    public async Task The_load_continuation_does_not_enter_show()
    {
        var renders = 0;
        Forge.Component("label", (_, _) =>
        {
            renders++;
            return new MauiReactor.Label();
        });
        using var host = new UiHost(hold: true);
        try
        {
            using var services = Services(new CountingHandler(Page("123-thread", "title")));
            var view = new ForgeView().Url("http://localhost/forge").Page("home");
            Mount(view);
            await Queued(host.Dispatcher);

            Assert.Equal(0, renders);
            Assert.Equal(1, host.Dispatcher.Posts);
            Assert.False(view.State.Work?.IsCompleted ?? true);

            host.Dispatcher.Run();
            await Done(view);

            Assert.Equal(1, renders);
            Assert.True(view.State.Phase is Rendered);
            Assert.Equal(1, host.Dispatcher.Posts);
        }
        finally
        {
            Forge.ClearComponents();
        }
    }

    private static VisualNode Replace(ForgeView view, string json)
    {
        view.State.Structure = json;
        // Show keeps the held document while this string is already the view's structure.
        view.State.Document = null;
        view.State.Epoch++;
        return view.Render();
    }

    private static void Type(VisualNode node, string text)
    {
        var command = ((IInputView)node).TextChangedEvent;
        Assert.NotNull(command);
        command.Execute(null, new Microsoft.Maui.Controls.TextChangedEventArgs(string.Empty, text));
    }

    private static ForgeView Loaded(string json)
    {
        var view = new ForgeView();
        view.State.Structure = json;
        view.State.Data = new JsonObject();
        view.State.Page = "home";
        view.State.Phase = new Rendered(new MauiReactor.Label());
        return view;
    }

    private static void Share(ForgeView source, ForgeView target)
    {
        var setter = typeof(IComponentWithState).GetProperty(nameof(IComponentWithState.State))
            ?.GetSetMethod(nonPublic: true);
        Assert.NotNull(setter);
        setter.Invoke(target, [source.State]);
    }

    private static void Migrate(ForgeView source, ForgeView target)
    {
        var method = typeof(ForgeView).GetMethod("OnMigrating", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(method);
        method.Invoke(source, [target]);
    }

    private static void Adopt(ForgeView source, ForgeView target)
    {
        Share(source, target);
        Migrate(source, target);
        Changed(target);
    }

    private static ForgeView LambdaView(string? key, System.Action ran)
    {
        var view = new ForgeView()
            .Url("http://localhost/forge")
            .Page("home")
            .Data(_ =>
            {
                ran();
                return Task.FromResult<JsonNode?>(Data("""{"title":"One"}"""));
            });
        return key is null ? view : view.DataKey(key);
    }

    private static ServiceContext Services(HttpMessageHandler handler) =>
        new(collection => collection.AddSingleton<IForgeService>(_ => new ForgeService(new HttpClient(handler))));

    private static ServiceContext Cached(HttpMessageHandler handler, DictionaryCacheStore store)
    {
        return new(collection => collection.AddSingleton<IForgeService>(_ =>
            new ForgeService(new HttpClient(handler), store, ForgeCachePolicy.None, string.Empty, TimeProvider.System)));
    }

    private static async Task Done(ForgeView view)
    {
        var work = view.State.Work ?? throw new InvalidOperationException("Expected a load.");
        await work.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
    }

    private static async Task Queued(HoldingDispatcher dispatcher)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (dispatcher.Count == 0 && DateTime.UtcNow < deadline)
        {
            await Task.Delay(10).ConfigureAwait(false);
        }

        Assert.NotEqual(0, dispatcher.Count);
    }

    private static async Task Shown(ForgeView view)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (view.State.Phase is not Rendered && DateTime.UtcNow < deadline)
        {
            await Task.Delay(10).ConfigureAwait(false);
        }

        Assert.True(view.State.Phase is Rendered);
    }

    private static bool Started(ForgeDebugEvent item, ForgeRenderReason reason) =>
        item.Kind == ForgeDebugKind.RenderStarted && item.Reason is { } flags && flags.HasFlag(reason);

    private static void Mount(ForgeView view) => Invoke(view, "OnMounted");

    private static void Changed(ForgeView view)
    {
        Invoke(view, "OnPropsChanged");
        view.Render();
    }

    private static void Unmount(ForgeView view) => Invoke(view, "OnWillUnmount");

    private static VisualNode Child(ForgeView view)
    {
        var node = view.Render();
        var children = Nodes(node);
        return children.Length == 0 ? node : Assert.Single(children);
    }

    private static string PlacePage(string version, string caption, string extraId)
    {
        return $$"""
            {
              "version": "{{version}}",
              "pages": {
                "home": {
                  "name": "vStack",
                  "children": [
                    { "name": "label", "value": { "lit": "{{caption}}" } },
                    { "name": "collectionView", "id": "list", "items": "rows", "children": [ { "name": "label", "value": "name" } ] },
                    { "name": "entry", "id": "name", "value": { "lit": "Ada" } },
                    { "name": "carouselView", "id": "pages", "items": "rows", "children": [ { "name": "label", "value": "name" } ] },
                    { "name": "collectionView", "id": "{{extraId}}", "items": "rows", "children": [ { "name": "label", "value": "name" } ] }
                  ]
                }
              }
            }
            """;
    }

    private static void Scroll(VisualNode node, double horizontal, double vertical, int first)
    {
        var command = ((IItemsView)node).ScrolledEvent;
        Assert.NotNull(command);
        command.Execute(null, new Microsoft.Maui.Controls.ItemsViewScrolledEventArgs
        {
            HorizontalOffset = horizontal,
            VerticalOffset = vertical,
            FirstVisibleItemIndex = first,
        });
    }

    private static void Focused(VisualNode node)
    {
        var command = ((IVisualElement)node).FocusedEvent;
        Assert.NotNull(command);
        command.Execute(null, new Microsoft.Maui.Controls.FocusEventArgs(new Microsoft.Maui.Controls.Entry(), true));
    }

    private static void Move(VisualNode node, int index)
    {
        var command = ((ICarouselView)node).PositionChangedEvent;
        Assert.NotNull(command);
        var args = Activator.CreateInstance(
            typeof(Microsoft.Maui.Controls.PositionChangedEventArgs),
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            args: [0, index],
            culture: null);
        command.Execute(null, Assert.IsType<Microsoft.Maui.Controls.PositionChangedEventArgs>(args));
    }

    private static void Own(VisualNode node, ForgeView view)
    {
        var field = typeof(VisualNode).GetField("_containerComponent", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(field);
        field.SetValue(node, view);
    }

    private static void Click(VisualNode node)
    {
        var command = ((MauiReactor.IButton)node).ClickedEvent;
        Assert.NotNull(command);
        command.Execute(null, EventArgs.Empty);
    }

    private static void ClickImage(VisualNode node)
    {
        var command = ((MauiReactor.IImageButton)node).ClickedEvent;
        Assert.NotNull(command);
        command.Execute(null, EventArgs.Empty);
    }

    private static void Tap(VisualNode node)
    {
        var recognizers = ((MauiReactor.IView)node).GestureRecognizers;
        var tap = Assert.IsType<MauiReactor.TapGestureRecognizer>(Assert.Single(recognizers!));
        var command = ((ITapGestureRecognizer)tap).TappedEvent;
        Assert.NotNull(command);
        command.Execute(null, new Microsoft.Maui.Controls.TappedEventArgs(null));
    }

    private static void Invoke(ForgeView view, string name)
    {
        var method = typeof(ForgeView).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(method);
        method.Invoke(view, null);
    }

    private static string FailedMessage(ForgeView view)
    {
        return view.State.Phase is Failed failed
            ? failed.Message
            : throw new InvalidOperationException("Expected a failed phase.");
    }

    private static string Lower(string version)
    {
        return $$"""
            {
              "version": "{{version}}",
              "pages": {
                "home": { "name": "label", "value": { "toLower": [ { "path": "title" } ] } }
              }
            }
            """;
    }

    private static string Page(string version, string path, string? action = null, string screen = "home")
    {
        var actions = action is null ? string.Empty : $$""", "actions": [ {{action}} ]""";
        return $$"""
            {
              "version": "{{version}}",
              "pages": {
                "{{screen}}": { "name": "label", "value": "{{path}}"{{actions}} }
              }
            }
            """;
    }

    private const string NamedScreens = """
        {
          "version": "42-screens",
          "pages": {
            "home": { "name": "label", "value": "title" },
            "detail": { "name": "label", "value": "name" }
          }
        }
        """;

    private static JsonNode Data(string json) =>
        JsonNode.Parse(json) ?? throw new InvalidOperationException("Expected a JSON document.");

    private static string Text(VisualNode node)
    {
        return node is MauiReactor.Label label
            ? Value(label)
            : Value(Assert.IsType<MauiReactor.Label>(Assert.Single(Nodes(node))));
    }

    private static OpenUrl AddressOf(ForgeNavigation tap) =>
        tap is OpenUrl opened ? opened : throw new InvalidOperationException("Expected a url.");

    private static GoBack BackOf(ForgeNavigation tap) =>
        tap is GoBack returned ? returned : throw new InvalidOperationException("Expected a return.");

    private static string Value(VisualNode label) =>
        Assert.IsType<string>(Assigned(label, Microsoft.Maui.Controls.Label.TextProperty));

    private static object? Placed(VisualNode node, BindableProperty property)
    {
        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) is IDictionary bag && bag.Contains(property) ? bag[property] : null;
    }

    private static object? Assigned(VisualNode node, BindableProperty property)
    {
        var bag = Bag(node);
        return bag.Contains(property) ? bag[property] : null;
    }

    private static VisualNode[] Nodes(VisualNode node)
    {
        var value = ChildField(node.GetType())?.GetValue(node);
        return value is System.Collections.IEnumerable items
            ? [.. items.Cast<VisualNode>()]
            : throw new InvalidOperationException("MauiReactor did not keep the child list.");
    }

    private static FieldInfo? ChildField(Type? type)
    {
        while (type is not null)
        {
            var field = type.GetField("_internalChildren", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field is not null)
            {
                return field;
            }

            type = type.BaseType;
        }

        return null;
    }

    private static IDictionary Bag(VisualNode node)
    {
        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) as IDictionary
            ?? throw new InvalidOperationException("MauiReactor did not keep the property bag.");
    }

    private sealed class RoutingHandler : HttpMessageHandler
    {
        private readonly Dictionary<string, string> _pages = [with(StringComparer.Ordinal)];

        public List<string> Urls { get; } = [];

        public void Page(string url, string body) => _pages[new Uri(url).AbsoluteUri] = body;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var url = request.RequestUri?.AbsoluteUri ?? string.Empty;
            Urls.Add(url);
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(_pages.TryGetValue(url, out var body)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) }
                : new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent(url) });
        }
    }

    private sealed class ScriptedHandler : HttpMessageHandler
    {
        private readonly TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public int Count { get; private set; }

        public bool Hold { get; set; }

        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;

        public string Body { get; set; } = "{}";

        public void Release() => _release.TrySetResult();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            if (Hold)
            {
                await _release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            }

            cancellationToken.ThrowIfCancellationRequested();
            return new HttpResponseMessage(Status) { Content = new StringContent(Body) };
        }
    }

    private sealed class CountingHandler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body),
            });
        }
    }

    private sealed class GateHandler(string body) : HttpMessageHandler
    {
        private readonly TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public int Count { get; private set; }

        public void Release() => _release.TrySetResult();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            await _release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body),
            };
        }
    }

    private sealed class ReplaceHandler(string body) : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            if (Count == 1)
            {
                await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            }

            cancellationToken.ThrowIfCancellationRequested();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body),
            };
        }
    }

    private sealed class HoldHandler : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }

    private sealed class UiHost : IDisposable
    {
        private readonly IDispatcherProvider _previous;
        private readonly Application _application;

        public UiHost(bool hold)
        {
            Dispatcher = new HoldingDispatcher { Hold = hold };
            _previous = DispatcherProvider.Current;
            DispatcherProvider.SetCurrent(new TestDispatcherProvider(Dispatcher));
            try
            {
                _application = new Application();
            }
            catch
            {
                DispatcherProvider.SetCurrent(_previous);
                Application.Current = null;
                throw;
            }
        }

        public HoldingDispatcher Dispatcher { get; }

        public void Dispose()
        {
            if (ReferenceEquals(Application.Current, _application))
            {
                Application.Current = null;
            }

            DispatcherProvider.SetCurrent(_previous);
        }
    }

    private sealed class TestDispatcherProvider(IDispatcher dispatcher) : IDispatcherProvider
    {
        public IDispatcher? GetForCurrentThread() => dispatcher;
    }

    private sealed class HoldingDispatcher : IDispatcher
    {
        private readonly Lock _gate = new();
        private readonly List<System.Action> _queued = [];
        private int _posts;
        private int _running;

        public bool Hold { get; init; }

        public int Posts => _posts;

        public int Count
        {
            get
            {
                lock (_gate)
                {
                    return _queued.Count;
                }
            }
        }

        public bool IsDispatchRequired => Hold && Volatile.Read(ref _running) == 0;

        public bool Dispatch(System.Action action)
        {
            Interlocked.Increment(ref _posts);
            if (!IsDispatchRequired)
            {
                action();
                return true;
            }

            lock (_gate)
            {
                _queued.Add(action);
            }

            return true;
        }

        public bool DispatchDelayed(TimeSpan delay, System.Action action) => Dispatch(action);

        public IDispatcherTimer CreateTimer() => throw new NotSupportedException();

        public void Run()
        {
            Interlocked.Increment(ref _running);
            try
            {
                System.Action[] pending;
                lock (_gate)
                {
                    pending = [.. _queued];
                    _queued.Clear();
                }

                foreach (var action in pending)
                {
                    action();
                }
            }
            finally
            {
                Interlocked.Decrement(ref _running);
            }
        }
    }
}
