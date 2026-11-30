// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Updates the app theme and the watched windows' backgrounds when Windows settings change.</summary>
/// <remarks>The app theme and accent colors are shared. Each window can request a different backdrop.</remarks>
/// <example>
/// <code lang="csharp">
/// SystemThemeWatcher.Watch(this as System.Windows.Window);
/// SystemThemeWatcher.UnWatch(this as System.Windows.Window);
/// </code>
/// <code lang="csharp">
/// SystemThemeWatcher.Watch(
///     _serviceProvider.GetRequiredService&lt;MainWindow&gt;()
/// );
/// </code>
/// </example>
public static class SystemThemeWatcher
{
    /// <summary>The error reported when a native window handle is unavailable.</summary>
    private const string WindowHandleUnavailableMessage = "Could not get window handle.";

    /// <summary>The windows registered for native settings-change messages.</summary>
    private static readonly ICollection<ObservedWindow> _observedWindows = [];

    /// <summary>Watches for Windows theme changes using the Mica backdrop and Windows accent colors.</summary>
    /// <param name="window">The window to watch, or <see langword="null"/> to do nothing.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Watch(Window? window) => Watch(window, WindowBackdropType.Mica, true, false);

    /// <summary>Watches for Windows theme changes and refreshes the app's accent colors.</summary>
    /// <param name="window">The window to watch, or <see langword="null"/> to do nothing.</param>
    /// <param name="backdrop">The background effect to use for this window.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Watch(Window? window, WindowBackdropType backdrop) => Watch(window, backdrop, true, false);

    /// <summary>Watches for Windows theme changes with optional accent color updates.</summary>
    /// <param name="window">The window to watch, or <see langword="null"/> to do nothing.</param>
    /// <param name="backdrop">The background effect to use for this window.</param>
    /// <param name="updateAccents"><c>true</c> to refresh the app's accent colors; otherwise, <c>false</c>.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Watch(Window? window, WindowBackdropType backdrop, bool updateAccents) =>
        Watch(window, backdrop, updateAccents, false);

    /// <summary>Watches a window for Windows theme changes once the window has loaded.</summary>
    /// <param name="window">The window to watch, or <see langword="null"/> to do nothing.</param>
    /// <param name="backdrop">The background effect to use for this window.</param>
    /// <param name="updateAccents"><c>true</c> to refresh the app's accent colors; otherwise, <c>false</c>.</param>
    /// <param name="forceBackgroundReplace">The requested replacement setting. The theme watcher records it but does not use it to apply the backdrop.</param>
    public static void Watch(
        Window? window,
        WindowBackdropType backdrop,
        bool updateAccents,
        bool forceBackgroundReplace)
    {
        if (window is null)
        {
            return;
        }

        if (window.IsLoaded)
        {
            ObserveLoadedWindow(window, backdrop, updateAccents, forceBackgroundReplace);
        }
        else
        {
            ObserveWindowWhenLoaded(window, backdrop, updateAccents, forceBackgroundReplace);
        }

        if (_observedWindows.Count != 0 || ApplicationThemeManager.GetAppTheme() != ApplicationTheme.Unknown)
        {
            return;
        }

#if DEBUG
        System.Diagnostics.Debug.WriteLine(
            $"INFO | {typeof(SystemThemeWatcher)} changed the app theme on initialization.",
            nameof(SystemThemeWatcher));
#endif
        ApplicationThemeManager.ApplySystemTheme(updateAccents);
    }

    /// <summary>Stops watching the window and removes its system message callback.</summary>
    /// <param name="window">The window to stop watching, or <see langword="null"/> to do nothing.</param>
    /// <exception cref="InvalidOperationException">The window is not loaded or has no native handle.</exception>
    public static void UnWatch(Window? window)
    {
        if (window is null)
        {
            return;
        }

        if (!window.IsLoaded)
        {
            throw new InvalidOperationException("You cannot unwatch a window that is not yet loaded.");
        }

        var windowHandle = new WindowInteropHelper(window).Handle;
        if (windowHandle == IntPtr.Zero)
        {
            throw new InvalidOperationException(WindowHandleUnavailableMessage);
        }

        ObservedWindow? observedWindow = null;
        foreach (var candidate in _observedWindows)
        {
            if (candidate.Handle != windowHandle)
            {
                continue;
            }

            observedWindow = candidate;
            break;
        }

        if (observedWindow is null)
        {
            return;
        }

        observedWindow.RemoveHook(WndProc);

        _ = _observedWindows.Remove(observedWindow);
    }

    /// <summary>Registers the native handle of a window that has loaded.</summary>
    /// <param name="window">The loaded window to watch.</param>
    /// <param name="backdrop">The background effect to use for this window.</param>
    /// <param name="updateAccents">Whether to refresh the app's accent colors on a theme change.</param>
    /// <param name="forceBackgroundReplace">The replacement preference to record with the window.</param>
    /// <exception cref="InvalidOperationException">The loaded window has no native handle.</exception>
    private static void ObserveLoadedWindow(
        Window window,
        WindowBackdropType backdrop,
        bool updateAccents,
        bool forceBackgroundReplace)
    {
        var windowHandle = new WindowInteropHelper(window).Handle;
        if (windowHandle == IntPtr.Zero)
        {
            throw new InvalidOperationException(WindowHandleUnavailableMessage);
        }

        ObserveLoadedHandle(new(windowHandle, backdrop, forceBackgroundReplace, updateAccents));
    }

    /// <summary>Waits for the window's load event before registering its native handle.</summary>
    /// <param name="window">The window that has not loaded.</param>
    /// <param name="backdrop">The background effect to use for this window.</param>
    /// <param name="updateAccents">Whether to refresh the app's accent colors on a theme change.</param>
    /// <param name="forceBackgroundReplace">The replacement preference to record with the window.</param>
    private static void ObserveWindowWhenLoaded(
        Window window,
        WindowBackdropType backdrop,
        bool updateAccents,
        bool forceBackgroundReplace) =>
        window.Loaded += (_, _) =>
        {
            var windowHandle = new WindowInteropHelper(window).Handle;
            if (windowHandle == IntPtr.Zero)
            {
                throw new InvalidOperationException(WindowHandleUnavailableMessage);
            }

            ObserveLoadedHandle(new(windowHandle, backdrop, forceBackgroundReplace, updateAccents));
        };

    /// <summary>Attaches a settings-change callback and applies the known app theme to the window.</summary>
    /// <param name="observedWindow">The window source, backdrop and accent settings to register.</param>
    private static void ObserveLoadedHandle(ObservedWindow observedWindow)
    {
        if (observedWindow.HasHook)
        {
            return;
        }

#if DEBUG
        System.Diagnostics.Debug.WriteLine(
            $"INFO | {observedWindow.Handle} ({observedWindow.RootVisual?.Title}) registered as watched window.",
            nameof(SystemThemeWatcher));
#endif
        observedWindow.AddHook(WndProc);
        _observedWindows.Add(observedWindow);

        var currentApplicationTheme = ApplicationThemeManager.GetAppTheme();
        if (observedWindow.RootVisual is null || currentApplicationTheme == ApplicationTheme.Unknown)
        {
            return;
        }

        WindowBackgroundManager.UpdateBackground(
            observedWindow.RootVisual,
            currentApplicationTheme,
            observedWindow.Backdrop);
    }

    /// <summary>Refreshes the registered window when Windows reports a settings change.</summary>
    /// <param name="windowHandle">The native handle of the window that received the message.</param>
    /// <param name="msg">The Windows message identifier.</param>
    /// <param name="wordParameter">The first native message argument. The callback ignores it.</param>
    /// <param name="longParameter">The second native message argument. The callback ignores it.</param>
    /// <param name="handled">The message's handled flag. The callback leaves it unchanged.</param>
    /// <returns>A zero native result.</returns>
    private static IntPtr WndProc(
        IntPtr windowHandle,
        int msg,
        IntPtr wordParameter,
        IntPtr longParameter,
        ref bool handled)
    {
        _ = wordParameter;
        _ = longParameter;

        if (msg == (int)User32.WM.WININICHANGE)
        {
            UpdateObservedWindow(windowHandle);
        }

        return IntPtr.Zero;
    }

    /// <summary>Applies the Windows theme to the app and updates the registered window's backdrop.</summary>
    /// <param name="windowHandle">The native handle to match. Invalid or unregistered handles are ignored.</param>
    private static void UpdateObservedWindow(nint windowHandle)
    {
        if (!UnsafeNativeMethods.IsValidWindow(windowHandle))
        {
            return;
        }

        ObservedWindow? observedWindow = null;
        foreach (var candidate in _observedWindows)
        {
            if (candidate.Handle != windowHandle)
            {
                continue;
            }

            observedWindow = candidate;
            break;
        }

        if (observedWindow is null)
        {
            return;
        }

        ApplicationThemeManager.ApplySystemTheme(observedWindow.UpdateAccents);
        var currentApplicationTheme = ApplicationThemeManager.GetAppTheme();

#if DEBUG
        System.Diagnostics.Debug.WriteLine(
            $"INFO | {observedWindow.Handle} ({observedWindow.RootVisual?.Title}) triggered "
                + $"the application theme change to {ApplicationThemeManager.GetSystemTheme()}.",
            nameof(SystemThemeWatcher));
#endif

        if (observedWindow.RootVisual is null)
        {
            return;
        }

        WindowBackgroundManager.UpdateBackground(
            observedWindow.RootVisual,
            currentApplicationTheme,
            observedWindow.Backdrop);
    }
}
