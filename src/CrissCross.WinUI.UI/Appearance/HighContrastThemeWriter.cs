// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>Shows the high contrast colors while Windows itself is not in high contrast mode.</summary>
/// <remarks>
/// WinUI chooses the high contrast dictionary only when Windows uses high contrast, and it rejects new values in a
/// dictionary that comes from a file. The control styles read such a dictionary, so this class changes its brushes.
/// </remarks>
internal static class HighContrastThemeWriter
{
    /// <summary>The WinUI key of the dark theme.</summary>
    private const string DarkKey = "Default";

    /// <summary>The WinUI key of the light theme.</summary>
    private const string LightKey = "Light";

    /// <summary>A brush that every theme of this package has.</summary>
    private const string KnownBrushKey = "SystemAccentColorPrimaryBrush";

    /// <summary>Whether the brushes have the high contrast colors now.</summary>
    private static bool _isHighContrast;

    /// <summary>Gives the brushes of the light and dark themes the high contrast colors, or their own colors again.</summary>
    /// <param name="resources">The application resources.</param>
    /// <param name="isHighContrast">Whether the application uses the high contrast theme.</param>
    internal static void Write(ResourceDictionary resources, bool isHighContrast)
    {
        if (!isHighContrast && !_isHighContrast)
        {
            return;
        }

        _isHighContrast = isHighContrast;
        var highContrast = ThemesDictionary.GetHighContrastThemeName(SystemThemeManager.GetCachedSystemTheme());
        Write(resources, DarkKey, LoadTheme(isHighContrast ? highContrast : "Dark"));
        Write(resources, LightKey, LoadTheme(isHighContrast ? highContrast : "Light"));
    }

    /// <summary>Copies the colors of a brush.</summary>
    /// <param name="source">The brush with the new colors.</param>
    /// <param name="target">The brush to change.</param>
    internal static void CopyColors(object source, object target)
    {
        switch (source, target)
        {
            case (SolidColorBrush from, SolidColorBrush to):
            {
                to.Color = from.Color;
                to.Opacity = from.Opacity;
                break;
            }

            case (SolidColorBrush from, GradientBrush to):
            {
                foreach (var stop in to.GradientStops)
                {
                    stop.Color = from.Color;
                }

                break;
            }

            case (GradientBrush from, GradientBrush to):
            {
                var count = Math.Min(from.GradientStops.Count, to.GradientStops.Count);
                for (var index = 0; index < count; index++)
                {
                    to.GradientStops[index].Color = from.GradientStops[index].Color;
                }

                break;
            }
        }
    }

    /// <summary>Loads a new copy of a theme file.</summary>
    /// <param name="themeName">The file name without its extension.</param>
    /// <returns>The colors and brushes.</returns>
    private static ResourceDictionary LoadTheme(string themeName) => new() { Source = LibraryResources.GetThemeUri(themeName) };

    /// <summary>Copies colors to one theme of a dictionary and of those merged in it.</summary>
    /// <param name="target">The dictionary to search.</param>
    /// <param name="key">The WinUI key of the theme.</param>
    /// <param name="colors">The theme with the new colors.</param>
    private static void Write(ResourceDictionary target, string key, ResourceDictionary colors)
    {
        // ThemesDictionary replaces its own themes.
        if (target is ThemesDictionary)
        {
            return;
        }

        if (target.ThemeDictionaries.TryGetValue(key, out var value)
            && value is ResourceDictionary theme
            && theme.ContainsKey(KnownBrushKey))
        {
            foreach (var resource in theme)
            {
                if (colors.TryGetValue(resource.Key, out var color))
                {
                    CopyColors(color, resource.Value);
                }
            }
        }

        foreach (var merged in target.MergedDictionaries)
        {
            Write(merged, key, colors);
        }
    }
}
