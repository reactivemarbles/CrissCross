// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Creates handlers for elements that leave their window.</summary>
internal static class UnloadedEvents
{
    /// <summary>Creates a handler for Unloaded that ignores an element that is already back in a window.</summary>
    /// <typeparam name="T">The type of the element.</typeparam>
    /// <param name="action">The clean-up, which receives the element.</param>
    /// <returns>The handler.</returns>
    /// <remarks>
    /// When an element moves to another place, WinUI can raise Unloaded for the old place after Loaded for the new one.
    /// Clean-up at that time would stop an element that is in use.
    /// </remarks>
    internal static RoutedEventHandler Create<T>(Action<T> action)
        where T : FrameworkElement =>
        (sender, _) =>
        {
            var element = (T)sender;
            if (element.IsLoaded)
            {
                return;
            }

            action(element);
        };
}
