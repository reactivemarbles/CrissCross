// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Names the brush resources of each badge appearance.</summary>
internal static class BadgeAppearance
{
    /// <summary>Finds the resource key of a badge property in an appearance.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="property">The property to color.</param>
    /// <returns>The resource key, or <see langword="null"/> to keep the brush of the style.</returns>
    internal static string? GetKey(ControlAppearance appearance, DependencyProperty property)
    {
        if (property == Badge.BackgroundProperty)
        {
            return GetBackgroundKey(appearance);
        }

        return property == Badge.ForegroundProperty ? GetForegroundKey(appearance) : GetBorderKey(appearance);
    }

    /// <summary>Finds the resource key of the background.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <returns>The resource key, or <see langword="null"/> for the accent color of the style.</returns>
    internal static string? GetBackgroundKey(ControlAppearance appearance) => appearance switch
    {
        ControlAppearance.Transparent => "ButtonAppearanceTransparentBackground",
        ControlAppearance.Secondary => "ControlFillColorDefaultBrush",
        ControlAppearance.Info => "PaletteLightBlueBrush",
        ControlAppearance.Caution => "PaletteOrangeBrush",
        ControlAppearance.Danger => "PaletteRedBrush",
        ControlAppearance.Success => "PaletteGreenBrush",
        ControlAppearance.Dark => "ControlStrongFillColorDarkBrush",
        ControlAppearance.Light => "ControlStrongFillColorLightBrush",
        _ => null,
    };

    /// <summary>Finds the resource key of the text color.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <returns>The resource key, or <see langword="null"/> for the text color of the style.</returns>
    internal static string? GetForegroundKey(ControlAppearance appearance) => appearance switch
    {
        ControlAppearance.Dark => "TextFillColorLightPrimaryBrush",
        ControlAppearance.Light => "TextFillColorDarkPrimaryBrush",
        _ => null,
    };

    /// <summary>Finds the resource key of the border.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <returns>The resource key, or <see langword="null"/> for no visible border.</returns>
    internal static string? GetBorderKey(ControlAppearance appearance) => appearance switch
    {
        ControlAppearance.Transparent or ControlAppearance.Secondary or ControlAppearance.Dark or ControlAppearance.Light =>
            "ControlElevationBorderBrush",
        _ => null,
    };
}
