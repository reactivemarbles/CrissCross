// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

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
    public static void UpdateSystemThemeCache() => _cachedSystemTheme = OperatingSystem.IsWindows()
        ? FromWindowsSetting(ReadWindowsSetting())
        : FromGtkTheme(OperatingSystem.IsLinux() ? Environment.GetEnvironmentVariable("GTK_THEME") : null);

    /// <summary>Gets a value indicating whether the system is using high contrast.</summary>
    /// <returns><see langword="true"/> if the stored system theme is a high contrast theme; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsHighContrast() => IsHighContrast(GetSystemTheme());

    /// <summary>Gets a value indicating whether the system is using a dark theme.</summary>
    /// <returns><see langword="true"/> if the stored system theme is Dark, CapturedMotion or Glow; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsDark() => IsDark(GetSystemTheme());

    /// <summary>Gets a value indicating whether the system is using a light theme.</summary>
    /// <returns><see langword="true"/> if the stored system theme is Light, Flow or Sunrise; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsLight() => IsLight(GetSystemTheme());

    /// <summary>Determines whether a theme uses high contrast.</summary>
    /// <param name="theme">The theme.</param>
    /// <returns>Whether it does.</returns>
    internal static bool IsHighContrast(SystemTheme theme) => theme is SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCBlack or SystemTheme.HCWhite;

    /// <summary>Determines whether a theme is dark.</summary>
    /// <param name="theme">The theme.</param>
    /// <returns>Whether it is.</returns>
    internal static bool IsDark(SystemTheme theme) => theme is SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow;

    /// <summary>Determines whether a theme is light.</summary>
    /// <param name="theme">The theme.</param>
    /// <returns>Whether it is.</returns>
    internal static bool IsLight(SystemTheme theme) => theme is SystemTheme.Light or SystemTheme.Flow or SystemTheme.Sunrise;

    /// <summary>Gets the theme for the Windows setting that turns light apps on.</summary>
    /// <param name="useLightApps">The value of the setting, or <see langword="null"/> when it is missing.</param>
    /// <returns>The dark theme when light apps are off; otherwise, the light theme.</returns>
    internal static SystemTheme FromWindowsSetting(object? useLightApps) => useLightApps is 0 ? SystemTheme.Dark : SystemTheme.Light;

    /// <summary>Gets the theme for the name of a GTK theme.</summary>
    /// <param name="name">The name, or <see langword="null"/> when there is none.</param>
    /// <returns>The dark theme when the name contains "dark" in any letter case; otherwise, the light theme.</returns>
    internal static SystemTheme FromGtkTheme(string? name) =>
        name?.Contains("dark", StringComparison.OrdinalIgnoreCase) == true ? SystemTheme.Dark : SystemTheme.Light;

    /// <summary>Reads the app theme setting of the current Windows user.</summary>
    /// <returns>The value, or <see langword="null"/> when it is missing or cannot be read.</returns>
    [SupportedOSPlatform("windows")]
    [ExcludeFromCodeCoverage(Justification = "Reads the registry, which exists only on Windows and holds the settings of the person running the tests.")]
    private static object? ReadWindowsSetting()
    {
        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme");
        }
        catch (Exception error) when (error is UnauthorizedAccessException or System.Security.SecurityException)
        {
            return null;
        }
    }
}
