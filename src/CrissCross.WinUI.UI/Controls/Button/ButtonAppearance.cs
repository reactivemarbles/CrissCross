// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Names the brushes that a button uses for each appearance.</summary>
internal static class ButtonAppearance
{
    /// <summary>The name of the background property, which ends the name of each background property.</summary>
    private const string BackgroundPart = "Background";

    /// <summary>Gets the resource key of a brush.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="property">The brush property of <see cref="Button"/>.</param>
    /// <returns>The key, or <see langword="null"/> when the appearance keeps the brush of the style.</returns>
    internal static string? GetKey(ControlAppearance appearance, DependencyProperty property)
    {
        if (GetPart(property) is not { } part)
        {
            return null;
        }

        return appearance switch
        {
            ControlAppearance.Primary => GetPrimaryKey(part),
            ControlAppearance.Transparent => part == BackgroundPart ? "ButtonAppearanceTransparentBackground" : null,
            ControlAppearance.Dark or ControlAppearance.Light when !part.EndsWith("BorderBrush", StringComparison.Ordinal) =>
                $"ButtonAppearance{appearance}{part}",
            ControlAppearance.Info when part == "Foreground" => "ButtonAppearanceDarkForeground",
            ControlAppearance.Info or ControlAppearance.Danger or ControlAppearance.Success or ControlAppearance.Caution
                when part.EndsWith(BackgroundPart, StringComparison.Ordinal) => $"ButtonAppearance{appearance}{part}",
            _ => null,
        };
    }

    /// <summary>Gets the theme key of a brush in the primary appearance.</summary>
    /// <param name="part">The name of the brush property.</param>
    /// <returns>The key.</returns>
    private static string GetPrimaryKey(string part) => part switch
    {
        BackgroundPart => "AccentButtonBackground",
        "MouseOverBackground" => "AccentButtonBackgroundPointerOver",
        "PressedBackground" => "AccentButtonBackgroundPressed",
        "Foreground" => "AccentButtonForeground",
        "PressedForeground" => "AccentButtonForegroundPointerOver",
        "BorderBrush" => "AccentControlElevationBorderBrush",
        _ => "AccentButtonBorderBrushPressed",
    };

    /// <summary>Gets the name of a brush property.</summary>
    /// <param name="property">The property.</param>
    /// <returns>The name, or <see langword="null"/> when the property is not one that an appearance changes.</returns>
    private static string? GetPart(DependencyProperty property)
    {
        ReadOnlySpan<(DependencyProperty Property, string Name)> parts =
        [
            (Microsoft.UI.Xaml.Controls.Control.BackgroundProperty, BackgroundPart),
            (Button.MouseOverBackgroundProperty, "MouseOverBackground"),
            (Button.PressedBackgroundProperty, "PressedBackground"),
            (Microsoft.UI.Xaml.Controls.Control.ForegroundProperty, "Foreground"),
            (Button.PressedForegroundProperty, "PressedForeground"),
            (Microsoft.UI.Xaml.Controls.Control.BorderBrushProperty, "BorderBrush"),
            (Button.PressedBorderBrushProperty, "PressedBorderBrush"),
        ];

        foreach (var (candidate, name) in parts)
        {
            if (candidate == property)
            {
                return name;
            }
        }

        return null;
    }
}
