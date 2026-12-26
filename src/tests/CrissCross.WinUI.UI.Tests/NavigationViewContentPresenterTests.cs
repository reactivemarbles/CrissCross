// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using NativePage = Microsoft.UI.Xaml.Controls.Page;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the view's navigation notifications and the native presenter's scroll policy.</summary>
public sealed class NavigationViewContentPresenterTests
{
    /// <summary>Canceling a page change keeps the current content and sends no arrival or departure to either page.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowPage_CancelKeepsTheCurrentContent()
    {
        var result = await WinUiThread.Run(static () =>
        {
            var presenter = new NavigationViewContentPresenter { TransitionDuration = 0, Transition = Transition.None };
            var current = new Observer();
            var candidate = new Observer();
            var first = new NativePage { DataContext = current };
            var second = new NativePage { DataContext = candidate };
            var initial = presenter.ShowPage(first);
            presenter.PageNavigating += static (_, args) => args.Cancel = true;
            var accepted = presenter.ShowPage(second);
            return (Initial: initial, Accepted: accepted, FirstRetained: ReferenceEquals(presenter.Content, first), current.Arrivals, current.Departures, CandidateArrivals: candidate.Arrivals);
        });

        await Assert.That(result.Initial).IsTrue();
        await Assert.That(result.Accepted).IsFalse();
        await Assert.That(result.FirstRetained).IsTrue();
        await Assert.That(result.Arrivals).IsEqualTo(1);
        await Assert.That(result.Departures).IsEqualTo(0);
        await Assert.That(result.CandidateArrivals).IsEqualTo(0);
    }

    /// <summary>Page changes notify the current and incoming data contexts once, while template transfers remain silent.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowPage_NotifiesDataContextsAndTransfersContentSilently()
    {
        var result = await WinUiThread.Run(static () =>
        {
            var presenter = new NavigationViewContentPresenter { TransitionDuration = 0 };
            var firstContext = new Observer();
            var nextContext = new Observer();
            var first = new NativePage { DataContext = firstContext };
            var next = new NativeGrid { DataContext = nextContext };
            object? lastEventPage = null;
            presenter.PageNavigated += (_, args) => lastEventPage = args.Page;
            var firstShown = presenter.ShowPage(first);
            var nextShown = presenter.ShowPage(next);
            var released = presenter.Release();
            presenter.Restore(next);
            var cleared = presenter.ShowPage(null);
            return (
                FirstShown: firstShown,
                NextShown: nextShown,
                Cleared: cleared,
                RestoredPageReleased: ReferenceEquals(released, next),
                CorrectEventPage: ReferenceEquals(lastEventPage, next),
                firstContext.Departures,
                nextContext.Arrivals,
                NextDepartures: nextContext.Departures);
        });

        await Assert.That(result.FirstShown && result.NextShown && result.Cleared).IsTrue();
        await Assert.That(result.RestoredPageReleased && result.CorrectEventPage).IsTrue();
        await Assert.That(result.Departures).IsEqualTo(1);
        await Assert.That(result.Arrivals).IsEqualTo(1);
        await Assert.That(result.NextDepartures).IsEqualTo(0);
    }

    /// <summary>A page scrolls by default, a generic element does not, and an explicit scroll mode overrides both.</summary>
    /// <param name="isPage">Whether to show a native page.</param>
    /// <param name="mode">An explicit scroll mode, if any.</param>
    /// <param name="expected">Whether the presenter should scroll.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, null, true)]
    [Arguments(false, null, false)]
    [Arguments(true, ScrollMode.Disabled, false)]
    [Arguments(false, ScrollMode.Enabled, true)]
    public async Task ShowPage_UsesThePageScrollMode(bool isPage, ScrollMode? mode, bool expected)
    {
        var scrolls = await WinUiThread.Run(() =>
        {
            var presenter = new NavigationViewContentPresenter { TransitionDuration = 0 };
            Microsoft.UI.Xaml.FrameworkElement content = isPage ? new NativePage() : new NativeGrid();
            if (mode is { } explicitMode)
            {
                ScrollViewer.SetVerticalScrollMode(content, explicitMode);
            }

            _ = presenter.ShowPage(content);
            return presenter.IsDynamicScrollViewerEnabled;
        });

        await Assert.That(scrolls).IsEqualTo(expected);
    }

    /// <summary>Records navigation notifications delivered to a view's data context.</summary>
    private sealed class Observer : INavigationAware
    {
        /// <summary>Gets the number of arrivals.</summary>
        internal int Arrivals { get; private set; }

        /// <summary>Gets the number of departures.</summary>
        internal int Departures { get; private set; }

        /// <inheritdoc />
        public void OnNavigatedTo() => Arrivals++;

        /// <inheritdoc />
        public void OnNavigatedFrom() => Departures++;
    }
}
