// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Win32;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Appearance;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Reads the Windows theme and caches the result for later calls.</summary>
/// <example>
/// <code lang="csharp">
/// var currentWindowTheme = SystemThemeManager.GetCachedSystemTheme();
/// </code>
/// <code lang="csharp">
/// SystemThemeManager.UpdateSystemThemeCache();
/// var currentWindowTheme = SystemThemeManager.GetCachedSystemTheme();
/// </code>
/// </example>
public static class SystemThemeManager
{
    /// <summary>Maps Windows theme file names to system themes.</summary>
    private static readonly (string ThemeFile, SystemTheme Theme)[] _themeFileMappings =
    [
        ("basic.theme", SystemTheme.Light),
        ("aero.theme", SystemTheme.Light),
        ("dark.theme", SystemTheme.Dark),
        ("hcblack.theme", SystemTheme.HCBlack),
        ("hcwhite.theme", SystemTheme.HCWhite),
        ("hc1.theme", SystemTheme.HC1),
        ("hc2.theme", SystemTheme.HC2),
        ("themea.theme", SystemTheme.Glow),
        ("themeb.theme", SystemTheme.CapturedMotion),
        ("themec.theme", SystemTheme.Sunrise),
        ("themed.theme", SystemTheme.Flow),];

    /// <summary>The most recent Windows theme detected from the registry.</summary>
    private static SystemTheme _cachedTheme;

    /// <summary>Gets the Windows glass color.</summary>
#if CRISSCROSS_WINUI
    public static Color GlassColor => ApplicationAccentColorManager.GetColorizationColor();
#else
    public static Color GlassColor => SystemParameters.WindowGlassColor;
#endif

    /// <summary>Gets a value indicating whether the system is currently using the high contrast theme.</summary>
#if CRISSCROSS_WINUI
    public static bool HighContrast => new Windows.UI.ViewManagement.AccessibilitySettings().HighContrast;
#else
    public static bool HighContrast => SystemParameters.HighContrast;
#endif

    /// <summary>Returns the cached Windows theme, reading the registry if the cache has no theme.</summary>
    /// <returns>The detected Windows theme.</returns>
    public static SystemTheme GetCachedSystemTheme()
    {
        if (_cachedTheme != SystemTheme.Unknown)
        {
            return _cachedTheme;
        }

        UpdateSystemThemeCache();

        return _cachedTheme;
    }

    /// <summary>Reads the Windows theme from the registry again and replaces the cached theme.</summary>
    public static void UpdateSystemThemeCache() => _cachedTheme = GetCurrentSystemTheme();

    /// <summary>Looks up the Windows theme file. Falls back to personalization settings if the file does not identify a theme.</summary>
    /// <returns>The mapped theme, or light or dark from the personalization settings.</returns>
    private static SystemTheme GetCurrentSystemTheme()
    {
        var currentTheme =
            (
                Registry.GetValue(
                    "HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Themes",
                    "CurrentTheme",
                    "aero.theme") as string) ?? string.Empty;

        if (!string.IsNullOrEmpty(currentTheme))
        {
            var mappedTheme = GetThemeFromPath(currentTheme);
            if (mappedTheme != SystemTheme.Unknown)
            {
                return mappedTheme;
            }
        }

        return GetThemeFromPersonalization();
    }

    /// <summary>Gets a system theme from a Windows theme path.</summary>
    /// <param name="currentTheme">The current theme path.</param>
    /// <returns>The mapped system theme, or <see cref="SystemTheme.Unknown"/>.</returns>
    private static SystemTheme GetThemeFromPath(string currentTheme)
    {
        var normalizedTheme = currentTheme.ToLower().Trim();
        var mapping = System.Array.Find(_themeFileMappings, item => normalizedTheme.Contains(item.ThemeFile));
        return mapping.Theme;
    }

    /// <summary>Reads the Windows app color setting before falling back to the system color setting.</summary>
    /// <returns>Dark if the chosen setting is zero. Otherwise, light.</returns>
    private static SystemTheme GetThemeFromPersonalization()
    {
        var rawAppsUseLightTheme = Registry.GetValue(
            "HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize",
            "AppsUseLightTheme",
            1);

        if (rawAppsUseLightTheme is 0 or 1)
        {
            return rawAppsUseLightTheme is 0 ? SystemTheme.Dark : SystemTheme.Light;
        }

        var rawSystemUsesLightTheme =
            Registry.GetValue(
                "HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize",
                "SystemUsesLightTheme",
                1) ?? 1;

        return rawSystemUsesLightTheme is 0 ? SystemTheme.Dark : SystemTheme.Light;
    }
}
