// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A window for showing a message and collecting the user's choice. It stays on top of other windows.</summary>
[System.Diagnostics.DebuggerDisplay("MessageBox: {ShowTitle}")]
public class MessageBox : Window
{
    /// <summary>Identifies the <see cref="ShowTitle"/> styled property.</summary>
    public static readonly StyledProperty<bool> ShowTitleProperty = AvaloniaProperty.Register<MessageBox, bool>(
        nameof(ShowTitle),
        true);

    /// <summary>Identifies the <see cref="PrimaryButtonText"/> styled property.</summary>
    public static readonly StyledProperty<string> PrimaryButtonTextProperty = AvaloniaProperty.Register<
        MessageBox,
        string
    >(nameof(PrimaryButtonText), string.Empty);

    /// <summary>Identifies the <see cref="SecondaryButtonText"/> styled property.</summary>
    public static readonly StyledProperty<string> SecondaryButtonTextProperty = AvaloniaProperty.Register<
        MessageBox,
        string
    >(nameof(SecondaryButtonText), string.Empty);

    /// <summary>Identifies the <see cref="CloseButtonText"/> styled property.</summary>
    public static readonly StyledProperty<string> CloseButtonTextProperty = AvaloniaProperty.Register<
        MessageBox,
        string
    >(nameof(CloseButtonText), "Close");

    /// <summary>Identifies the <see cref="IsPrimaryButtonEnabled"/> styled property.</summary>
    public static readonly StyledProperty<bool> IsPrimaryButtonEnabledProperty = AvaloniaProperty.Register<
        MessageBox,
        bool
    >(nameof(IsPrimaryButtonEnabled), true);

    /// <summary>Identifies the <see cref="IsSecondaryButtonEnabled"/> styled property.</summary>
    public static readonly StyledProperty<bool> IsSecondaryButtonEnabledProperty = AvaloniaProperty.Register<
        MessageBox,
        bool
    >(nameof(IsSecondaryButtonEnabled), true);

    /// <summary>Completes the task returned by <c>ShowDialogAsync</c> with the chosen result.</summary>
    private TaskCompletionSource<MessageBoxResult>? _tcs;

    /// <summary>Initializes a new instance of the <see cref="MessageBox"/> class. The window is set to stay on top.</summary>
    public MessageBox() => Topmost = true;

    /// <summary>Gets or sets a value indicating whether the message box shows its title. The default is true.</summary>
    public bool ShowTitle
    {
        get => GetValue(ShowTitleProperty);
        set => SetValue(ShowTitleProperty, value);
    }

    /// <summary>Gets or sets the text to display on the primary button. The default is an empty string.</summary>
    public string PrimaryButtonText
    {
        get => GetValue(PrimaryButtonTextProperty);
        set => SetValue(PrimaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the secondary button. The default is an empty string.</summary>
    public string SecondaryButtonText
    {
        get => GetValue(SecondaryButtonTextProperty);
        set => SetValue(SecondaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the close button. The default is "Close".</summary>
    public string CloseButtonText
    {
        get => GetValue(CloseButtonTextProperty);
        set => SetValue(CloseButtonTextProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the primary button is enabled. The default is true.</summary>
    public bool IsPrimaryButtonEnabled
    {
        get => GetValue(IsPrimaryButtonEnabledProperty);
        set => SetValue(IsPrimaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the secondary button is enabled. The default is true.</summary>
    public bool IsSecondaryButtonEnabled
    {
        get => GetValue(IsSecondaryButtonEnabledProperty);
        set => SetValue(IsSecondaryButtonEnabledProperty, value);
    }

    /// <summary>Shows the message box with no owner window and waits for a result.</summary>
    /// <returns>A task that gives the result passed to <see cref="Close(MessageBoxResult)"/>.</returns>
    /// <remarks>Closing the window in any other way does not complete the task.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<MessageBoxResult> ShowDialogAsync() => ShowDialogAsync(null, CancellationToken.None);

    /// <summary>Shows the message box and waits for a result. With an owner, it opens as a modal dialog, which blocks input to the owner.</summary>
    /// <param name="owner">The owner window, or null to show the message box without an owner.</param>
    /// <returns>A task that gives the result passed to <see cref="Close(MessageBoxResult)"/>.</returns>
    /// <remarks>Closing the window in any other way does not complete the task.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<MessageBoxResult> ShowDialogAsync(Window? owner) => ShowDialogAsync(owner, CancellationToken.None);

    /// <summary>Shows the message box with no owner window and waits for a result.</summary>
    /// <param name="cancellationToken">A token that cancels the wait. Cancelling does not close the window.</param>
    /// <returns>A task that gives the result passed to <see cref="Close(MessageBoxResult)"/>.</returns>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> is cancelled before a result is set.</exception>
    /// <remarks>Closing the window in any other way does not complete the task.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<MessageBoxResult> ShowDialogAsync(CancellationToken cancellationToken) =>
        ShowDialogAsync(null, cancellationToken);

    /// <summary>Shows the message box and waits for a result. With an owner, it opens as a modal dialog, which blocks input to the owner.</summary>
    /// <param name="owner">The owner window, or null to show the message box without an owner.</param>
    /// <param name="cancellationToken">
    /// A token that cancels the wait. Cancelling does not close the window.
    /// With an owner, the task sees the cancellation only after the window closes.
    /// </param>
    /// <returns>A task that gives the result passed to <see cref="Close(MessageBoxResult)"/>.</returns>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> is cancelled before a result is set.</exception>
    /// <remarks>Closing the window in any other way does not complete the task.</remarks>
    public async Task<MessageBoxResult> ShowDialogAsync(Window? owner, CancellationToken cancellationToken)
    {
        _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        var tokenRegistration = cancellationToken.UnsafeRegister(
            o => _tcs.TrySetCanceled((CancellationToken)o!),
            cancellationToken);

        try
        {
            if (owner is not null)
            {
                await ShowDialog(owner);
            }
            else
            {
                Show();
            }

            return await _tcs.Task;
        }
        finally
        {
            await tokenRegistration.DisposeAsync();
        }
    }

    /// <summary>Closes the message box with the specified result.</summary>
    /// <param name="result">The result that the waiting <c>ShowDialogAsync</c> task returns.</param>
    public void Close(MessageBoxResult result)
    {
        _tcs?.TrySetResult(result);
        Close();
    }

    /// <summary>Handles a button click by closing the message box with the matching result.</summary>
    /// <param name="button">The button that was clicked. Any button other than primary or secondary gives <see cref="MessageBoxResult.None"/>.</param>
    protected virtual void OnButtonClick(MessageBoxButton button)
    {
        var result = button switch
        {
            MessageBoxButton.Primary => MessageBoxResult.Primary,
            MessageBoxButton.Secondary => MessageBoxResult.Secondary,
            _ => MessageBoxResult.None,
        };

        Close(result);
    }
}
