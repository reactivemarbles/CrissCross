// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the results of a <see cref="MessageBox"/>.</summary>
public sealed class MessageBoxTests
{
    /// <summary>The maximum wait for a dialog to finish.</summary>
    private const int CompletionTimeoutSeconds = 10;

    /// <summary>The primary and the secondary button have a result. The close button has none.</summary>
    /// <param name="button">The button.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Controls.MessageBoxButton.Primary, Controls.MessageBoxResult.Primary)]
    [Arguments(Controls.MessageBoxButton.Secondary, Controls.MessageBoxResult.Secondary)]
    [Arguments(Controls.MessageBoxButton.Close, Controls.MessageBoxResult.None)]
    public async Task GetResult_IdentifiesTheButton(Controls.MessageBoxButton button, Controls.MessageBoxResult expected) =>
        await Assert.That(MessageBox.GetResult(button)).IsEqualTo(expected);

    /// <summary>The template command closes a shown message box with the selected result.</summary>
    /// <param name="button">The button chosen by the user.</param>
    /// <param name="expected">The result returned by the message box.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Controls.MessageBoxButton.Primary, Controls.MessageBoxResult.Primary)]
    [Arguments(Controls.MessageBoxButton.Secondary, Controls.MessageBoxResult.Secondary)]
    [Arguments(Controls.MessageBoxButton.Close, Controls.MessageBoxResult.None)]
    public async Task ShowDialogAsync_ButtonReturnsSelectedResult(Controls.MessageBoxButton button, Controls.MessageBoxResult expected)
    {
        var result = Controls.MessageBoxResult.None;
        await WinUiThread.Run(async () =>
        {
            var box = new MessageBox();
            var showing = box.ShowDialogAsync(false);
            ((ICommand)box.TemplateButtonCommand!).Execute(button);

            result = await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            await Assert.That(async () => await box.ShowDialogAsync(false)).Throws<InvalidOperationException>();
        });
        await Assert.That(result).IsEqualTo(expected);
    }

    /// <summary>Cancellation closes a shown message box and completes its task as canceled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_CancellationClosesWindow()
    {
        var isCanceled = false;
        await WinUiThread.Run(async () =>
        {
            var box = new MessageBox();
            using var cancellation = new CancellationTokenSource();
            var showing = box.ShowDialogAsync(false, cancellation.Token);
            await cancellation.CancelAsync();

            await Assert.That(async () => await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds))).Throws<OperationCanceledException>();
            await Assert.That(async () => await box.ShowDialogAsync(false)).Throws<InvalidOperationException>();
            isCanceled = showing.IsCanceled;
        });
        await Assert.That(isCanceled).IsTrue();
    }

    /// <summary>A token canceled before showing leaves the message box available for a later request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_PreCanceledTokenDoesNotConsumeWindow()
    {
        var result = Controls.MessageBoxResult.None;
        var wasCanceled = false;
        await WinUiThread.Run(async () =>
        {
            var box = new MessageBox();
            using var cancellation = new CancellationTokenSource();
            await cancellation.CancelAsync();
            var canceled = box.ShowDialogAsync(false, cancellation.Token);
            try
            {
                _ = await canceled.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            }
            catch (OperationCanceledException)
            {
                wasCanceled = true;
            }

            var showing = box.ShowDialogAsync(false);
            ((ICommand)box.TemplateButtonCommand!).Execute(Controls.MessageBoxButton.Primary);
            result = await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
        });

        await Assert.That(wasCanceled).IsTrue();
        await Assert.That(result).IsEqualTo(Controls.MessageBoxResult.Primary);
    }

    /// <summary>Destroying a shown window completes its request without a button result.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_DestroyingWindowReturnsNone()
    {
        var result = Controls.MessageBoxResult.Primary;
        await WinUiThread.Run(async () =>
        {
            var box = new MessageBox();
            var showing = box.ShowDialogAsync(false);
            box.AppWindow.Destroy();
            result = await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
        });

        await Assert.That(result).IsEqualTo(Controls.MessageBoxResult.None);
    }
}
