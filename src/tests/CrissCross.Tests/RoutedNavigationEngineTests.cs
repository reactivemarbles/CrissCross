// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks the navigation rules that every platform host shares.</summary>
public sealed partial class RoutedNavigationEngineTests
{
    /// <summary>The callback for a pending request.</summary>
    private const string Navigating = "navigating";

    /// <summary>The history size after two forward navigations.</summary>
    private const int TwoEntries = 2;

    /// <summary>Checks a forward navigation shows the view, records it and notifies the target.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_ShowsViewAndNotifiesTarget()
    {
        using var host = EngineHost.Create();
        using var model = new RecordingViewModel("target");
        using var view = new RecordingView();
        var parameter = new object();

        host.Engine.Navigate(model, view, parameter, resetHistory: false);

        await Assert.That(host.Shown).IsSameReferenceAs(view);
        await Assert.That(view.ViewModel).IsSameReferenceAs(model);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.CanNavigateBack).IsFalse();
        await Assert.That(model.Events).IsEquivalentTo(["to"]);
        await Assert.That(model.Parameter).IsSameReferenceAs(parameter);
    }

    /// <summary>Checks the view model being left hears about it exactly once when its view has no handler.</summary>
    /// <param name="targetViewHandlesArrival">Whether the target view handles its own arrival.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Navigate_NotifiesSourceViewModelOnce(bool targetViewHandlesArrival)
    {
        using var host = EngineHost.Create();
        using var source = new RecordingViewModel("source");
        using var target = new RecordingViewModel("destination");
        using var sourceView = new RecordingView();
        using var targetView = new RecordingView { ViewModel = target };
        if (targetViewHandlesArrival)
        {
            targetView.WhenNavigatedTo(static (_, _) => { });
        }

        host.Engine.Navigate(source, sourceView, null, resetHistory: false);
        host.Engine.Navigate(target, targetView, null, resetHistory: false);

        await Assert.That(source.Events).IsEquivalentTo(["to", Navigating, "from"]);
        await Assert.That(target.Events).IsEquivalentTo(["to"]);
    }

    /// <summary>Checks a view that handles departure passes one notification to its view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_WhenSourceViewHandlesDeparture_NotifiesViewModelOnce()
    {
        using var host = EngineHost.Create();
        using var source = new RecordingViewModel("departing");
        using var target = new RecordingViewModel("arriving");
        using var sourceView = new RecordingView { ViewModel = source };
        using var targetView = new RecordingView();
        var handled = 0;
        sourceView.WhenNavigatedFrom(_ => handled++);

        host.Engine.Navigate(source, sourceView, null, resetHistory: false);
        host.Engine.Navigate(target, targetView, null, resetHistory: false);

        await Assert.That(handled).IsEqualTo(1);
        await Assert.That(source.Events).IsEquivalentTo(["to", Navigating, "from"]);
    }

    /// <summary>Checks a canceled request leaves the view, history and later notifications untouched.</summary>
    /// <param name="viewHandlesRequest">Whether the source view, instead of its view model, cancels.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Navigate_WhenCanceled_ChangesNothing(bool viewHandlesRequest)
    {
        using var host = EngineHost.Create();
        using var source = new RecordingViewModel("staying") { Cancel = !viewHandlesRequest };
        using var rejected = new RecordingViewModel("rejected");
        using var sourceView = new RecordingView { ViewModel = source };
        using var rejectedView = new RecordingView();
        if (viewHandlesRequest)
        {
            sourceView.WhenNavigating(static args =>
            {
                args.Cancel = true;
                return args;
            });
        }

        host.Engine.Navigate(source, sourceView, null, resetHistory: false);
        host.Engine.Navigate(rejected, rejectedView, null, resetHistory: true);

        await Assert.That(host.Shown).IsSameReferenceAs(sourceView);
        await Assert.That(host.Engine.CurrentView).IsSameReferenceAs(sourceView);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(source.Events).IsEquivalentTo(["to", Navigating]);
        await Assert.That(rejected.Events).IsEmpty();
    }

    /// <summary>Checks going back shows the recorded view and makes its view model the next source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBack_RestoresPreviousEntryAsTheSource()
    {
        using var host = EngineHost.Create();
        using var first = new RecordingViewModel("first");
        using var second = new RecordingViewModel("second");
        using var third = new RecordingViewModel("third");
        using var firstView = new RecordingView();
        host.Engine.Navigate(first, firstView, null, resetHistory: false);
        host.Engine.Navigate(second, new RecordingView(), null, resetHistory: false);

        var target = host.Engine.NavigateBack(null);
        host.Engine.Navigate(third, new RecordingView(), null, resetHistory: false);

        await Assert.That(target).IsSameReferenceAs(first);
        await Assert.That(host.LastType).IsEqualTo(NavigationType.New);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(TwoEntries);
        await Assert.That(first.Events).IsEquivalentTo(["to", Navigating, "from", "to", Navigating, "from"]);
        await Assert.That(second.Events).IsEquivalentTo(["to", Navigating, "from"]);
    }

    /// <summary>Checks back requests are refused when disabled or when there is no earlier entry.</summary>
    /// <param name="enabled">Whether back navigation is enabled.</param>
    /// <param name="entries">The number of forward navigations first.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, 2)]
    [Arguments(null, 2)]
    [Arguments(true, 1)]
    [Arguments(true, 0)]
    public async Task NavigateBack_WhenUnavailable_ReturnsNull(bool? enabled, int entries)
    {
        using var host = EngineHost.Create(enabled);
        for (var i = 0; i < entries; i++)
        {
            host.Engine.Navigate(new RecordingViewModel($"entry-{i}"), new RecordingView(), null, resetHistory: false);
        }

        await Assert.That(host.Engine.NavigateBack(null)).IsNull();
        await Assert.That(host.NavigationStack.Count).IsEqualTo(entries);
    }

    /// <summary>Checks a reset leaves only the new entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_WithReset_ReplacesHistory()
    {
        using var host = EngineHost.Create();
        host.Engine.Navigate(new RecordingViewModel("one"), new RecordingView(), null, resetHistory: false);
        host.Engine.Navigate(new RecordingViewModel("two"), new RecordingView(), null, resetHistory: false);

        host.Engine.Navigate(new RecordingViewModel("three"), new RecordingView(), null, resetHistory: true);

        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.CanNavigateBack).IsFalse();
    }

    /// <summary>Checks a request without a view or view model is ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_WithoutDestination_KeepsHistory()
    {
        using var host = EngineHost.Create();
        using var current = new RecordingViewModel("current");
        host.Engine.Navigate(current, new RecordingView(), null, resetHistory: false);

        host.Engine.Navigate(new RecordingViewModel("no-view"), null, null, resetHistory: true);
        host.Engine.Navigate(null, new RecordingView(), null, resetHistory: true);

        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(current.Events).IsEquivalentTo(["to"]);
    }

    /// <summary>Checks the view supplies the target when the caller has no view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_WithoutViewModel_UsesTheViewsOwn()
    {
        using var host = EngineHost.Create();
        using var model = new RecordingViewModel("owned");

        host.Engine.Navigate(null, new RecordingView { ViewModel = model }, null, resetHistory: false);

        await Assert.That(host.Engine.ActiveViewModel).IsSameReferenceAs(model);
    }

    /// <summary>Checks a navigation started by an arrival callback runs after the first one completes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_FromArrivalCallback_RunsAfterTheCurrentNavigation()
    {
        using var host = EngineHost.Create();
        using var redirected = new RecordingViewModel("redirected");
        using var redirecting = new RecordingViewModel("redirecting");
        var stackAtRedirect = -1;
        redirecting.OnArrival = () =>
        {
            host.Engine.Navigate(redirected, new RecordingView(), null, resetHistory: false);
            stackAtRedirect = host.NavigationStack.Count;
        };

        host.Engine.Navigate(redirecting, new RecordingView(), null, resetHistory: false);

        await Assert.That(stackAtRedirect).IsEqualTo(1);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(TwoEntries);
        await Assert.That(host.Engine.ActiveViewModel).IsSameReferenceAs(redirected);
        await Assert.That(redirecting.Events).IsEquivalentTo(["to", Navigating, "from"]);
    }

    /// <summary>Checks refresh restores missing content and trims history only when back is disabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_RestoresContentAndTrimsDisabledHistory()
    {
        using var host = EngineHost.Create();
        using var view = new RecordingView();
        host.Engine.Refresh();
        host.Engine.Navigate(new RecordingViewModel("old"), new RecordingView(), null, resetHistory: false);
        host.Engine.Navigate(new RecordingViewModel("latest"), view, null, resetHistory: false);
        host.Shown = null;

        host.Engine.Refresh();
        var keptWhileEnabled = host.NavigationStack.Count;
        host.NavigateBackIsEnabled = false;
        host.Engine.Refresh();

        await Assert.That(host.Shown).IsSameReferenceAs(view);
        await Assert.That(keptWhileEnabled).IsEqualTo(TwoEntries);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Checks entries that the platform navigated by itself are recorded and removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlatformNavigation_KeepsHistoryAndSourceInStep()
    {
        using var host = EngineHost.Create();
        using var first = new RecordingViewModel("engine");
        using var second = new RecordingViewModel("platform");
        host.Engine.Navigate(first, new RecordingView(), null, resetHistory: false);

        host.Engine.RecordForward(second, new RecordingView());
        var afterForward = host.Engine.ActiveViewModel;
        host.Engine.RecordBack();
        host.Engine.RecordBack();

        await Assert.That(afterForward).IsSameReferenceAs(second);
        await Assert.That(host.Engine.ActiveViewModel).IsSameReferenceAs(first);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Checks a disposed engine ignores requests and repeated disposal, and its history can still be read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_StopsNavigation()
    {
        var host = EngineHost.Create();
        host.Engine.Navigate(new RecordingViewModel("early"), new RecordingView(), null, resetHistory: false);
        host.Dispose();
        host.Dispose();

        host.Engine.Navigate(new RecordingViewModel("late"), new RecordingView(), null, resetHistory: false);

        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.Engine.NavigateBack(null)).IsNull();
        await Assert.That(() => host.Engine.Setup(observeOnMainThread: false)).Throws<ObjectDisposedException>();
    }
}
