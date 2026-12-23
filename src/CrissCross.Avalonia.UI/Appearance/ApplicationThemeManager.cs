// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Appearance;
#else
namespace CrissCross.Avalonia.UI.Appearance;
#endif

/// <summary>Reads and changes the application's theme and accent color.</summary>
public static class ApplicationThemeManager
{
    /// <summary>The last theme that was applied or read, or Unknown before either happens.</summary>
    private static ApplicationTheme _cachedApplicationTheme;

    /// <summary>The current accent color. The default is cornflower blue.</summary>
    private static Color _accentColor = Colors.CornflowerBlue;

    /// <summary>Occurs when a theme is applied or the accent color is set. It carries the current theme and accent color.</summary>
    public static event EventHandler<ThemeChangedEventArgs>? Changed;

    /// <summary>Gets the Avalonia theme variant for high contrast. A theme variant is Avalonia's name for a theme. This one falls back to the dark variant.</summary>
    public static ThemeVariant HighContrastThemeVariant { get; } = new("HighContrast", ThemeVariant.Dark);

    /// <summary>Gets a value indicating whether the application uses the high contrast theme.</summary>
    /// <returns><see langword="true"/> if the last applied or read theme is high contrast; otherwise, <see langword="false"/>.</returns>
    public static bool IsHighContrast => GetAppTheme() == ApplicationTheme.HighContrast;

    /// <summary>Gets the current accent color.</summary>
    public static Color AccentColor => _accentColor;

    /// <summary>Gets the current application theme.</summary>
    /// <returns>
    /// The stored <see cref="ApplicationTheme"/>. If none is stored, this method reads it from Avalonia and stores it.
    /// It returns the light theme when no Avalonia application is running.
    /// </returns>
    public static ApplicationTheme GetAppTheme()
    {
        if (_cachedApplicationTheme == ApplicationTheme.Unknown)
        {
            _cachedApplicationTheme = GetTheme(Application.Current?.ActualThemeVariant);
        }

        return _cachedApplicationTheme;
    }

    /// <summary>Changes the application theme, keeps the current accent color and raises <see cref="Changed"/>.</summary>
    /// <param name="applicationTheme">The theme to set. <see cref="ApplicationTheme.Unknown"/> does nothing.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(ApplicationTheme applicationTheme) => Apply(applicationTheme, null);

    /// <summary>Changes the application theme and, optionally, the accent color, then raises <see cref="Changed"/>.</summary>
    /// <param name="applicationTheme">The theme to set. <see cref="ApplicationTheme.Unknown"/> does nothing, and the accent color also stays the same.</param>
    /// <param name="accentColor">The new accent color, or <see langword="null"/> to keep the current one.</param>
    public static void Apply(ApplicationTheme applicationTheme, Color? accentColor)
    {
        if (applicationTheme == ApplicationTheme.Unknown)
        {
            return;
        }

        _cachedApplicationTheme = applicationTheme;

        if (accentColor.HasValue)
        {
            _accentColor = accentColor.Value;
        }

        Application.Current?.SetCurrentValue(Application.RequestedThemeVariantProperty, GetVariant(applicationTheme));
        Changed?.Invoke(null, new ThemeChangedEventArgs(_cachedApplicationTheme, _accentColor));
    }

    /// <summary>Applies the theme that matches the system theme to the application: dark, high contrast or, in all other cases, light.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplySystemTheme() => Apply(GetTheme(SystemThemeManager.GetSystemTheme()));

    /// <summary>Gets a value that indicates whether the application is matching the system theme.</summary>
    /// <returns><see langword="true"/> if the application has the same theme as the system.</returns>
    public static bool IsAppMatchesSystem() => GetAppTheme() == GetTheme(SystemThemeManager.GetSystemTheme());

    /// <summary>Checks whether the application uses the dark theme.</summary>
    /// <returns><see langword="true"/> if the last applied or read theme is dark; otherwise, <see langword="false"/>.</returns>
    public static bool IsDark() => GetAppTheme() == ApplicationTheme.Dark;

    /// <summary>Checks whether the application uses the light theme.</summary>
    /// <returns><see langword="true"/> if the last applied or read theme is light; otherwise, <see langword="false"/>.</returns>
    public static bool IsLight() => GetAppTheme() == ApplicationTheme.Light;

    /// <summary>Sets the accent color and raises <see cref="Changed"/>. The theme stays the same.</summary>
    /// <param name="color">The accent color to set.</param>
    public static void SetAccentColor(Color color)
    {
        _accentColor = color;
        Changed?.Invoke(null, new ThemeChangedEventArgs(_cachedApplicationTheme, _accentColor));
    }

    /// <summary>Finds the application theme for a system theme.</summary>
    /// <param name="systemTheme">The system theme.</param>
    /// <returns>The dark, high contrast or light theme. A theme that is not known counts as light.</returns>
    internal static ApplicationTheme GetTheme(SystemTheme systemTheme) => systemTheme switch
    {
        SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow => ApplicationTheme.Dark,
        SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCBlack or SystemTheme.HCWhite => ApplicationTheme.HighContrast,
        _ => ApplicationTheme.Light,
    };

    /// <summary>Finds the application theme for an Avalonia theme variant.</summary>
    /// <param name="variant">The variant, or <see langword="null"/> when no application is running.</param>
    /// <returns>The high contrast or dark theme for those variants, and the light theme otherwise.</returns>
    internal static ApplicationTheme GetTheme(ThemeVariant? variant)
    {
        if (variant == HighContrastThemeVariant)
        {
            return ApplicationTheme.HighContrast;
        }

        return variant == ThemeVariant.Dark ? ApplicationTheme.Dark : ApplicationTheme.Light;
    }

    /// <summary>Finds the Avalonia theme variant for an application theme.</summary>
    /// <param name="theme">The application theme.</param>
    /// <returns>The variant, or Avalonia's default one for a theme that is not known.</returns>
    internal static ThemeVariant GetVariant(ApplicationTheme theme) => theme switch
    {
        ApplicationTheme.Dark => ThemeVariant.Dark,
        ApplicationTheme.Light => ThemeVariant.Light,
        ApplicationTheme.HighContrast => HighContrastThemeVariant,
        _ => ThemeVariant.Default,
    };
}
