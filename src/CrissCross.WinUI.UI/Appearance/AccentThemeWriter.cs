// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>Writes the accent colors to the loaded theme dictionaries.</summary>
/// <remarks>
/// A WinUI brush reads its color resource once, when its dictionary loads. The brushes that show an accent color are
/// changed in place, so every element that uses them follows at once.
/// </remarks>
internal static class AccentThemeWriter
{
    /// <summary>The key of the first accent shade.</summary>
    internal const string PrimaryKey = "SystemAccentColorPrimary";

    /// <summary>The key of the base accent color.</summary>
    private const string SystemKey = "SystemAccentColor";

    /// <summary>The key of the second accent shade.</summary>
    private const string SecondaryKey = "SystemAccentColorSecondary";

    /// <summary>The key of the third accent shade.</summary>
    private const string TertiaryKey = "SystemAccentColorTertiary";

    /// <summary>The key of the main text color on an accent background.</summary>
    private const string TextPrimaryKey = "TextOnAccentFillColorPrimary";

    /// <summary>The key of the weaker text color on an accent background.</summary>
    private const string TextSecondaryKey = "TextOnAccentFillColorSecondary";

    /// <summary>The key of the text color on a disabled accent background.</summary>
    private const string TextDisabledKey = "TextOnAccentFillColorDisabled";

    /// <summary>The color keys, each followed by the brushes that show the color.</summary>
    private static readonly string[][] Brushes =
    [
        [
            SystemKey,
            "Accent",
            "AppBarButtonIconBackgroundPressed",
            "SystemAccentColorBrush",
            "AccentFillColorSelectedTextBackgroundBrush",
            "SystemFillColorAttentionBrush"
        ],
        [
            PrimaryKey,
            "BadgeBackground",
            "AccentButtonBackground",
            "CalendarViewSelectedBackground",
            "CalendarViewSelectedBorderBrush",
            "CalendarViewTodayBackground",
            "CheckBoxCheckBackgroundFillChecked",
            "ComboBoxItemPillFillBrush",
            "HyperlinkButtonForeground",
            "InfoBarInformationalSeverityIconBackground",
            "ListBoxItemSelectedBackgroundThemeBrush",
            "ListViewItemPillFillBrush",
            "NavigationViewSelectionIndicatorForeground",
            "ProgressBarForeground",
            "ProgressRingForegroundThemeBrush",
            "RadioButtonOuterEllipseCheckedStroke",
            "RatingControlSelectedForeground",
            "SliderThumbBackground",
            "TextControlFocusedBorderBrush",
            "ThumbRateForeground",
            "ToggleButtonBackgroundChecked",
            "ToggleSwitchStrokeOn",
            "ToggleSwitchFillOn",
            "TreeViewItemSelectionIndicatorForeground",
            "SystemAccentColorPrimaryBrush",
            "AccentTextFillColorTertiaryBrush",
            "AccentFillColorDefaultBrush",
            "AccentFillColorSecondaryBrush",
            "AccentFillColorTertiaryBrush"
        ],
        [
            SecondaryKey,
            "AccentButtonBackgroundPointerOver",
            "CheckBoxCheckBackgroundFillCheckedPointerOver",
            "ComboBoxBorderBrushFocused",
            "HyperlinkButtonForegroundPointerOver",
            "RadioButtonOuterEllipseCheckedStrokePointerOver",
            "SliderThumbBackgroundPointerOver",
            "ToggleButtonForegroundCheckedPointerOver",
            "ToggleSwitchStrokeOnPointerOver",
            "ToggleSwitchFillOnPointerOver",
            "SystemAccentColorSecondaryBrush",
            "AccentTextFillColorPrimaryBrush"
        ],
        [
            TertiaryKey,
            "AccentButtonBackgroundPressed",
            "HyperlinkButtonForegroundPressed",
            "ToggleButtonBackgroundCheckedPressed",
            "SystemAccentColorTertiaryBrush",
            "AccentTextFillColorSecondaryBrush"
        ],
        [
            TextPrimaryKey,
            "TextOnAccentFillColorPrimaryBrush",
            "BadgeForeground",
            "AccentButtonForeground",
            "AccentButtonForegroundPointerOver",
            "CalendarViewTodayForeground",
            "CheckBoxCheckGlyphForeground",
            "ListBoxItemSelectedForegroundThemeBrush",
            "RadioButtonCheckGlyphFill",
            "ToggleButtonForegroundChecked",
            "ToggleSwitchKnobFillOn",
            "ToggleSwitchKnobFillOnPointerOver",
            "ToggleSwitchKnobFillOnPressed"
        ],
        [
            TextSecondaryKey,
            "TextOnAccentFillColorSecondaryBrush",
            "AccentButtonForegroundPressed",
            "ToggleButtonForegroundCheckedPressed"
        ],
        [
            TextDisabledKey,
            "TextOnAccentFillColorDisabledBrush",
            "ToggleButtonForegroundCheckedDisabled",
            "ToggleSwitchKnobFillOnDisabled"
        ],
        [
            "TextOnAccentFillColorSelectedText",
            "TextOnAccentFillColorSelectedTextBrush"
        ],
        [
            "AccentTextFillColorDisabled",
            "AccentTextFillColorDisabledBrush"
        ],
    ];

    /// <summary>Copies the accent colors from the application resources to its light and dark theme dictionaries.</summary>
    /// <param name="resources">The application resources.</param>
    internal static void Write(ResourceDictionary resources)
    {
        // High contrast colors belong to Windows, so the accent does not replace them.
        if (ApplicationThemeManager.IsHighContrast())
        {
            return;
        }

        Write(resources, resources);
    }

    /// <summary>Copies the accent colors to the theme dictionaries of a dictionary and of those merged in it.</summary>
    /// <param name="colors">The dictionary with the new colors.</param>
    /// <param name="target">The dictionary to search.</param>
    private static void Write(ResourceDictionary colors, ResourceDictionary target)
    {
        foreach (var theme in target.ThemeDictionaries)
        {
            if (theme.Value is ResourceDictionary dictionary && theme.Key is not "HighContrast" && dictionary.ContainsKey(PrimaryKey))
            {
                WriteTheme(colors, dictionary);
            }
        }

        foreach (var merged in target.MergedDictionaries)
        {
            Write(colors, merged);
        }
    }

    /// <summary>Copies the accent colors to one theme.</summary>
    /// <param name="colors">The dictionary with the new colors.</param>
    /// <param name="theme">The theme to change.</param>
    private static void WriteTheme(ResourceDictionary colors, ResourceDictionary theme)
    {
        foreach (var keys in Brushes)
        {
            if (!colors.TryGetValue(keys[0], out var value) || value is not Color color)
            {
                continue;
            }

            // WinUI rejects new values in a dictionary that comes from a file.
            if (theme.Source is null)
            {
                theme[keys[0]] = color;
            }

            for (var index = 1; index < keys.Length; index++)
            {
                if (theme.TryGetValue(keys[index], out var resource) && resource is SolidColorBrush brush)
                {
                    brush.Color = color;
                }
            }
        }
    }
}
