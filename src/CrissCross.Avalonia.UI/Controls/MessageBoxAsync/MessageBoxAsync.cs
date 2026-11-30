// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides static methods that show a <see cref="MessageBox"/> and wait for the result asynchronously.</summary>
public static class MessageBoxAsync
{
    /// <summary>Shows a message box with an empty title, a "Close" button and no owner window.</summary>
    /// <param name="text">The text to display.</param>
    /// <returns>A task that gives the result when the message box is closed with one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<MessageBoxResult> ShowAsync(string text) =>
        ShowAsync(text, string.Empty, MessageBoxButton.Close, null);

    /// <summary>Shows a message box with a title, a "Close" button and no owner window.</summary>
    /// <param name="text">The text to display.</param>
    /// <param name="title">The window title.</param>
    /// <returns>A task that gives the result when the message box is closed with one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<MessageBoxResult> ShowAsync(string text, string title) =>
        ShowAsync(text, title, MessageBoxButton.Close, null);

    /// <summary>Shows a message box with a title and a chosen button, with no owner window.</summary>
    /// <param name="text">The text to display.</param>
    /// <param name="title">The window title.</param>
    /// <param name="buttons">
    /// The button to label: primary is "OK", secondary is "Cancel" and close is "Close". The other button texts are empty.
    /// Any other value leaves all three texts empty.
    /// </param>
    /// <returns>A task that gives the result when the message box is closed with one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<MessageBoxResult> ShowAsync(string text, string title, MessageBoxButton buttons) =>
        ShowAsync(text, title, buttons, null);

    /// <summary>Shows a message box with the specified text, title, button and owner window.</summary>
    /// <param name="text">The text to display.</param>
    /// <param name="title">The window title.</param>
    /// <param name="buttons">
    /// The button to label: primary is "OK", secondary is "Cancel" and close is "Close". The other button texts are empty.
    /// Any other value leaves all three texts empty.
    /// </param>
    /// <param name="owner">The owner window of a modal dialog, or null to show the message box without an owner.</param>
    /// <returns>A task that gives the result when the message box is closed with one.</returns>
    public static Task<MessageBoxResult> ShowAsync(
        string text,
        string title,
        MessageBoxButton buttons,
        Window? owner)
    {
        var messageBox = new MessageBox { Title = title, Content = text };

        ConfigureButtons(messageBox, buttons);

        return messageBox.ShowDialogAsync(owner);
    }

    /// <summary>Sets the three button texts of a message box to match the chosen button.</summary>
    /// <param name="messageBox">The message box to change.</param>
    /// <param name="buttons">The button that receives a label.</param>
    private static void ConfigureButtons(MessageBox messageBox, MessageBoxButton buttons)
    {
        var (primaryButtonText, secondaryButtonText, closeButtonText) = buttons switch
        {
            MessageBoxButton.Primary => ("OK", string.Empty, string.Empty),
            MessageBoxButton.Secondary => (string.Empty, "Cancel", string.Empty),
            MessageBoxButton.Close => (string.Empty, string.Empty, "Close"),
            _ => (string.Empty, string.Empty, string.Empty),
        };

        messageBox.PrimaryButtonText = primaryButtonText;
        messageBox.SecondaryButtonText = secondaryButtonText;
        messageBox.CloseButtonText = closeButtonText;
    }
}
