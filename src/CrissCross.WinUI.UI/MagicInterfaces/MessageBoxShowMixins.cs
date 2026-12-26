// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Routes message box and busy requests from views and view models to their registered handlers.</summary>
public static class MessageBoxShowMixins
{
    /// <summary>The error for a request whose owner has no listener.</summary>
    private const string NoListenerMessage = "No listener found for message box.";

    /// <summary>The standard message box handlers of the open windows.</summary>
    private static readonly HandlerList<Func<Tuple<string, string, MessageBoxButton>, Task<MessageBoxResult>>> _standardHandlers = new();

    /// <summary>The custom message box handlers of the open windows.</summary>
    private static readonly HandlerList<Func<CustomMessageBoxRequest, Task<CustomMessageBoxResult>>> _customHandlers = new();

    /// <summary>The handlers for changes to busy state. The window that registered first is used until it closes.</summary>
    private static readonly HandlerList<Action<string, bool, string>> _busyHandlers = new();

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

            var handler = _standardHandlers.Find(owner, HandlerHosts.HasName)
                ?? throw new InvalidOperationException(NoListenerMessage);

            return handler(new(bbcode, title, messageBoxButton));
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

            var handler = _customHandlers.Find(owner, HandlerHosts.HasName)
                ?? throw new InvalidOperationException(NoListenerMessage);

            return handler(request);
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
            ArgumentExceptionHelper.ThrowIfNull(requester);

            _busyHandlers.Current?.Invoke(call, busy, message);
        }
    }

    /// <summary>Registers handlers for display and busy requests.</summary>
    /// <param name="dummy">The listener that hosts or forwards the requests.</param>
    extension(IListenForMessages dummy)
    {
        /// <summary>Registers a handler for busy state changes. The first registered window receives them until it closes.</summary>
        /// <param name="e">Receives the operation name, busy flag and status message.</param>
        public void ListenForBusy(Action<string, bool, string> e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Register(_busyHandlers, dummy, e);
        }

        /// <summary>Registers the standard message box handler of the listener's window.</summary>
        /// <param name="e">Receives the message, title and buttons and returns a task with the user's choice.</param>
        /// <remarks>The listener must be a window or an element in one. Other listeners are ignored. The handler is released when the window closes.</remarks>
        public void ListenForMessages(Func<Tuple<string, string, MessageBoxButton>, Task<MessageBoxResult>> e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Register(_standardHandlers, dummy, e);
        }

        /// <summary>Registers the custom message box handler of the listener's window.</summary>
        /// <param name="e">Receives the custom request and returns a task with the user's choice.</param>
        /// <remarks>The listener must be a window or an element in one. Other listeners are ignored. The handler is released when the window closes.</remarks>
        public void ListenForCustomMessages(Func<CustomMessageBoxRequest, Task<CustomMessageBoxResult>> e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Register(_customHandlers, dummy, e);
        }
    }

    /// <summary>Registers a message box handler for the window of a listener.</summary>
    /// <typeparam name="T">The type of the handler.</typeparam>
    /// <param name="handlers">The registered handlers.</param>
    /// <param name="listener">The listener. It is ignored when no window shows it.</param>
    /// <param name="handler">The handler.</param>
    private static void Register<T>(HandlerList<T> handlers, IListenForMessages listener, T handler)
        where T : class
    {
        if (HandlerHosts.GetWindow(listener) is null)
        {
            return;
        }

        HandlerHosts.Register(handlers, listener, handler);
    }

    /// <summary>Reads the owner name and rejects a missing or blank name.</summary>
    /// <param name="requester">The view or view model that supplies the owner name.</param>
    /// <returns>The owner name used to find the message box handler.</returns>
    /// <exception cref="ArgumentException">The owner name is null, empty or whitespace.</exception>
    private static string GetValidatedOwner(ICanShowMessages requester)
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(requester.Owner);
        return requester.Owner;
    }
}
