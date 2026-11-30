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

/// <summary>Allows to manage the application theme by swapping resource dictionaries containing dynamic resources with
/// color information.</summary>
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
/// ApplicationThemeManager.Changed += (theme, accent) =>
/// {
///     Debug.WriteLine($"Application theme changed to {theme.ToString()}");
/// };
/// </code>
/// </example>
public static class ApplicationThemeManager
{
    /// <summary>Provides the LibraryNamespace member.</summary>
#if REACTIVE_SHIM
    internal const string LibraryNamespace = "crisscross.wpf.ui.reactive;";
#else
    internal const string LibraryNamespace = "crisscross.wpf.ui;";
#endif

    /// <summary>Provides the ThemesDictionaryPath member.</summary>
#if REACTIVE_SHIM
    internal const string ThemesDictionaryPath =
        "pack://application:,,,/CrissCross.WPF.UI.Reactive;component/Resources/Theme/";
#else
    internal const string ThemesDictionaryPath =
        "pack://application:,,,/CrissCross.WPF.UI;component/Resources/Theme/";
#endif

    /// <summary>Provides the ThemeDictionaryLookup member.</summary>
    private const string ThemeDictionaryLookup = "/resources/theme/";

    /// <summary>The WPF appearance resource namespace.</summary>
#if REACTIVE_SHIM
    private const string AppearanceResourceNamespace = "CrissCross.Reactive.WPF.UI.Appearance";
#else
    private const string AppearanceResourceNamespace = "CrissCross.WPF.UI.Appearance";
#endif

    /// <summary>Stores the _cachedApplicationTheme value.</summary>
    private static ApplicationTheme _cachedApplicationTheme;

    /// <summary>Event triggered when the application's theme is changed.</summary>
    public static event EventHandler<ThemeChangedEventArgs>? Changed;

    /// <summary>Gets the IsHighContrast value.</summary>
    /// <returns><see langword="true"/> if application uses high contrast theme.</returns>
    public static bool IsHighContrast() => _cachedApplicationTheme == ApplicationTheme.HighContrast;

    /// <summary>Gets a value that indicates whether the Windows is currently using the high contrast theme.</summary>
    /// <returns><see langword="true"/> if system uses high contrast theme.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsSystemHighContrast() => SystemThemeManager.HighContrast;

    /// <summary>Changes the current application theme.</summary>
    /// <param name="applicationTheme">Theme to set.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(ApplicationTheme applicationTheme) =>
        Apply(applicationTheme, WindowBackdropType.Mica, true);

    /// <summary>Applies the requested theme and background effect.</summary>
    /// <param name="applicationTheme">Theme to set.</param>
    /// <param name="backgroundEffect">Whether the custom background effect should be applied.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(ApplicationTheme applicationTheme, WindowBackdropType backgroundEffect) =>
        Apply(applicationTheme, backgroundEffect, true);

    /// <summary>Applies the requested theme and background effect.</summary>
    /// <param name="applicationTheme">Theme to set.</param>
    /// <param name="backgroundEffect">Whether the custom background effect should be applied.</param>
    /// <param name="updateAccent">Whether the color accents should be changed.</param>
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

    /// <summary>Applies Resources in the <paramref name="frameworkElement" />.</summary>
    /// <param name="frameworkElement">The framework element.</param>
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

    /// <summary>Applies the system theme.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplySystemTheme() => ApplySystemTheme(true);

    /// <summary>Applies the system theme.</summary>
    /// <param name="updateAccent">if set to <c>true</c> [update accent].</param>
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

    /// <summary>Gets currently set application theme.</summary>
    /// <returns><see cref="ApplicationTheme.Unknown"/> if something goes wrong.</returns>
    public static ApplicationTheme GetAppTheme()
    {
        if (_cachedApplicationTheme == ApplicationTheme.Unknown)
        {
            FetchApplicationTheme();
        }

        return _cachedApplicationTheme;
    }

    /// <summary>Gets currently set system theme.</summary>
    /// <returns><see cref="SystemTheme.Unknown"/> if something goes wrong.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SystemTheme GetSystemTheme() => SystemThemeManager.GetCachedSystemTheme();

    /// <summary>Gets a value that indicates whether the application is matching the system theme.</summary>
    /// <returns><see langword="true"/> if the application has the same theme as the system.</returns>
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
    /// <returns>
    ///   <c>true</c> if [is matched dark]; otherwise, <c>false</c>.
    /// </returns>
    public static bool IsMatchedDark()
    {
        var appApplicationTheme = GetAppTheme();
        var sysTheme = GetSystemTheme();

        return appApplicationTheme == ApplicationTheme.Dark
            && sysTheme is SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow;
    }

    /// <summary>Checks if the application and the operating system are currently working in a light theme.</summary>
    /// <returns>
    ///   <c>true</c> if [is matched light]; otherwise, <c>false</c>.
    /// </returns>
    public static bool IsMatchedLight()
    {
        var appApplicationTheme = GetAppTheme();
        var sysTheme = GetSystemTheme();

        return appApplicationTheme == ApplicationTheme.Light
            && sysTheme is SystemTheme.Light or SystemTheme.Flow or SystemTheme.Sunrise;
    }

    /// <summary>Tries to guess the currently set application theme.</summary>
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
