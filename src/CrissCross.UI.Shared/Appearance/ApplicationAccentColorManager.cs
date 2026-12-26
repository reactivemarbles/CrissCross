// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI
using Windows.UI.ViewManagement;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Appearance;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Changes the app's accent colors by updating the dynamic resources that controls use.</summary>
/// <example>
/// <code lang="csharp">
/// ApplicationAccentColorManager.Apply(
///     Color.FromArgb(0xFF, 0xEE, 0x00, 0xBB),
///     ApplicationTheme.Dark,
///     false
/// );
/// </code>
/// <code lang="csharp">
/// ApplicationAccentColorManager.Apply(
///     ApplicationAccentColorManager.GetColorizationColor(),
///     ApplicationTheme.Dark,
///     false
/// );
/// </code>
/// </example>
public static class ApplicationAccentColorManager
{
    /// <summary>The secondary accent brightness above which text uses dark colors.</summary>
    private const double BackgroundBrightnessThresholdValue = 80D;

#if DEBUG && !CRISSCROSS_WINUI
    /// <summary>The category used for accent diagnostic messages.</summary>
    private const string AccentDebugCategory = "CrissCross.WPF.UI.Accent";
#endif

    /// <summary>The amount to brighten the Windows glass color before using it as an accent.</summary>
    private const float SystemGlassBrightnessAdjustment = 6F;

    /// <summary>The amount to brighten the primary accent for dark themes.</summary>
    private const float DarkPrimaryBrightnessAdjustment = 15F;

    /// <summary>The change in saturation for the primary accent in dark themes.</summary>
    private const float DarkPrimarySaturationAdjustment = -12F;

    /// <summary>The amount to brighten the secondary accent for dark themes.</summary>
    private const float DarkSecondaryBrightnessAdjustment = 30F;

    /// <summary>The change in saturation for the secondary accent in dark themes.</summary>
    private const float DarkSecondarySaturationAdjustment = -24F;

    /// <summary>The amount to brighten the tertiary accent for dark themes.</summary>
    private const float DarkTertiaryBrightnessAdjustment = 45F;

    /// <summary>The change in saturation for the tertiary accent in dark themes.</summary>
    private const float DarkTertiarySaturationAdjustment = -36F;

    /// <summary>The change in brightness for the primary accent in light themes.</summary>
    private const float LightPrimaryBrightnessAdjustment = -5F;

    /// <summary>The change in brightness for the secondary accent in light themes.</summary>
    private const float LightSecondaryBrightnessAdjustment = -10F;

    /// <summary>The change in brightness for the tertiary accent in light themes.</summary>
    private const float LightTertiaryBrightnessAdjustment = -15F;

    /// <summary>The opacity of the secondary accent fill brush.</summary>
    private const double SecondaryAccentBrushOpacity = 0.9D;

    /// <summary>The opacity of the tertiary accent fill brush.</summary>
    private const double TertiaryAccentBrushOpacity = 0.8D;

    /// <summary>The cached system accent brush.</summary>
    private static SolidColorBrush? _systemAccentBrush;

    /// <summary>The cached primary accent brush.</summary>
    private static SolidColorBrush? _primaryAccentBrush;

    /// <summary>The cached secondary accent brush.</summary>
    private static SolidColorBrush? _secondaryAccentBrush;

    /// <summary>The cached tertiary accent brush.</summary>
    private static SolidColorBrush? _tertiaryAccentBrush;

    /// <summary>Gets the app's base accent color, or transparent if the resource is not a color.</summary>
    public static Color SystemAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColor"];

            return resource is Color color ? color : Colors.Transparent;
        }
    }

    /// <summary>Gets a brush for the app's base accent color.</summary>
    /// <remarks>The brush is shared until its color changes.</remarks>
    public static Brush SystemAccentBrush => GetAccentBrush(SystemAccent, ref _systemAccentBrush);

    /// <summary>Gets the primary accent color, or transparent if the resource is not a color.</summary>
    public static Color PrimaryAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColorPrimary"];

            return resource is Color color ? color : Colors.Transparent;
        }
    }

    /// <summary>Gets a brush for the primary accent color.</summary>
    /// <remarks>The brush is shared until its color changes.</remarks>
    public static Brush PrimaryAccentBrush => GetAccentBrush(PrimaryAccent, ref _primaryAccentBrush);

    /// <summary>Gets the secondary accent color, or transparent if the resource is not a color.</summary>
    public static Color SecondaryAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColorSecondary"];

            return resource is Color color ? color : Colors.Transparent;
        }
    }

    /// <summary>Gets a brush for the secondary accent color.</summary>
    /// <remarks>The brush is shared until its color changes.</remarks>
    public static Brush SecondaryAccentBrush => GetAccentBrush(SecondaryAccent, ref _secondaryAccentBrush);

    /// <summary>Gets the tertiary accent color, or transparent if the resource is not a color.</summary>
    public static Color TertiaryAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColorTertiary"];

            return resource is Color color ? color : Colors.Transparent;
        }
    }

    /// <summary>Gets a brush for the tertiary accent color.</summary>
    /// <remarks>The brush is shared until its color changes.</remarks>
    public static Brush TertiaryAccentBrush => GetAccentBrush(TertiaryAccent, ref _tertiaryAccentBrush);

    /// <summary>Updates the app's accent resources using the light theme's palette.</summary>
    /// <param name="systemAccent">The base color from which the three accent shades are derived.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(Color systemAccent) => Apply(systemAccent, ApplicationTheme.Light, false);

    /// <summary>Applies an accent color for the specified application theme.</summary>
    /// <param name="systemAccent">The base color from which the three accent shades are derived.</param>
    /// <param name="applicationTheme">The theme that determines how to adjust the shades.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(Color systemAccent, ApplicationTheme applicationTheme) =>
        Apply(systemAccent, applicationTheme, false);

    /// <summary>Applies an accent color for the specified application theme.</summary>
    /// <param name="systemAccent">The base color from which the three accent shades are derived.</param>
    /// <param name="applicationTheme">The theme that determines how to adjust the shades. The dark theme uses brighter, less saturated shades.</param>
    /// <param name="systemGlassColor"><c>true</c> to brighten the base color first because it came from the Windows glass color; otherwise, <c>false</c>.</param>
    public static void Apply(Color systemAccent, ApplicationTheme applicationTheme, bool systemGlassColor)
    {
        if (systemGlassColor)
        {
            // WindowGlassColor is little darker than accent color
            systemAccent = systemAccent.UpdateBrightness(SystemGlassBrightnessAdjustment);
        }

        Color primaryAccent;
        Color secondaryAccent;
        Color tertiaryAccent;

        if (applicationTheme == ApplicationTheme.Dark)
        {
            primaryAccent = systemAccent.Update(DarkPrimaryBrightnessAdjustment, DarkPrimarySaturationAdjustment);
            secondaryAccent = systemAccent.Update(DarkSecondaryBrightnessAdjustment, DarkSecondarySaturationAdjustment);
            tertiaryAccent = systemAccent.Update(DarkTertiaryBrightnessAdjustment, DarkTertiarySaturationAdjustment);
        }
        else
        {
            primaryAccent = systemAccent.UpdateBrightness(LightPrimaryBrightnessAdjustment);
            secondaryAccent = systemAccent.UpdateBrightness(LightSecondaryBrightnessAdjustment);
            tertiaryAccent = systemAccent.UpdateBrightness(LightTertiaryBrightnessAdjustment);
        }

        UpdateColorResources(systemAccent, primaryAccent, secondaryAccent, tertiaryAccent);
    }

    /// <summary>Updates the app's accent resources with four explicit colors instead of deriving accent shades.</summary>
    /// <param name="systemAccent">The base accent color, also used behind selected text.</param>
    /// <param name="primaryAccent">The first accent shade.</param>
    /// <param name="secondaryAccent">The main fill shade. Its brightness determines the text colors used on accent backgrounds.</param>
    /// <param name="tertiaryAccent">The shade used for accent text brushes.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Apply(Color systemAccent, Color primaryAccent, Color secondaryAccent, Color tertiaryAccent) =>
        UpdateColorResources(systemAccent, primaryAccent, secondaryAccent, tertiaryAccent);

    /// <summary>Applies the Windows accent color using the app's active theme.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplySystemAccent() => Apply(GetColorizationColor(), ApplicationThemeManager.GetAppTheme());

    /// <summary>Reads the current Windows accent color.</summary>
    /// <returns>The Windows accent color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color GetColorizationColor() =>
#if CRISSCROSS_WINUI
        new UISettings().GetColorValue(UIColorType.Accent);
#else
        UnsafeNativeMethods.GetDwmColor();
#endif

    /// <summary>Reuses a brush while its accent color remains unchanged.</summary>
    /// <param name="color">The accent color to capture.</param>
    /// <param name="cachedBrush">The most recent snapshot for this accent.</param>
    /// <returns>The cached accent brush.</returns>
    private static SolidColorBrush GetAccentBrush(Color color, ref SolidColorBrush? cachedBrush)
    {
#if CRISSCROSS_WINUI
        if (cachedBrush?.Color != color)
        {
            cachedBrush = new(color);
        }

        return cachedBrush;
#else
        var snapshot = Volatile.Read(ref cachedBrush);
        if (snapshot is not null && snapshot.Color == color)
        {
            return snapshot;
        }

        var brush = new SolidColorBrush(color);
        brush.Freeze();
        _ = Interlocked.Exchange(ref cachedBrush, brush);
        return brush;
#endif
    }

    /// <summary>Writes the accent resources and chooses light or dark text for accent backgrounds.</summary>
    /// <param name="systemAccent">The base shade, also used behind selected text.</param>
    /// <param name="primaryAccent">The color stored as the first accent shade.</param>
    /// <param name="secondaryAccent">The fill shade whose brightness determines the text colors.</param>
    /// <param name="tertiaryAccent">The shade used for accent text brushes.</param>
    private static void UpdateColorResources(
        Color systemAccent,
        Color primaryAccent,
        Color secondaryAccent,
        Color tertiaryAccent)
    {
#if DEBUG && !CRISSCROSS_WINUI
        System.Diagnostics.Debug.WriteLine($"INFO | SystemAccentColor: {systemAccent}", AccentDebugCategory);
        System.Diagnostics.Debug.WriteLine(
            $"INFO | SystemAccentColorPrimary: {primaryAccent}",
            AccentDebugCategory);
        System.Diagnostics.Debug.WriteLine(
            $"INFO | SystemAccentColorSecondary: {secondaryAccent}",
            AccentDebugCategory);
        System.Diagnostics.Debug.WriteLine(
            $"INFO | SystemAccentColorTertiary: {tertiaryAccent}",
            AccentDebugCategory);
#endif

        if (secondaryAccent.GetBrightness() > BackgroundBrightnessThresholdValue)
        {
#if DEBUG && !CRISSCROSS_WINUI
            System.Diagnostics.Debug.WriteLine("INFO | Text on accent is DARK", AccentDebugCategory);
#endif
            UiApplication.Current.Resources["TextOnAccentFillColorPrimary"] = Color.FromArgb(0xFF, 0x00, 0x00, 0x00);
            UiApplication.Current.Resources["TextOnAccentFillColorSecondary"] = Color.FromArgb(0x80, 0x00, 0x00, 0x00);
            UiApplication.Current.Resources["TextOnAccentFillColorDisabled"] = Color.FromArgb(0x77, 0x00, 0x00, 0x00);
            UiApplication.Current.Resources["TextOnAccentFillColorSelectedText"] = Color.FromArgb(
                0x00,
                0x00,
                0x00,
                0x00);
            UiApplication.Current.Resources["AccentTextFillColorDisabled"] = Color.FromArgb(0x5D, 0x00, 0x00, 0x00);
        }
        else
        {
#if DEBUG && !CRISSCROSS_WINUI
            System.Diagnostics.Debug.WriteLine("INFO | Text on accent is LIGHT", AccentDebugCategory);
#endif
            UiApplication.Current.Resources["TextOnAccentFillColorPrimary"] = Color.FromArgb(0xFF, 0xFF, 0xFF, 0xFF);
            UiApplication.Current.Resources["TextOnAccentFillColorSecondary"] = Color.FromArgb(0x80, 0xFF, 0xFF, 0xFF);
            UiApplication.Current.Resources["TextOnAccentFillColorDisabled"] = Color.FromArgb(0x87, 0xFF, 0xFF, 0xFF);
            UiApplication.Current.Resources["TextOnAccentFillColorSelectedText"] = Color.FromArgb(
                0xFF,
                0xFF,
                0xFF,
                0xFF);
            UiApplication.Current.Resources["AccentTextFillColorDisabled"] = Color.FromArgb(0x5D, 0xFF, 0xFF, 0xFF);
        }

        UiApplication.Current.Resources["SystemAccentColor"] = systemAccent;
        UiApplication.Current.Resources["SystemAccentColorPrimary"] = primaryAccent;
        UiApplication.Current.Resources["SystemAccentColorSecondary"] = secondaryAccent;
        UiApplication.Current.Resources["SystemAccentColorTertiary"] = tertiaryAccent;

        UiApplication.Current.Resources["SystemAccentBrush"] = secondaryAccent.ToBrush();
        UiApplication.Current.Resources["SystemFillColorAttentionBrush"] = secondaryAccent.ToBrush();
        UiApplication.Current.Resources["AccentTextFillColorPrimaryBrush"] = tertiaryAccent.ToBrush();
        UiApplication.Current.Resources["AccentTextFillColorSecondaryBrush"] = tertiaryAccent.ToBrush();
        UiApplication.Current.Resources["AccentTextFillColorTertiaryBrush"] = secondaryAccent.ToBrush();
        UiApplication.Current.Resources["AccentFillColorSelectedTextBackgroundBrush"] = systemAccent.ToBrush();
        UiApplication.Current.Resources["AccentFillColorDefaultBrush"] = secondaryAccent.ToBrush();

        UiApplication.Current.Resources["AccentFillColorSecondaryBrush"] = secondaryAccent.ToBrush(
            SecondaryAccentBrushOpacity);
        UiApplication.Current.Resources["AccentFillColorTertiaryBrush"] = secondaryAccent.ToBrush(
            TertiaryAccentBrushOpacity);

#if CRISSCROSS_WINUI
        AccentThemeWriter.Write(UiApplication.Current.Resources);
        ApplicationThemeManager.RefreshWindows();
#endif
    }
}
