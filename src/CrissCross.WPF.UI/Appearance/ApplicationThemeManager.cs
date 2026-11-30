// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WpfWindow = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Changes the app's theme by replacing the resource dictionary that supplies its colors.</summary>
/// <example>
/// <code lang="csharp">
/// ApplicationThemeManager.Apply(
///     ApplicationTheme.Light
/// );
/// </code>
/// <code lang="csharp">
/// if (ApplicationThemeManager.GetAppTheme() == ApplicationTheme.Dark)
/// {
///     ApplicationThemeManager.Apply(
///         ApplicationTheme.Light
///     );
/// }
/// </code>
/// <code>
/// ApplicationThemeManager.Changed += (_, args) =>
/// {
///     Debug.WriteLine($"Application theme changed to {args.CurrentApplicationTheme}");
/// };
/// </code>
/// </example>
public static class ApplicationThemeManager
{
    /// <summary>The assembly name fragment used to recognize this library's resource dictionaries.</summary>
#if REACTIVE_SHIM
    internal const string LibraryNamespace = "crisscross.wpf.ui.reactive;";
#else
    internal const string LibraryNamespace = "crisscross.wpf.ui;";
#endif

    /// <summary>The base pack URI for the library's theme dictionaries.</summary>
#if REACTIVE_SHIM
    internal const string ThemesDictionaryPath =
        "pack://application:,,,/CrissCross.WPF.UI.Reactive;component/Resources/Theme/";
#else
    internal const string ThemesDictionaryPath =
        "pack://application:,,,/CrissCross.WPF.UI;component/Resources/Theme/";
#endif

    /// <summary>The path fragment used to find the active theme dictionary.</summary>
    private const string ThemeDictionaryLookup = "/resources/theme/";

    /// <summary>The WPF appearance resource namespace.</summary>
#if REACTIVE_SHIM
    private const string AppearanceResourceNamespace = "CrissCross.Reactive.WPF.UI.Appearance";
#else
    private const string AppearanceResourceNamespace = "CrissCross.WPF.UI.Appearance";
#endif

    /// <summary>The last applied or detected app theme.</summary>
    private static ApplicationTheme _cachedApplicationTheme;

    /// <summary>Occurs after the app's theme dictionary has been replaced.</summary>
    public static event EventHandler<ThemeChangedEventArgs>? Changed;

    /// <summary>Checks the cached app theme without reading the system settings.</summary>
    /// <returns><c>true</c> if the cached theme is high contrast; otherwise, <c>false</c>.</returns>
    public static bool IsHighContrast() => _cachedApplicationTheme == ApplicationTheme.HighContrast;

    /// <summary>Checks the Windows high contrast setting.</summary>
    /// <returns><c>true</c> if Windows uses high contrast; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsSystemHighContrast() => SystemThemeManager.HighContrast;

    /// <summary>Applies a theme with the Mica backdrop and refreshes the accent colors.</summary>
    /// <param name="applicationTheme">The theme to apply to the app.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(ApplicationTheme applicationTheme) =>
        Apply(applicationTheme, WindowBackdropType.Mica, true);

    /// <summary>Applies a theme with the requested backdrop and refreshes the accent colors.</summary>
    /// <param name="applicationTheme">The theme to apply to the app.</param>
    /// <param name="backgroundEffect">The backdrop for the main window after the theme changes.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(ApplicationTheme applicationTheme, WindowBackdropType backgroundEffect) =>
        Apply(applicationTheme, backgroundEffect, true);

    /// <summary>Applies the requested theme and background effect.</summary>
    /// <param name="applicationTheme">The theme to apply. Use <see cref="ApplicationTheme.Unknown"/> to leave the theme dictionary unchanged.</param>
    /// <param name="backgroundEffect">The backdrop for the main window after the theme changes.</param>
    /// <param name="updateAccent"><c>true</c> to refresh the accent colors from Windows; otherwise, <c>false</c>.</param>
    public static void Apply(ApplicationTheme applicationTheme, WindowBackdropType backgroundEffect, bool updateAccent)
    {
        if (updateAccent)
        {
            ApplicationAccentColorManager.Apply(ApplicationAccentColorManager.GetColorizationColor(), applicationTheme);
        }

        if (applicationTheme == ApplicationTheme.Unknown)
        {
            return;
        }

        var appDictionaries = new ResourceDictionaryManager(LibraryNamespace);

        var themeDictionaryName = applicationTheme switch
        {
            ApplicationTheme.Dark => "Dark",
            ApplicationTheme.HighContrast => GetSystemTheme() switch
            {
                SystemTheme.HC1 => "HC1",
                SystemTheme.HC2 => "HC2",
                SystemTheme.HCBlack => "HCBlack",
                SystemTheme.HCWhite => "HCWhite",
                _ => "HCWhite",
            },
            _ => "Light",
        };

        var isUpdated = appDictionaries.UpdateDictionary(
            ThemeDictionaryLookup,
            new($"{ThemesDictionaryPath}{themeDictionaryName}.xaml", UriKind.Absolute));

#if DEBUG
        System.Diagnostics.Debug.WriteLine(
            $"INFO | {typeof(ApplicationThemeManager)} tries to update theme to "
                + $"{themeDictionaryName} ({applicationTheme}): {isUpdated}",
            nameof(ApplicationThemeManager));
#endif
        if (!isUpdated)
        {
            return;
        }

        SystemThemeManager.UpdateSystemThemeCache();

        _cachedApplicationTheme = applicationTheme;

        Changed?.Invoke(null, new ThemeChangedEventArgs(applicationTheme, ApplicationAccentColorManager.SystemAccent));

        if (UiApplication.Current.MainWindow is not WpfWindow mainWindow)
        {
            return;
        }

        WindowBackgroundManager.UpdateBackground(mainWindow, applicationTheme, backgroundEffect);
    }

    /// <summary>Copies app resources to an element and replaces its existing library dictionaries.</summary>
    /// <param name="frameworkElement">The element that receives the resources. The method ignores <see langword="null"/>.</param>
    public static void Apply(FrameworkElement frameworkElement)
    {
        if (frameworkElement is null)
        {
            return;
        }

        List<ResourceDictionary> resourcesRemove = [];
        foreach (var dictionary in frameworkElement.Resources.MergedDictionaries)
        {
            if (dictionary.Source?.ToString().Contains(LibraryNamespace, StringComparison.OrdinalIgnoreCase) == true)
            {
                resourcesRemove.Add(dictionary);
            }
        }

        foreach (var resource in UiApplication.Current.Resources.MergedDictionaries)
        {
            System.Diagnostics.Debug.WriteLine(
                $"INFO | {typeof(ApplicationThemeManager)} Add {resource.Source}",
                AppearanceResourceNamespace);
            frameworkElement.Resources.MergedDictionaries.Add(resource);
        }

        foreach (var resource in resourcesRemove)
        {
            System.Diagnostics.Debug.WriteLine(
                $"INFO | {typeof(ApplicationThemeManager)} Remove {resource.Source}",
                AppearanceResourceNamespace);
            _ = frameworkElement.Resources.MergedDictionaries.Remove(resource);
        }

        foreach (System.Collections.DictionaryEntry resource in UiApplication.Current.Resources)
        {
            System.Diagnostics.Debug.WriteLine(
                $"INFO | {typeof(ApplicationThemeManager)} Copy Resource {resource.Key} - {resource.Value}",
                AppearanceResourceNamespace);
            frameworkElement.Resources[resource.Key] = resource.Value;
        }
    }

    /// <summary>Matches the app theme and accent colors to the current Windows settings.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplySystemTheme() => ApplySystemTheme(true);

    /// <summary>Matches the app theme to the current Windows settings.</summary>
    /// <param name="updateAccent"><c>true</c> to also use the Windows accent color; otherwise, <c>false</c>.</param>
    public static void ApplySystemTheme(bool updateAccent)
    {
        SystemThemeManager.UpdateSystemThemeCache();

        var systemTheme = GetSystemTheme();

        var themeToSet = ApplicationTheme.Light;

        if (systemTheme is SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow)
        {
            themeToSet = ApplicationTheme.Dark;
        }
        else if (systemTheme is SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCBlack or SystemTheme.HCWhite)
        {
            themeToSet = ApplicationTheme.HighContrast;
        }

        Apply(themeToSet, WindowBackdropType.Mica, updateAccent);
    }

    /// <summary>Returns the cached app theme or looks it up in the theme dictionary.</summary>
    /// <returns>The app theme, or <see cref="ApplicationTheme.Unknown"/> if the dictionary does not identify one.</returns>
    public static ApplicationTheme GetAppTheme()
    {
        if (_cachedApplicationTheme == ApplicationTheme.Unknown)
        {
            FetchApplicationTheme();
        }

        return _cachedApplicationTheme;
    }

    /// <summary>Returns the cached Windows theme. Reads the Windows settings if the cache has no theme.</summary>
    /// <returns>The Windows theme from the theme file or personalization settings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SystemTheme GetSystemTheme() => SystemThemeManager.GetCachedSystemTheme();

    /// <summary>Checks whether the app and Windows use the same kind of theme.</summary>
    /// <returns><c>true</c> if both use light, dark or high contrast; otherwise, <c>false</c>.</returns>
    public static bool IsAppMatchesSystem()
    {
        var appApplicationTheme = GetAppTheme();
        var sysTheme = GetSystemTheme();

        return appApplicationTheme switch
        {
            ApplicationTheme.Dark => sysTheme is SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow,
            ApplicationTheme.Light => sysTheme is SystemTheme.Light or SystemTheme.Flow or SystemTheme.Sunrise,
            _ => appApplicationTheme == ApplicationTheme.HighContrast && SystemThemeManager.HighContrast,
        };
    }

    /// <summary>Checks if the application and the operating system are currently working in a dark theme.</summary>
    /// <returns><c>true</c> if the app uses Dark and Windows uses Dark, Captured Motion or Glow; otherwise, <c>false</c>.</returns>
    public static bool IsMatchedDark()
    {
        var appApplicationTheme = GetAppTheme();
        var sysTheme = GetSystemTheme();

        return appApplicationTheme == ApplicationTheme.Dark
            && sysTheme is SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow;
    }

    /// <summary>Checks if the application and the operating system are currently working in a light theme.</summary>
    /// <returns><c>true</c> if the app uses Light and Windows uses Light, Flow or Sunrise; otherwise, <c>false</c>.</returns>
    public static bool IsMatchedLight()
    {
        var appApplicationTheme = GetAppTheme();
        var sysTheme = GetSystemTheme();

        return appApplicationTheme == ApplicationTheme.Light
            && sysTheme is SystemTheme.Light or SystemTheme.Flow or SystemTheme.Sunrise;
    }

    /// <summary>Updates the cached app theme if its resource dictionary URI identifies a theme.</summary>
    private static void FetchApplicationTheme()
    {
        ResourceDictionaryManager appDictionaries = new(LibraryNamespace);
        var themeDictionary = appDictionaries.GetDictionary(ThemeDictionaryLookup);

        if (themeDictionary is null)
        {
            return;
        }

        var themeUri = themeDictionary.Source.ToString().Trim().ToLower();

        if (themeUri.Contains("hc1")
            || themeUri.Contains("hc2")
            || themeUri.Contains("hcblack")
            || themeUri.Contains("hcwhite")
            || themeUri.Contains("highcontrast"))
        {
            _cachedApplicationTheme = ApplicationTheme.HighContrast;
            return;
        }

        if (themeUri.Contains("light"))
        {
            _cachedApplicationTheme = ApplicationTheme.Light;
            return;
        }

        if (!themeUri.Contains("dark"))
        {
            return;
        }

        _cachedApplicationTheme = ApplicationTheme.Dark;
    }
}
