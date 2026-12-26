// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Finds the windows behind message listeners and app bar hosts.</summary>
internal static class HandlerHosts
{
    /// <summary>Gets the window that a host belongs to.</summary>
    /// <param name="host">A window, or an element in one.</param>
    /// <returns>The window, or null when the host is neither.</returns>
    internal static Window? GetWindow(object host) => host switch
    {
        Window window => window,
        UIElement element => WindowLocator.GetWindow(element),
        _ => null,
    };

    /// <summary>Registers a handler until the window of its host closes.</summary>
    /// <typeparam name="T">The type of the handler.</typeparam>
    /// <param name="handlers">The registered handlers.</param>
    /// <param name="host">The host. Without a window, the handler stays registered.</param>
    /// <param name="handler">The handler.</param>
    internal static void Register<T>(HandlerList<T> handlers, object host, T handler)
        where T : class
    {
        var window = GetWindow(host);

        // A window without a name is found by the name of the listener in it.
        var key = window is ICanShowMessages ? window : host;
        if (!handlers.Set(key, handler))
        {
            return;
        }

        var frame = window?.AppWindow ?? (host is UIElement element ? WindowLocator.GetAppWindow(element) : null);
        if (frame is not null)
        {
            // A handler of Closed can still keep the window open.
            frame.Destroying += (_, _) => handlers.Remove(key);
        }
    }

    /// <summary>Checks whether a window, or the listener in it, has the name in a message request.</summary>
    /// <param name="host">The window or the listener.</param>
    /// <param name="name">The requested name.</param>
    /// <returns>True if it has this name.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool HasName(object host, string name) =>
        string.Equals(GetName(host), name, StringComparison.Ordinal);

    /// <summary>Gets the name of a window or listener.</summary>
    /// <param name="host">The window or the listener.</param>
    /// <returns>The name, or null when it has none.</returns>
    private static string? GetName(object host) => host switch
    {
        ICanShowMessages window => window.Owner,
        IListenForMessages listener => listener.Name,
        _ => null,
    };
}
