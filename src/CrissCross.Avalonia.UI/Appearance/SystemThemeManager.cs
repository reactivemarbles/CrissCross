// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Appearance;
#else
namespace CrissCross.Avalonia.UI.Appearance;
#endif

/// <summary>Detects the theme that the operating system uses and stores the result for later calls.</summary>
public static class SystemThemeManager
{
    /// <summary>The last detected system theme, or Unknown before the first detection.</summary>
    private static SystemTheme _cachedSystemTheme;

    /// <summary>Gets the current system theme.</summary>
    /// <returns>
    /// The stored <see cref="SystemTheme"/>, detected on the first call. Call <see cref="UpdateSystemThemeCache"/> to detect it again.
    /// Windows reads the user's app theme setting. Linux returns dark when the <c>GTK_THEME</c> environment variable contains "dark".
    /// macOS, other systems and failed reads give the light theme.
    /// </returns>
    public static SystemTheme GetSystemTheme()
    {
        if (_cachedSystemTheme == SystemTheme.Unknown)
        {
            UpdateSystemThemeCache();
        }

        return _cachedSystemTheme;
    }

    /// <summary>Detects the system theme again and replaces the stored value.</summary>
    public static void UpdateSystemThemeCache() => _cachedSystemTheme = DetectSystemTheme();

    /// <summary>Gets a value indicating whether the system is using high contrast.</summary>
    /// <returns><see langword="true"/> if the stored system theme is a high contrast theme; otherwise, <see langword="false"/>.</returns>
    public static bool IsHighContrast()
    {
        var theme = GetSystemTheme();
        return theme is SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCBlack or SystemTheme.HCWhite;
    }

    /// <summary>Gets a value indicating whether the system is using a dark theme.</summary>
    /// <returns><see langword="true"/> if the stored system theme is Dark, CapturedMotion or Glow; otherwise, <see langword="false"/>.</returns>
    public static bool IsDark()
    {
        var theme = GetSystemTheme();
        return theme is SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow;
    }

    /// <summary>Gets a value indicating whether the system is using a light theme.</summary>
    /// <returns><see langword="true"/> if the stored system theme is Light, Flow or Sunrise; otherwise, <see langword="false"/>.</returns>
    public static bool IsLight()
    {
        var theme = GetSystemTheme();
        return theme is SystemTheme.Light or SystemTheme.Flow or SystemTheme.Sunrise;
    }

    /// <summary>Detects the system theme using the method for the current operating system.</summary>
    /// <returns>The detected theme. macOS and unrecognised systems give the light theme.</returns>
    private static SystemTheme DetectSystemTheme()
    {
        // Cross-platform detection
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return DetectWindowsTheme();
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return SystemTheme.Light;
        }

        return RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? DetectLinuxTheme() : SystemTheme.Light;
    }

    /// <summary>Reads the app theme setting of the current Windows user from the registry.</summary>
    /// <returns>The dark theme if the setting turns light apps off; otherwise, the light theme, also when the setting is missing or cannot be read.</returns>
    private static SystemTheme DetectWindowsTheme()
    {
        if (!OperatingSystem.IsWindows())
        {
            return SystemTheme.Light;
        }

        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            if (key?.GetValue("AppsUseLightTheme") is int useLightTheme)
            {
                return useLightTheme == 0 ? SystemTheme.Dark : SystemTheme.Light;
            }
        }
        catch (UnauthorizedAccessException)
        {
            return SystemTheme.Light;
        }
        catch (System.Security.SecurityException)
        {
            return SystemTheme.Light;
        }

        return SystemTheme.Light;
    }

    /// <summary>Guesses the Linux theme from the <c>GTK_THEME</c> environment variable.</summary>
    /// <returns>The dark theme if the variable contains "dark" in any letter case; otherwise, the light theme.</returns>
    private static SystemTheme DetectLinuxTheme()
    {
        // On Linux, theme detection varies by desktop environment
        // For now, default to Light
        var gtkTheme = Environment.GetEnvironmentVariable("GTK_THEME");
        return !string.IsNullOrEmpty(gtkTheme) && gtkTheme.Contains("dark", StringComparison.OrdinalIgnoreCase)
            ? SystemTheme.Dark
            : SystemTheme.Light;
    }
}
