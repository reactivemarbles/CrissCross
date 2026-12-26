// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using ContentDialogButton = Microsoft.UI.Xaml.Controls.ContentDialogButton;
using ContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the results of a <see cref="ContentDialog"/>.</summary>
public sealed class ContentDialogTests
{
    /// <summary>The primary and the secondary button have a result. The close button has none.</summary>
    /// <param name="button">The button.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ContentDialogButton.Primary, ContentDialogResult.Primary)]
    [Arguments(ContentDialogButton.Secondary, ContentDialogResult.Secondary)]
    [Arguments(ContentDialogButton.Close, ContentDialogResult.None)]
    [Arguments(ContentDialogButton.None, ContentDialogResult.None)]
    public async Task GetResult_IdentifiesTheButton(ContentDialogButton button, ContentDialogResult expected) =>
        await Assert.That(ContentDialog.GetResult(button)).IsEqualTo(expected);

    /// <summary>A button closes the hosted dialog and reports its result after removing it from the presenter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonCommand_ClosesHostedDialogWithSelectedResult()
    {
        var presenterIsEmpty = false;
        await WinUiThread.Run(async () =>
        {
            var presenter = new ContentPresenter();
            var dialog = new ContentDialog(presenter);
            ContentDialogButton? clicked = null;
            ContentDialogResult? closed = null;
            dialog.ButtonClicked += (_, args) => clicked = args.Button;
            dialog.Closed += (_, args) => closed = args.Result;

            var showing = dialog.ShowAsync();
            await Assert.That(presenter.Content).IsSameReferenceAs(dialog);
            ((ICommand)dialog.TemplateButtonCommand).Execute(ContentDialogButton.Secondary);

            await Assert.That(await showing).IsEqualTo(ContentDialogResult.Secondary);
            await Assert.That(clicked).IsEqualTo(ContentDialogButton.Secondary);
            await Assert.That(closed).IsEqualTo(ContentDialogResult.Secondary);
            presenterIsEmpty = presenter.Content is null;
        });
        await Assert.That(presenterIsEmpty).IsTrue();
    }

    /// <summary>A canceled closing request leaves the dialog open until a later request succeeds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hide_CanceledClosingKeepsDialogOpen()
    {
        var presenterIsEmpty = false;
        await WinUiThread.Run(async () =>
        {
            var presenter = new ContentPresenter();
            var dialog = new ContentDialog(presenter);
            var cancel = true;
            dialog.Closing += (_, args) => args.Cancel = cancel;
            var showing = dialog.ShowAsync();

            dialog.Hide(ContentDialogResult.Primary);
            await Assert.That(showing.IsCompleted).IsFalse();
            await Assert.That(presenter.Content).IsSameReferenceAs(dialog);
            cancel = false;
            dialog.Hide();

            await Assert.That(await showing).IsEqualTo(ContentDialogResult.None);
            presenterIsEmpty = presenter.Content is null;
        });
        await Assert.That(presenterIsEmpty).IsTrue();
    }

    /// <summary>Canceling a show removes the dialog and reports no result to the closed event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAsync_CancellationRemovesDialog()
    {
        var presenterIsEmpty = false;
        await WinUiThread.Run(async () =>
        {
            var presenter = new ContentPresenter();
            var dialog = new ContentDialog(presenter);
            using var cancellation = new CancellationTokenSource();
            ContentDialogResult? closed = null;
            dialog.Closed += (_, args) => closed = args.Result;
            var showing = dialog.ShowAsync(cancellation.Token);
            await cancellation.CancelAsync();

            await Assert.That(async () => await showing).Throws<OperationCanceledException>();
            await Assert.That(presenter.Content).IsNull();
            presenterIsEmpty = closed == ContentDialogResult.None;
        });
        await Assert.That(presenterIsEmpty).IsTrue();
    }

    /// <summary>A dialog requires a presenter and cannot be shown twice concurrently.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAsync_RejectsMissingPresenterAndConcurrentShow()
    {
        var presenterIsEmpty = false;
        await WinUiThread.Run(async () =>
        {
            var dialog = new ContentDialog();
            await Assert.That(async () => await dialog.ShowAsync()).Throws<InvalidOperationException>();
            dialog.ContentPresenter = new();
            var showing = dialog.ShowAsync();
            await Assert.That(async () => await dialog.ShowAsync()).Throws<InvalidOperationException>();
            dialog.Hide();
            presenterIsEmpty = await showing == ContentDialogResult.None;
        });
        await Assert.That(presenterIsEmpty).IsTrue();
    }
}
