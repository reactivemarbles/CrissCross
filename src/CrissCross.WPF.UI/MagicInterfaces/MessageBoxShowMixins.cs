// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxResult = System.Windows.MessageBoxResult;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Routes message box and busy requests from views and view models to their registered handlers.</summary>
public static class MessageBoxShowMixins
{
    /// <summary>The standard message box handlers keyed by host window name.</summary>
    private static readonly Dictionary<
        string,
        SingleAssign<Func<Tuple<string, string, MessageBoxButton>, Task<MessageBoxResult>>>
    > messageBoxFunc = [];

    /// <summary>The custom message box handlers keyed by host window name.</summary>
    private static readonly Dictionary<
        string,
        SingleAssign<Func<CustomMessageBoxRequest, Task<CustomMessageBoxResult>>>
    > messageBoxCustomFunc = [];

    /// <summary>The application-wide handler for changes to busy state.</summary>
    private static readonly SingleAssign<Action<string, bool, string>> busyFunc = new();

    /// <summary>Lets a requester display messages and report changes to busy state.</summary>
    /// <param name="requester">The view or view model making the request.</param>
    extension(ICanShowMessages requester)
    {
        /// <summary>Displays a message box with an OK button and no title.</summary>
        /// <param name="bbcode">The message text. Use BBCode to format it.</param>
        /// <returns>A task whose result is the user's choice or dismissal.</returns>
        /// <exception cref="ArgumentException">The requester's owner name is empty or contains only whitespace.</exception>
        /// <exception cref="ArgumentNullException">The requester's owner name is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">No standard message box handler is registered for the owner.</exception>
        /// <remarks>Click outside the message area to dismiss the box.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<MessageBoxResult> MessageBoxShow(string bbcode) =>
            requester.MessageBoxShow(bbcode, string.Empty, MessageBoxButton.OK);

        /// <summary>Displays a message box with a title and an OK button.</summary>
        /// <param name="bbcode">The message text. Use BBCode to format it.</param>
        /// <param name="title">The title to display above the message.</param>
        /// <returns>A task whose result is the user's choice or dismissal.</returns>
        /// <exception cref="ArgumentException">The requester's owner name is empty or contains only whitespace.</exception>
        /// <exception cref="ArgumentNullException">The requester's owner name is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">No standard message box handler is registered for the owner.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<MessageBoxResult> MessageBoxShow(string bbcode, string title) =>
            requester.MessageBoxShow(bbcode, title, MessageBoxButton.OK);

        /// <summary>Displays a dismissible message box using the requested title and standard buttons.</summary>
        /// <param name="bbcode">The message text. Use BBCode to format it.</param>
        /// <param name="title">The title to display above the message.</param>
        /// <param name="messageBoxButton">The set of standard buttons to show.</param>
        /// <returns>A task whose result is the user's choice or dismissal.</returns>
        /// <exception cref="ArgumentException">The requester's owner name is empty or contains only whitespace.</exception>
        /// <exception cref="ArgumentNullException">The requester's owner name is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">No standard message box handler is registered for the owner.</exception>
        public Task<MessageBoxResult> MessageBoxShow(string bbcode, string title, MessageBoxButton messageBoxButton)
        {
            var owner = GetValidatedOwner(requester);

            if (!messageBoxFunc.TryGetValue(owner, out var value))
            {
                throw new InvalidOperationException("No listener found for message box.");
            }

            return value.Value?.Invoke(new Tuple<string, string, MessageBoxButton>(bbcode, title, messageBoxButton))
                ?? Task.FromResult(MessageBoxResult.None);
        }

        /// <summary>Displays a dismissible message box with custom button text.</summary>
        /// <param name="request">The message, button text and other display options.</param>
        /// <returns>A task whose result is the user's choice or dismissal.</returns>
        /// <exception cref="ArgumentException">The requester's owner name is empty or contains only whitespace.</exception>
        /// <exception cref="ArgumentNullException">The requester's owner name is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">No custom message box handler is registered for the owner.</exception>
        /// <remarks>Click outside the message area to dismiss the box.</remarks>
        public Task<CustomMessageBoxResult> MessageBoxShow(CustomMessageBoxRequest request)
        {
            var owner = GetValidatedOwner(requester);

            if (!messageBoxCustomFunc.TryGetValue(owner, out var value))
            {
                throw new InvalidOperationException("No listener found for message box.");
            }

            return value.Value?.Invoke(request) ?? Task.FromResult(CustomMessageBoxResult.None);
        }

        /// <summary>Reports a change to an operation's busy state without a status message.</summary>
        /// <param name="call">The name that identifies the operation.</param>
        /// <param name="busy"><see langword="true"/> when the operation is busy; otherwise, <see langword="false"/>.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void IsBusy(string call, bool busy) => requester.IsBusy(call, busy, string.Empty);

        /// <summary>Reports an operation's busy state and status message to the registered handler, if any.</summary>
        /// <param name="call">The name that identifies the operation.</param>
        /// <param name="busy"><see langword="true"/> when the operation is busy; otherwise, <see langword="false"/>.</param>
        /// <param name="message">The status message to send to the handler.</param>
        public void IsBusy(string call, bool busy, string message)
        {
            ThrowHelper.ThrowIfNull(requester, nameof(requester));

            busyFunc.Value?.Invoke(call, busy, message);
        }
    }

    /// <summary>Registers handlers for display and busy requests.</summary>
    /// <param name="dummy">The listener that hosts or forwards the requests.</param>
    extension(IListenForMessages dummy)
    {
        /// <summary>Registers the first application-wide handler for busy state changes.</summary>
        /// <param name="e">Receives the operation name, busy flag and status message.</param>
        public void ListenForBusy(Action<string, bool, string> e)
        {
            ThrowHelper.ThrowIfNull(dummy, nameof(dummy));

            busyFunc.Assign(e);
        }

        /// <summary>Registers the first standard message box handler for the listener's window name.</summary>
        /// <param name="e">Receives the message, title and buttons and returns a task with the user's choice.</param>
        /// <remarks>The listener must be a WPF object attached to a window. Other listener types are ignored.</remarks>
        public void ListenForMessages(Func<Tuple<string, string, MessageBoxButton>, Task<MessageBoxResult>> e)
        {
            ThrowHelper.ThrowIfNull(dummy, nameof(dummy));

            if (dummy is not DependencyObject owner)
            {
                return;
            }

            var window = System.Windows.Window.GetWindow(owner);

            if (messageBoxFunc.ContainsKey(window.Name))
            {
                return;
            }

            SingleAssign<Func<Tuple<string, string, MessageBoxButton>, Task<MessageBoxResult>>> singleAssign = new();
            singleAssign.Assign(e);
            messageBoxFunc.Add(window.Name, singleAssign);
        }

        /// <summary>Registers the first custom message box handler for the listener's window name.</summary>
        /// <param name="e">Receives the custom request and returns a task with the user's choice.</param>
        /// <remarks>The listener must be a WPF object attached to a window. Other listener types are ignored.</remarks>
        public void ListenForCustomMessages(Func<CustomMessageBoxRequest, Task<CustomMessageBoxResult>> e)
        {
            ThrowHelper.ThrowIfNull(dummy, nameof(dummy));

            if (dummy is not DependencyObject owner)
            {
                return;
            }

            var window = System.Windows.Window.GetWindow(owner);

            if (messageBoxCustomFunc.ContainsKey(window.Name))
            {
                return;
            }

            SingleAssign<Func<CustomMessageBoxRequest, Task<CustomMessageBoxResult>>> singleAssign = new();
            singleAssign.Assign(e);
            messageBoxCustomFunc.Add(window.Name, singleAssign);
        }
    }

    /// <summary>Reads the owner name and rejects a missing or blank name.</summary>
    /// <param name="requester">The view or view model that supplies the owner name.</param>
    /// <returns>The owner name used to find the message box handler.</returns>
    /// <exception cref="ArgumentException">The owner name is null, empty or whitespace.</exception>
    private static string GetValidatedOwner(ICanShowMessages requester)
    {
#if NET8_0_OR_GREATER
        ThrowHelper.ThrowIfNullOrWhiteSpace(requester.Owner, "requester.Owner");
        return requester.Owner;
#else
        if (string.IsNullOrWhiteSpace(requester.Owner))
        {
            throw new ArgumentException("The message requester owner cannot be null or whitespace.", nameof(requester));
        }

        return requester.Owner;
#endif
    }
}
