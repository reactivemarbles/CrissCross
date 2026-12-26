// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the colors of a <see cref="Snackbar"/>.</summary>
public sealed class SnackbarTests
{
    /// <summary>The maximum wait for a notification to finish.</summary>
    private const int CompletionTimeoutSeconds = 10;

    /// <summary>An appearance changes the background and both text colors. The secondary one keeps the colors of the style.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="background">The expected key of the background.</param>
    /// <param name="title">The expected key of the title color.</param>
    /// <param name="content">The expected key of the text color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ControlAppearance.Secondary, null, null, null)]
    [Arguments(ControlAppearance.Transparent, "SnackBarAppearanceTransparentBackground", null, null)]
    [Arguments(
        ControlAppearance.Primary,
        "SystemAccentColorSecondaryBrush",
        "TextOnAccentFillColorPrimaryBrush",
        "TextOnAccentFillColorSecondaryBrush")]
    [Arguments(
        ControlAppearance.Light,
        "SnackBarAppearanceLightBackground",
        "SnackBarAppearanceLightForeground",
        "SnackBarAppearanceLightContentForeground")]
    [Arguments(
        ControlAppearance.Dark,
        "SnackBarAppearanceDarkBackground",
        "SnackBarAppearanceDarkForeground",
        "SnackBarAppearanceDarkContentForeground")]
    [Arguments(
        ControlAppearance.Danger,
        "SnackBarAppearanceDangerBackground",
        "SnackBarAppearanceDarkForeground",
        "SnackBarAppearanceDarkContentForeground")]
    public async Task GetBrushKey_FollowsTheAppearance(ControlAppearance appearance, string? background, string? title, string? content)
    {
        var keys = await WinUiThread.Run(() => (
            Snackbar.GetBrushKey(appearance, Microsoft.UI.Xaml.Controls.Control.BackgroundProperty),
            Snackbar.GetBrushKey(appearance, Microsoft.UI.Xaml.Controls.Control.ForegroundProperty),
            Snackbar.GetBrushKey(appearance, Snackbar.ContentForegroundProperty)));

        await Assert.That(keys).IsEqualTo((background, title, content));
    }

    /// <summary>Showing and hiding raises one event per change of visibility.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsShown_RaisesOpenedAndClosedOnlyWhenChanged()
    {
        var isHidden = false;
        await WinUiThread.Run(async () =>
        {
            using var presenter = new SnackbarPresenter();
            var snackbar = new Snackbar(presenter);
            var opened = 0;
            var closed = 0;
            snackbar.Opened += (_, _) => opened++;
            snackbar.Closed += (_, _) => closed++;

            snackbar.IsShown = true;
            snackbar.IsShown = true;
            snackbar.IsShown = false;

            await Assert.That(opened).IsEqualTo(1);
            await Assert.That(closed).IsEqualTo(1);
            isHidden = !snackbar.IsShown;
        });
        await Assert.That(isHidden).IsTrue();
    }

    /// <summary>Queued notifications are displayed in order after the current notification is hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAsync_QueuesUntilCurrentSnackbarIsHidden()
    {
        var isHidden = false;
        await WinUiThread.Run(async () =>
        {
            using var presenter = new SnackbarPresenter();
            var first = new Snackbar(presenter) { Timeout = TimeSpan.FromMinutes(1) };
            var second = new Snackbar(presenter) { Timeout = TimeSpan.FromMinutes(1) };
            var secondOpened = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            second.Opened += (_, _) => _ = secondOpened.TrySetResult();

            await first.ShowAsync();
            await second.ShowAsync();
            await Assert.That(presenter.Content).IsSameReferenceAs(first);
            await Assert.That(first.IsShown).IsTrue();
            await Assert.That(second.IsShown).IsFalse();

            await presenter.HideCurrent();
            await secondOpened.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            await Assert.That(first.IsShown).IsFalse();
            await Assert.That(presenter.Content).IsSameReferenceAs(second);
            await presenter.HideCurrent();
            await Assert.That(second.IsShown).IsFalse();
            isHidden = presenter.Content is null;
        });
        await Assert.That(isHidden).IsTrue();
    }

    /// <summary>An immediate notification replaces the current one before the waiting queue continues.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAsync_ImmediateNotificationPrecedesQueue()
    {
        var isHidden = false;
        await WinUiThread.Run(async () =>
        {
            using var presenter = new SnackbarPresenter();
            var first = new Snackbar(presenter) { Timeout = TimeSpan.FromMinutes(1) };
            var queued = new Snackbar(presenter) { Timeout = TimeSpan.FromMinutes(1) };
            var immediate = new Snackbar(presenter) { Timeout = TimeSpan.FromMinutes(1) };
            var immediateOpened = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var queuedOpened = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            immediate.Opened += (_, _) => _ = immediateOpened.TrySetResult();
            queued.Opened += (_, _) => _ = queuedOpened.TrySetResult();

            await first.ShowAsync();
            await queued.ShowAsync();
            var showing = immediate.ShowAsync(true);
            await immediateOpened.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            await Assert.That(presenter.Content).IsSameReferenceAs(immediate);
            await Assert.That(queued.IsShown).IsFalse();
            await presenter.HideCurrent();
            await queuedOpened.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            await Assert.That(presenter.Content).IsSameReferenceAs(queued);
            await presenter.HideCurrent();
            await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            isHidden = presenter.Content is null;
        });
        await Assert.That(isHidden).IsTrue();
    }
}
