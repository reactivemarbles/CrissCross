// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks snackbars are shown one at a time and always make way for the next one.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class SnackbarPresenterTests
{
    /// <summary>The longest wait for a snackbar, in seconds.</summary>
    private const int LongestWait = 20;

    /// <summary>A display time that only ends early.</summary>
    private static readonly TimeSpan UntilHidden = Timeout.InfiniteTimeSpan;

    /// <summary>Checks queued snackbars follow each other, and the presenter is empty at the end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueuedSnackbars_AreShownInTurn()
    {
        using var presenter = new SnackbarPresenter();
        var first = new Snackbar { Timeout = TimeSpan.Zero };
        var second = new Snackbar { Timeout = UntilHidden };

        presenter.AddToQueue(first);
        presenter.AddToQueue(second);

        await Assert.That(presenter.SnackbarContent).IsSameReferenceAs(first);
        await WaitForAsync(presenter, second);
        await Assert.That(second.IsShown).IsTrue();
        await Assert.That(first.IsShown).IsFalse();
        await presenter.HideCurrentAsync();
        await Assert.That(presenter.SnackbarContent).IsNull();
        await Assert.That(presenter.Content).IsNull();
    }

    /// <summary>Checks hiding a snackbar early lets the next one in the queue follow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HidingTheCurrentSnackbar_ShowsTheNext()
    {
        using var presenter = new SnackbarPresenter();
        var first = new Snackbar(presenter) { Timeout = UntilHidden };
        var second = new Snackbar(presenter) { Timeout = UntilHidden };
        await presenter.HideCurrentAsync();
        first.Show();
        second.Show();

        await first.HideAsync();

        await Assert.That(first.IsShown).IsFalse();
        await WaitForAsync(presenter, second);
    }

    /// <summary>Checks an urgent snackbar goes ahead of the queue, which then carries on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UrgentSnackbar_GoesAheadOfTheQueue()
    {
        using var presenter = new SnackbarPresenter();
        var current = new Snackbar(presenter) { Timeout = UntilHidden };
        var waiting = new Snackbar(presenter) { Timeout = UntilHidden };
        var urgent = new Snackbar(presenter) { Timeout = UntilHidden };
        await presenter.ImmediatelyDisplayAsync(null!);
        current.Show(immediately: true);
        waiting.Show();

        urgent.Show(immediately: true);

        await WaitForAsync(presenter, urgent);
        await Assert.That(current.IsShown).IsFalse();
        await presenter.HideCurrentAsync();
        await WaitForAsync(presenter, waiting);
    }

    /// <summary>Checks the close button hides a snackbar that was given to the presenter directly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButton_HidesTheSnackbar()
    {
        using var presenter = new SnackbarPresenter();
        using var host = new ControlHost(presenter);
        var snackbar = new Snackbar { Timeout = UntilHidden, Content = "Saved" };
        presenter.AddToQueue(snackbar);
        host.Window.UpdateLayout();

        host.Click(host.Find<global::Avalonia.Controls.Button>("PART_CloseButton"));

        await WaitForAsync(presenter, null);
        await Assert.That(snackbar.IsShown).IsFalse();
    }

    /// <summary>Checks closing the window hides the snackbar at once, and later calls do no harm.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClosingTheWindow_HidesTheSnackbarAtOnce()
    {
        var presenter = new SnackbarPresenter();
        var snackbar = new Snackbar { Timeout = UntilHidden };
        using (new ControlHost(presenter))
        {
            presenter.AddToQueue(snackbar);
        }

        await WaitForAsync(presenter, null);
        await Assert.That(snackbar.IsShown).IsFalse();

        presenter.Dispose();
        presenter.Dispose();
        presenter.AddToQueue(snackbar);
        await Assert.That(presenter.SnackbarContent).IsNull();
        await Assert.That(new Snackbar().HideAsync().IsCompletedSuccessfully).IsTrue();
        await Assert.That(static () => new Snackbar().Show()).Throws<InvalidOperationException>();
    }

    /// <summary>Waits until the presenter shows a snackbar.</summary>
    /// <param name="presenter">The presenter.</param>
    /// <param name="expected">The snackbar, or <see langword="null"/> to wait until none is shown.</param>
    /// <returns>A task that finishes when the presenter shows it.</returns>
    private static async Task WaitForAsync(SnackbarPresenter presenter, Snackbar? expected)
    {
        const int pollMilliseconds = 10;
        using var poll = new PeriodicTimer(TimeSpan.FromMilliseconds(pollMilliseconds));
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(LongestWait));
        while (!ReferenceEquals(presenter.SnackbarContent, expected))
        {
            _ = await poll.WaitForNextTickAsync(limit.Token);
        }
    }
}
