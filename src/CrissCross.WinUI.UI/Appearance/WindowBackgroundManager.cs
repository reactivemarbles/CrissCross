// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WinRT.Interop;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>Matches the frame and the material of a window to the application theme.</summary>
public static class WindowBackgroundManager
{
    /// <summary>Gives a window a dark frame.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplyDarkThemeToWindow(Window? window) => SetDarkMode(window, true);

    /// <summary>Gives a window a light frame.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveDarkThemeFromWindow(Window? window) => SetDarkMode(window, false);

    /// <summary>Applies the frame of a theme and a material to a window.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <param name="applicationTheme">The theme of the frame.</param>
    /// <param name="backdrop">The material. High contrast themes never use one.</param>
    public static void UpdateBackground(Window? window, ApplicationTheme applicationTheme, WindowBackdropType backdrop)
    {
        if (window is null)
        {
            return;
        }

        SetDarkMode(window, applicationTheme == ApplicationTheme.Dark);
        _ = WindowBackdrop.ApplyBackdrop(
            window,
            applicationTheme == ApplicationTheme.HighContrast ? WindowBackdropType.None : backdrop);
    }

    /// <summary>Selects a dark or a light frame.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <param name="isDark">Whether the frame is dark.</param>
    private static void SetDarkMode(Window? window, bool isDark)
    {
        if (window is null)
        {
            return;
        }

        _ = NativeMethods.SetDarkMode(WindowNative.GetWindowHandle(window), isDark);
    }
}
