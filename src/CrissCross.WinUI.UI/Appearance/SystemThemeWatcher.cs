// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>Keeps the application theme the same as the Windows theme while a window is open.</summary>
public static class SystemThemeWatcher
{
    /// <summary>The watched windows.</summary>
    private static readonly List<ObservedWindow> _observedWindows = [];

    /// <summary>Follows the Windows theme with the Mica material and the Windows accent color.</summary>
    /// <param name="window">The window that ends the watch when it closes. A null window is ignored.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Watch(Window? window) => Watch(window, WindowBackdropType.Mica, true);

    /// <summary>Follows the Windows theme and accent color.</summary>
    /// <param name="window">The window that ends the watch when it closes. A null window is ignored.</param>
    /// <param name="backdrop">The material to apply after a change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Watch(Window? window, WindowBackdropType backdrop) => Watch(window, backdrop, true);

    /// <summary>Follows the Windows theme.</summary>
    /// <param name="window">The window that ends the watch when it closes. A null window is ignored.</param>
    /// <param name="backdrop">The material to apply after a change.</param>
    /// <param name="updateAccents">Whether to follow the Windows accent color.</param>
    public static void Watch(Window? window, WindowBackdropType backdrop, bool updateAccents)
    {
        if (window is null || Find(window) is not null)
        {
            return;
        }

        UiApplication.Current.RegisterWindow(window);
        ObservedWindow observed = new(window, backdrop, updateAccents, Update);
        _observedWindows.Add(observed);

        // A handler of Closed can still keep the window open.
        window.AppWindow.Destroying += (_, _) => UnWatch(window);
        if (ApplicationThemeManager.GetAppTheme() == ApplicationTheme.Unknown)
        {
            Update(observed);
            return;
        }

        WindowBackgroundManager.UpdateBackground(window, ApplicationThemeManager.GetAppTheme(), backdrop);
    }

    /// <summary>Stops following the Windows theme for a window.</summary>
    /// <param name="window">The window. A window that is not watched is ignored.</param>
    public static void UnWatch(Window? window)
    {
        if (window is null || Find(window) is not { } observed)
        {
            return;
        }

        observed.Dispose();
        _ = _observedWindows.Remove(observed);
    }

    /// <summary>Applies the Windows theme to the application and to a watched window.</summary>
    /// <param name="observed">The watched window.</param>
    private static void Update(ObservedWindow observed)
    {
        ApplicationThemeManager.ApplySystemTheme(observed.UpdateAccents);
        WindowBackgroundManager.UpdateBackground(observed.Window, ApplicationThemeManager.GetAppTheme(), observed.Backdrop);
    }

    /// <summary>Finds the watch of a window.</summary>
    /// <param name="window">The window to find.</param>
    /// <returns>The watch, or null if the window is not watched.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ObservedWindow? Find(Window window) =>
        _observedWindows.Find(observed => ReferenceEquals(observed.Window, window));
}
