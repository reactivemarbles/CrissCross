// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using ReactiveUI.Primitives.Concurrency;

namespace CrissCross.Tests;

/// <summary>Checks deferred, stale and foreign requests, and history entries the engine did not record.</summary>
public sealed partial class RoutedNavigationEngineTests
{
    /// <summary>Checks a deferred request changes nothing until the main thread runs, and then completes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeferredRequest_CompletesOnTheMainThread()
    {
        using var host = EngineHost.Create();
        using var model = new RecordingViewModel("deferred");
        var clock = Defer(host);

        host.Engine.Navigate(model, new RecordingView(), null, resetHistory: false);
        var shownBefore = host.Shown;
        clock.Start();

        await Assert.That(shownBefore).IsNull();
        await Assert.That(host.Engine.ActiveViewModel).IsSameReferenceAs(model);
        await Assert.That(model.Events).IsEquivalentTo(["to"]);
    }

    /// <summary>Checks a request made by a deferred navigation's callback also completes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeferredRequest_RunsTheRequestItsCallbackMakes()
    {
        using var host = EngineHost.Create();
        using var first = new RecordingViewModel("first");
        using var second = new RecordingViewModel("second");
        var clock = Defer(host);
        first.OnArrival = () => host.Engine.Navigate(second, new RecordingView(), null, resetHistory: false);

        host.Engine.Navigate(first, new RecordingView(), null, resetHistory: false);
        clock.Start();

        await Assert.That(host.Engine.ActiveViewModel).IsSameReferenceAs(second);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(TwoEntries);
    }

    /// <summary>Checks a deferred back request is dropped when the history changed before it ran.</summary>
    /// <param name="clearHistory">Whether the history is cleared, rather than moved by an earlier back request.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task DeferredBackRequest_IsDroppedWhenTheHistoryChanged(bool clearHistory)
    {
        using var host = EngineHost.Create();
        RecordingViewModel[] models = [new("first"), new("second"), new("third")];
        foreach (var model in models)
        {
            host.Engine.Navigate(model, new RecordingView(), null, resetHistory: false);
        }

        var clock = Defer(host);
        _ = host.Engine.NavigateBack(null);
        if (clearHistory)
        {
            host.Engine.ClearHistory();
        }
        else
        {
            _ = host.Engine.NavigateBack(null);
        }

        clock.Start();

        await Assert.That(host.Engine.ActiveViewModel).IsSameReferenceAs(clearHistory ? models[^1] : models[1]);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(clearHistory ? 0 : TwoEntries);
    }

    /// <summary>Checks a request that is still waiting when the engine is disposed never shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeferredRequest_IsDroppedAfterDispose()
    {
        var host = EngineHost.Create();
        var clock = Defer(host);
        host.Engine.Navigate(new RecordingViewModel("late"), new RecordingView(), null, resetHistory: false);

        host.Dispose();
        clock.Start();
        host.Engine.Refresh();
        host.Engine.PublishBackState();

        await Assert.That(host.Shown).IsNull();
        await Assert.That(host.CanNavigateBack).IsNull();
    }

    /// <summary>Checks a request passed on twice completes once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequestPassedOnTwice_CompletesOnce()
    {
        using var host = EngineHost.Create();
        using var model = new RecordingViewModel("once");
        var results = ViewModelRoutedViewHostMixins.ResultNavigating[host.HostName];
        IViewModelNavigatingEventArgs? published = null;
        using var subscription = results.Subscribe(args => published = args);

        host.Engine.Navigate(model, new RecordingView(), null, resetHistory: false);
        results.OnNext(published!);

        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(model.Events).IsEquivalentTo(["to"]);
    }

    /// <summary>Checks an engine ignores requests that it did not make.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequestFromElsewhere_IsIgnored()
    {
        using var host = EngineHost.Create();
        using var other = EngineHost.Create();
        using var model = new RecordingViewModel("elsewhere");
        using var view = new RecordingView { ViewModel = model };
        var results = ViewModelRoutedViewHostMixins.ResultNavigating[host.HostName];
        using var subscription = ViewModelRoutedViewHostMixins.ResultNavigating[other.HostName].Subscribe(results.OnNext);

        other.Engine.Navigate(model, view, null, resetHistory: false);
        results.OnNext(new ViewModelNavigatingEventArgs(null, model, NavigationType.New, view, host.HostName, null));

        await Assert.That(host.Shown).IsNull();
        await Assert.That(host.NavigationStack).IsEmpty();
        await Assert.That(other.Shown).IsSameReferenceAs(view);
    }

    /// <summary>Checks a back request does nothing when the host cannot supply its target.</summary>
    /// <param name="hasViewModel">Whether the host can supply the view model but not the view.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task NavigateBack_WithoutATarget_StaysPut(bool hasViewModel)
    {
        using var host = EngineHost.Create();
        using var model = new RecordingViewModel("current");
        using var created = new RecordingViewModel("created");
        host.Engine.Navigate(model, new RecordingView(), null, resetHistory: false);
        host.NavigationStack.Insert(0, typeof(RecordingViewModel));
        host.CreatedViewModel = hasViewModel ? created : null;

        var target = host.Engine.NavigateBack(null);

        await Assert.That(target).IsNull();
        await Assert.That(host.Engine.ActiveViewModel).IsSameReferenceAs(model);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(TwoEntries);
        await Assert.That(host.CanNavigateBack).IsTrue();
    }

    /// <summary>Checks a back request can reach an entry other code added to the public history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBack_ReachesAnEntryAddedByOtherCode()
    {
        using var host = EngineHost.Create();
        using var created = new RecordingViewModel("created");
        using var view = new RecordingView();
        host.Engine.Navigate(new RecordingViewModel("current"), new RecordingView(), null, resetHistory: false);
        host.NavigationStack.Insert(0, typeof(RecordingViewModel));
        host.CreatedViewModel = created;
        host.CreatedView = view;

        var target = host.Engine.NavigateBack(null);

        await Assert.That(target).IsSameReferenceAs(created);
        await Assert.That(host.Shown).IsSameReferenceAs(view);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Checks recording a back navigation works when other code supplied the whole history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RecordBack_WithOnlyForeignEntries_RemovesTheNewest()
    {
        using var host = EngineHost.Create();
        host.NavigationStack.Add(typeof(string));
        host.NavigationStack.Add(typeof(int));

        host.Engine.RecordBack();
        host.Engine.RecordBack();

        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.NavigationStack[0]).IsEqualTo(typeof(string));
        await Assert.That(host.Engine.CurrentView).IsNull();
        await Assert.That(host.Engine.ActiveViewModel).IsNull();
    }

    /// <summary>Checks a repeated setup still completes each request once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Setup_Twice_CompletesEachRequestOnce()
    {
        using var host = EngineHost.Create();
        host.Setup();

        host.Engine.Navigate(new RecordingViewModel("only"), new RecordingView(), null, resetHistory: false);

        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Checks setup and navigation do nothing for a host that was never registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnregisteredHost_IgnoresRequests()
    {
        using var host = new EngineHost();

        host.Setup();
        host.Engine.Navigate(new RecordingViewModel("nowhere"), new RecordingView(), null, resetHistory: false);

        await Assert.That(host.Shown).IsNull();
        await Assert.That(host.NavigationStack).IsEmpty();
    }

    /// <summary>Checks the engine publishes each view model that becomes current.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentViewModel_PublishesEachArrival()
    {
        using var host = EngineHost.Create();
        using var model = new RecordingViewModel("published");
        var arrivals = new List<INotifiyRoutableViewModel>();
        using var subscription = host.CurrentViewModel.Subscribe(arrivals.Add);

        host.Engine.Navigate(model, new RecordingView(), null, resetHistory: false);

        await Assert.That(arrivals).IsEquivalentTo([(INotifiyRoutableViewModel)model]);
    }

    /// <summary>Makes a host complete its requests on a clock that the test advances.</summary>
    /// <param name="host">The host.</param>
    /// <returns>The clock.</returns>
    private static VirtualClock Defer(EngineHost host)
    {
        var previous = RxSchedulers.MainThreadScheduler;
        var clock = new VirtualClock();
        try
        {
            RxSchedulers.MainThreadScheduler = clock;
            host.Engine.Setup(observeOnMainThread: true);
        }
        finally
        {
            RxSchedulers.MainThreadScheduler = previous;
        }

        return clock;
    }
}
