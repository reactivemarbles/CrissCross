// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Applies the current dark theme to a native context menu window.</summary>
internal static class ContextMenuExtensions
{
    /// <summary>Adds theme support to WPF context menus.</summary>
    /// <param name="contextMenu">The menu to theme when it opens.</param>
    extension(ContextMenu contextMenu)
    {
        /// <summary>Registers a handler that tries to apply native dark mode each time the menu opens.</summary>
        internal void ApplyMica() => contextMenu.Opened += ContextMenuOnOpened;
    }

    /// <summary>Applies dark mode when the application uses a dark theme and the menu has a native window.</summary>
    /// <param name="sender">The context menu that opened.</param>
    /// <param name="e">The routed event arguments. This handler does not use them.</param>
    private static void ContextMenuOnOpened(object sender, RoutedEventArgs e)
    {
        if (sender is not ContextMenu contextMenu)
        {
            return;
        }

        if (PresentationSource.FromVisual(contextMenu) is not HwndSource source)
        {
            return;
        }

        if (ApplicationThemeManager.GetAppTheme() != ApplicationTheme.Dark)
        {
            return;
        }

        _ = UnsafeNativeMethods.ApplyWindowDarkMode(source.Handle);
    }
}
