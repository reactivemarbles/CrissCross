// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Finds the window that shows an element.</summary>
internal static class WindowLocator
{
    /// <summary>Finds the window that shows an element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The window, or <see langword="null"/> when no window registered with <see cref="UiApplication"/> shows the element.</returns>
    internal static Microsoft.UI.Xaml.Window? GetWindow(UIElement element)
    {
        if (element.XamlRoot is not { } root)
        {
            return null;
        }

        var windows = UiApplication.Current.Windows;
        for (var index = 0; index < windows.Count; index++)
        {
            if (windows[index].Content?.XamlRoot is { } candidate && Equals(candidate, root))
            {
                return windows[index];
            }
        }

        return null;
    }

    /// <summary>Finds the top-level frame around an element. The window does not need to be registered.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The frame, or <see langword="null"/> when the element is not in a window.</returns>
    internal static AppWindow? GetAppWindow(UIElement element) =>
        element.XamlRoot?.ContentIslandEnvironment is { } environment
            ? AppWindow.GetFromWindowId(environment.AppWindowId)
            : null;

    /// <summary>Checks whether a frame fills the screen's usable area.</summary>
    /// <param name="window">The frame.</param>
    /// <returns><see langword="true"/> if the window is maximized.</returns>
    internal static bool IsMaximized(AppWindow? window) =>
        window?.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Maximized };
}
