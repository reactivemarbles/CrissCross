// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks dialogs and message boxes close with the choice the user made.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class DialogTests
{
    /// <summary>The title of the dialog.</summary>
    private const string Heading = "Unsaved file";

    /// <summary>The text of the dialog.</summary>
    private const string Question = "Keep the changes?";

    /// <summary>The caption of the primary button.</summary>
    private const string SaveCaption = "Save";

    /// <summary>The caption of the secondary button.</summary>
    private const string DiscardCaption = "Discard";

    /// <summary>The caption of the close button.</summary>
    private const string CloseCaption = "Close";

    /// <summary>The longest time to wait for a dialog to close.</summary>
    private static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Checks a click runs the button's command and closes the dialog with its result.</summary>
    /// <param name="caption">The caption of the button.</param>
    /// <param name="button">The button reported by the event.</param>
    /// <param name="expected">The result of the dialog.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(SaveCaption, ContentDialogButton.Primary, ContentDialogResult.Primary)]
    [Arguments(DiscardCaption, ContentDialogButton.Secondary, ContentDialogResult.Secondary)]
    [Arguments(CloseCaption, ContentDialogButton.Close, ContentDialogResult.None)]
    public async Task DialogButton_ClosesTheDialog(string caption, ContentDialogButton button, ContentDialogResult expected)
    {
        var command = new RecordingCommand();
        var dialog = CreateDialog();
        dialog.PrimaryButtonCommand = command;
        dialog.SecondaryButtonCommand = command;
        dialog.CloseButtonCommand = command;
        List<ContentDialogButton> clicked = [];
        List<ContentDialogResult> closed = [];
        dialog.ButtonClicked += (_, e) => clicked.Add(e.Button);
        dialog.Closed += (_, e) => closed.Add(e.Result);
        using var host = new ControlHost(dialog.ContentPresenter!);
        var result = Show(dialog);
        host.Click(FindButton(dialog, caption));
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(expected);
        await Assert.That(clicked.SequenceEqual([button])).IsTrue();
        await Assert.That(closed.SequenceEqual([expected])).IsTrue();
        await Assert.That(command.Parameters.Count).IsEqualTo(1);
        await Assert.That(dialog.ContentPresenter!.Content).IsNull();
    }

    /// <summary>Checks the Enter key presses the default button.</summary>
    /// <param name="button">The default button.</param>
    /// <param name="expected">The result of the dialog.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ContentDialogButton.Primary, ContentDialogResult.Primary)]
    [Arguments(ContentDialogButton.Secondary, ContentDialogResult.Secondary)]
    [Arguments(ContentDialogButton.Close, ContentDialogResult.None)]
    public async Task EnterKey_PressesTheDefaultButton(ContentDialogButton button, ContentDialogResult expected)
    {
        var dialog = CreateDialog();
        dialog.DefaultButton = button;
        using var host = new ControlHost(dialog.ContentPresenter!);
        var result = Show(dialog);
        host.Window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(expected);
    }

    /// <summary>Checks buttons inside the dialog's content do not close it, and a handler can keep it open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dialog_StaysOpenUntilItMayClose()
    {
        var inner = new Button { Name = "PART_PrimaryButton", Content = "Inner" };
        var dialog = CreateDialog();
        dialog.Content = inner;
        var isOpened = false;
        var mayClose = false;
        dialog.Opened += (_, _) => isOpened = true;
        dialog.Closing += (_, e) => e.Cancel = !mayClose;
        using var host = new ControlHost(dialog.ContentPresenter!);
        var result = Show(dialog);
        await Assert.That(isOpened).IsTrue();
        mayClose = true;
        host.Click(inner);
        await Assert.That(result.IsCompleted).IsFalse();
        mayClose = false;
        dialog.Hide();
        await Assert.That(result.IsCompleted).IsFalse();
        mayClose = true;
        dialog.Hide();
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(ContentDialogResult.None);
    }

    /// <summary>Checks cancelling takes the dialog away, and a dialog without a place to go is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CancelledDialog_IsRemoved()
    {
        using var cancellation = new CancellationTokenSource();
        var dialog = CreateDialog();
        using var host = new ControlHost(dialog.ContentPresenter!);
        var result = dialog.ShowAsync(cancellation.Token);
        await cancellation.CancelAsync();
        await Assert.That(async () => await result.WaitAsync(CloseTimeout)).Throws<OperationCanceledException>();
        await Assert.That(dialog.ContentPresenter!.Content).IsNull();
        await Assert.That(static async () => await new ContentDialog().ShowAsync()).Throws<InvalidOperationException>();
    }

    /// <summary>Checks a message box shows its text and closes with the button that was clicked.</summary>
    /// <param name="caption">The caption of the button.</param>
    /// <param name="expected">The result of the message box.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(SaveCaption, MessageBoxResult.Primary)]
    [Arguments(DiscardCaption, MessageBoxResult.Secondary)]
    [Arguments(CloseCaption, MessageBoxResult.None)]
    public async Task MessageBoxButton_ClosesTheMessageBox(string caption, MessageBoxResult expected)
    {
        var box = CreateMessageBox();
        var result = box.ShowDialogAsync();
        Dispatcher.UIThread.RunJobs();
        await Assert.That(HasText(box, Question)).IsTrue();
        await Assert.That(HasText(box, Heading)).IsTrue();
        ControlHost.Click(box, FindButton(box, caption), MouseButton.Left);
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(expected);
        await Assert.That(box.IsVisible).IsFalse();
    }

    /// <summary>Checks the title and buttons that are not wanted are left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnwantedParts_AreHidden()
    {
        var box = new MessageBox { Title = Heading, ShowTitle = false, IsSecondaryButtonEnabled = false, SecondaryButtonText = DiscardCaption };
        var result = box.ShowDialogAsync();
        Dispatcher.UIThread.RunJobs();
        await Assert.That(HasText(box, Heading)).IsFalse();
        await Assert.That(FindButton(box, string.Empty).IsVisible).IsFalse();
        await Assert.That(FindButton(box, DiscardCaption).IsEffectivelyEnabled).IsFalse();
        box.Close(MessageBoxResult.Secondary);
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(MessageBoxResult.Secondary);
    }

    /// <summary>Checks closing the window counts as no choice, with and without an owner.</summary>
    /// <param name="hasOwner">Whether another window owns the message box.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ClosedWindow_GivesNoChoice(bool hasOwner)
    {
        var owner = new Controls.Window();
        owner.Show();
        try
        {
            var box = CreateMessageBox();
            var result = box.ShowDialogAsync(hasOwner ? owner : null);
            box.Close();
            await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(MessageBoxResult.None);
        }
        finally
        {
            owner.Close();
        }
    }

    /// <summary>Checks cancelling closes the message box, with and without an owner.</summary>
    /// <param name="hasOwner">Whether another window owns the message box.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task CancelledMessageBox_Closes(bool hasOwner)
    {
        using var cancellation = new CancellationTokenSource();
        var owner = new Controls.Window();
        owner.Show();
        try
        {
            var box = CreateMessageBox();
            var result = hasOwner ? box.ShowDialogAsync(owner, cancellation.Token) : box.ShowDialogAsync(cancellation.Token);
            await cancellation.CancelAsync();
            await Assert.That(async () => await result.WaitAsync(CloseTimeout)).Throws<OperationCanceledException>();
            await Assert.That(box.IsVisible).IsFalse();
            var late = CreateMessageBox();
            await Assert.That(async () => await late.ShowDialogAsync(cancellation.Token)).Throws<OperationCanceledException>();
            await Assert.That(late.IsVisible).IsFalse();
        }
        finally
        {
            owner.Close();
        }
    }

    /// <summary>Shows a dialog and lays it out.</summary>
    /// <param name="dialog">The dialog.</param>
    /// <returns>The result to come.</returns>
    private static Task<ContentDialogResult> Show(ContentDialog dialog)
    {
        var result = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();
        return result;
    }

    /// <summary>Creates a dialog with three buttons and a place to show it.</summary>
    /// <returns>The dialog.</returns>
    private static ContentDialog CreateDialog() =>
        new() { Title = Heading, Content = Question, PrimaryButtonText = SaveCaption, SecondaryButtonText = DiscardCaption, ContentPresenter = new() };

    /// <summary>Creates a message box with three buttons.</summary>
    /// <returns>The message box.</returns>
    private static MessageBox CreateMessageBox() =>
        new() { Title = Heading, Content = Question, PrimaryButtonText = SaveCaption, SecondaryButtonText = DiscardCaption };

    /// <summary>Finds a button by its caption.</summary>
    /// <param name="control">The control that shows it.</param>
    /// <param name="caption">The caption.</param>
    /// <returns>The button.</returns>
    /// <exception cref="InvalidOperationException">There is no such button.</exception>
    private static Button FindButton(Control control, string caption)
    {
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is Button button && Equals(button.Content, caption))
            {
                return button;
            }
        }

        throw new InvalidOperationException($"There is no {caption} button.");
    }

    /// <summary>Checks whether a control shows some text.</summary>
    /// <param name="control">The control.</param>
    /// <param name="text">The text.</param>
    /// <returns>Whether the text is visible.</returns>
    private static bool HasText(Control control, string text)
    {
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is global::Avalonia.Controls.TextBlock { IsEffectivelyVisible: true } block && block.Text == text)
            {
                return true;
            }
        }

        return false;
    }
}
