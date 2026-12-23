// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Markup;
#else
using CrissCross.WinUI.UI.Markup;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>Reads and changes the theme of the application.</summary>
public static class ApplicationThemeManager
{
    /// <summary>The last theme that was applied, or Unknown before that.</summary>
    private static ApplicationTheme _cachedApplicationTheme;

    /// <summary>Occurs after the application theme has changed.</summary>
    public static event EventHandler<ThemeChangedEventArgs>? Changed;

    /// <summary>Checks the application theme without reading the system settings.</summary>
    /// <returns><c>true</c> if the application uses high contrast; otherwise, <c>false</c>.</returns>
    public static bool IsHighContrast() => _cachedApplicationTheme == ApplicationTheme.HighContrast;

    /// <summary>Checks the Windows high contrast setting.</summary>
    /// <returns><c>true</c> if Windows uses high contrast; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsSystemHighContrast() => SystemThemeManager.HighContrast;

    /// <summary>Applies a theme with the Mica backdrop and refreshes the accent colors.</summary>
    /// <param name="applicationTheme">The theme to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(ApplicationTheme applicationTheme) => Apply(applicationTheme, WindowBackdropType.Mica, true);

    /// <summary>Applies a theme with the requested backdrop and refreshes the accent colors.</summary>
    /// <param name="applicationTheme">The theme to apply.</param>
    /// <param name="backgroundEffect">The backdrop of the main window.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(ApplicationTheme applicationTheme, WindowBackdropType backgroundEffect) =>
        Apply(applicationTheme, backgroundEffect, true);

    /// <summary>Applies a theme to the registered windows and a backdrop to the main window.</summary>
    /// <param name="applicationTheme">The theme to apply. <see cref="ApplicationTheme.Unknown"/> keeps the current theme.</param>
    /// <param name="backgroundEffect">The backdrop of the main window.</param>
    /// <param name="updateAccent"><c>true</c> to refresh the accent colors from Windows; otherwise, <c>false</c>.</param>
    public static void Apply(ApplicationTheme applicationTheme, WindowBackdropType backgroundEffect, bool updateAccent)
    {
        if (applicationTheme != ApplicationTheme.Unknown)
        {
            _cachedApplicationTheme = applicationTheme;
        }

        if (updateAccent)
        {
            ApplicationAccentColorManager.Apply(ApplicationAccentColorManager.GetColorizationColor(), GetAppTheme());
        }

        if (applicationTheme == ApplicationTheme.Unknown)
        {
            return;
        }

        SystemThemeManager.UpdateSystemThemeCache();
        var resources = UiApplication.Current.Resources;
        if (FindThemesDictionary(resources) is { } themes)
        {
            themes.Theme = applicationTheme;
        }

        HighContrastThemeWriter.Write(resources, applicationTheme == ApplicationTheme.HighContrast);
        AccentThemeWriter.Write(resources);
        RefreshWindows();
        Changed?.Invoke(null, new(applicationTheme, ApplicationAccentColorManager.SystemAccent));
        WindowBackgroundManager.UpdateBackground(UiApplication.Current.MainWindow, applicationTheme, backgroundEffect);
    }

    /// <summary>Applies the application theme to an element and its content.</summary>
    /// <param name="frameworkElement">The element. A null element is ignored.</param>
    /// <remarks>Use it for content that is not in a registered window.</remarks>
    public static void Apply(FrameworkElement? frameworkElement)
    {
        if (frameworkElement is null)
        {
            return;
        }

        var theme = GetElementTheme(GetAppTheme());

        // WinUI evaluates theme resources again only when the theme of an element changes.
        if (frameworkElement.RequestedTheme == theme)
        {
            frameworkElement.RequestedTheme = theme == ElementTheme.Dark ? ElementTheme.Light : ElementTheme.Dark;
        }

        frameworkElement.RequestedTheme = theme;
    }

    /// <summary>Matches the application theme and accent colors to the current Windows settings.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplySystemTheme() => ApplySystemTheme(true);

    /// <summary>Matches the application theme to the current Windows settings.</summary>
    /// <param name="updateAccent"><c>true</c> to also use the Windows accent color; otherwise, <c>false</c>.</param>
    public static void ApplySystemTheme(bool updateAccent)
    {
        SystemThemeManager.UpdateSystemThemeCache();
        Apply(GetApplicationTheme(GetSystemTheme()), WindowBackdropType.Mica, updateAccent);
    }

    /// <summary>Gets the application theme.</summary>
    /// <returns>The applied theme, the theme of the resources, or the theme that WinUI started with.</returns>
    public static ApplicationTheme GetAppTheme()
    {
        if (_cachedApplicationTheme != ApplicationTheme.Unknown || !UiApplication.Current.IsApplication)
        {
            return _cachedApplicationTheme;
        }

        _cachedApplicationTheme = FindThemesDictionary(UiApplication.Current.Resources)?.Theme
            ?? (Application.Current.RequestedTheme == Microsoft.UI.Xaml.ApplicationTheme.Dark ? ApplicationTheme.Dark : ApplicationTheme.Light);
        return _cachedApplicationTheme;
    }

    /// <summary>Gets the Windows theme. Reads the Windows settings if no theme is known yet.</summary>
    /// <returns>The Windows theme.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SystemTheme GetSystemTheme() => SystemThemeManager.GetCachedSystemTheme();

    /// <summary>Checks whether the application and Windows use the same kind of theme.</summary>
    /// <returns><c>true</c> if both use light, dark or high contrast; otherwise, <c>false</c>.</returns>
    public static bool IsAppMatchesSystem() => GetAppTheme() == GetApplicationTheme(GetSystemTheme());

    /// <summary>Checks whether the application and Windows both use a dark theme.</summary>
    /// <returns><c>true</c> if both use a dark theme; otherwise, <c>false</c>.</returns>
    public static bool IsMatchedDark() => GetAppTheme() == ApplicationTheme.Dark && IsAppMatchesSystem();

    /// <summary>Checks whether the application and Windows both use a light theme.</summary>
    /// <returns><c>true</c> if both use a light theme; otherwise, <c>false</c>.</returns>
    public static bool IsMatchedLight() => GetAppTheme() == ApplicationTheme.Light && IsAppMatchesSystem();

    /// <summary>Finds the application theme for a Windows theme.</summary>
    /// <param name="systemTheme">The Windows theme.</param>
    /// <returns>The matching theme. A theme that is not known counts as light.</returns>
    internal static ApplicationTheme GetApplicationTheme(SystemTheme systemTheme) => systemTheme switch
    {
        SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow => ApplicationTheme.Dark,
        SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCBlack or SystemTheme.HCWhite => ApplicationTheme.HighContrast,
        _ => ApplicationTheme.Light,
    };

    /// <summary>Finds the WinUI theme of an element for an application theme.</summary>
    /// <param name="applicationTheme">The application theme.</param>
    /// <returns>The light theme for light, and the dark theme otherwise.</returns>
    internal static ElementTheme GetElementTheme(ApplicationTheme applicationTheme) =>
        applicationTheme == ApplicationTheme.Light ? ElementTheme.Light : ElementTheme.Dark;

    /// <summary>Applies the current theme and accent colors to the content of every registered window.</summary>
    internal static void RefreshWindows()
    {
        foreach (var window in UiApplication.Current.Windows)
        {
            Apply(window.Content as FrameworkElement);
        }
    }

    /// <summary>Finds the theme resources of this package.</summary>
    /// <param name="resources">The dictionary to search with the dictionaries merged in it.</param>
    /// <returns>The theme resources, or null if the application does not load them.</returns>
    private static ThemesDictionary? FindThemesDictionary(ResourceDictionary resources)
    {
        if (resources is ThemesDictionary themes)
        {
            return themes;
        }

        foreach (var dictionary in resources.MergedDictionaries)
        {
            if (FindThemesDictionary(dictionary) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
