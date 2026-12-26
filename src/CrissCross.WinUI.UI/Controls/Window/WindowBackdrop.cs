// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Composition.SystemBackdrops;
using WinRT.Interop;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Applies the Mica and Acrylic window materials.</summary>
public static class WindowBackdrop
{
    /// <summary>The DWM value that removes the material.</summary>
    private const int NoBackdrop = 1;

    /// <summary>The DWM value of Mica.</summary>
    private const int MicaBackdropValue = 2;

    /// <summary>The DWM value of Acrylic.</summary>
    private const int AcrylicBackdropValue = 3;

    /// <summary>The DWM value of the stronger Mica variant.</summary>
    private const int TabbedBackdropValue = 4;

    /// <summary>Checks whether this version of Windows can draw a material.</summary>
    /// <param name="backdropType">The material to check.</param>
    /// <returns><see langword="true"/> if the material is available.</returns>
    public static bool IsSupported(WindowBackdropType backdropType) => backdropType switch
    {
        WindowBackdropType.Auto or WindowBackdropType.Mica or WindowBackdropType.Tabbed => MicaController.IsSupported(),
        WindowBackdropType.Acrylic => DesktopAcrylicController.IsSupported(),
        _ => true,
    };

    /// <summary>Applies a material to a window.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <param name="backdropType">The material. <see cref="WindowBackdropType.None"/> removes the current one.</param>
    /// <returns><see langword="true"/> if the window now uses the material.</returns>
    public static bool ApplyBackdrop(Microsoft.UI.Xaml.Window? window, WindowBackdropType backdropType)
    {
        if (window is null || !IsSupported(backdropType))
        {
            return false;
        }

        window.SystemBackdrop = backdropType switch
        {
            WindowBackdropType.Auto or WindowBackdropType.Mica => new MicaBackdrop { Kind = MicaKind.Base },
            WindowBackdropType.Tabbed => new MicaBackdrop { Kind = MicaKind.BaseAlt },
            WindowBackdropType.Acrylic => new DesktopAcrylicBackdrop(),
            _ => null,
        };

        return true;
    }

    /// <summary>Applies a material to a window that is not a WinUI window.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <param name="backdropType">The material to apply.</param>
    /// <returns><see langword="true"/> if Windows accepted the material.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ApplyBackdrop(nint windowHandle, WindowBackdropType backdropType) =>
        NativeMethods.SetBackdrop(windowHandle, GetNativeValue(backdropType));

    /// <summary>Removes the material from a window.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <returns><see langword="true"/> if the window has no material.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool RemoveBackdrop(Microsoft.UI.Xaml.Window? window) => ApplyBackdrop(window, WindowBackdropType.None);

    /// <summary>Removes the material from a window that is not a WinUI window.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <returns><see langword="true"/> if Windows accepted the change.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool RemoveBackdrop(nint windowHandle) => ApplyBackdrop(windowHandle, WindowBackdropType.None);

    /// <summary>Makes the window content transparent, so that the material shows through.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <returns><see langword="true"/> if the content has a background that was cleared.</returns>
    public static bool RemoveBackground(Microsoft.UI.Xaml.Window? window)
    {
        switch (window?.Content)
        {
            case Microsoft.UI.Xaml.Controls.Panel panel:
            {
                panel.Background = null;
                return true;
            }

            case Microsoft.UI.Xaml.Controls.Control control:
            {
                control.Background = null;
                return true;
            }

            default:
            {
                return false;
            }
        }
    }

    /// <summary>Extends the content into the title bar, so that the material shows behind it.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <returns><see langword="true"/> if the title bar background was removed.</returns>
    public static bool RemoveTitlebarBackground(Microsoft.UI.Xaml.Window? window)
    {
        if (window is null)
        {
            return false;
        }

        window.ExtendsContentIntoTitleBar = true;
        return true;
    }

    /// <summary>Sets the shape of the window corners.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <param name="cornerPreference">The corner shape.</param>
    /// <returns><see langword="true"/> if Windows accepted the shape. Windows 10 always draws square corners.</returns>
    public static bool ApplyCornerPreference(Microsoft.UI.Xaml.Window? window, WindowCornerPreference cornerPreference) =>
        window is not null && NativeMethods.SetCornerPreference(WindowNative.GetWindowHandle(window), (int)cornerPreference);

    /// <summary>Finds the DWM value of a material.</summary>
    /// <param name="backdropType">The material.</param>
    /// <returns>The value of the system backdrop attribute.</returns>
    internal static int GetNativeValue(WindowBackdropType backdropType) => backdropType switch
    {
        WindowBackdropType.Auto => 0,
        WindowBackdropType.Mica => MicaBackdropValue,
        WindowBackdropType.Acrylic => AcrylicBackdropValue,
        WindowBackdropType.Tabbed => TabbedBackdropValue,
        _ => NoBackdrop,
    };
}
