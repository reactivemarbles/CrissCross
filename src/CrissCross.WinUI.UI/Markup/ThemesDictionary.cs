// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>Loads the colors and brushes of the light, dark and high contrast themes.</summary>
/// <remarks>
/// WinUI selects the resources of an element by its theme, so this dictionary always holds every theme.
/// <see cref="Theme"/> only decides which one the application starts with, or forces the high contrast colors.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("ThemesDictionary: {Theme}")]
public partial class ThemesDictionary : ResourceDictionary
{
    /// <summary>The WinUI key of the dark theme. WinUI also uses it when a theme has no dictionary.</summary>
    private const string DarkKey = "Default";

    /// <summary>The WinUI key of the light theme.</summary>
    private const string LightKey = "Light";

    /// <summary>The WinUI key of the theme used while Windows is in high contrast mode.</summary>
    private const string HighContrastKey = "HighContrast";

    /// <summary>The theme this dictionary was asked for.</summary>
    private ApplicationTheme _theme;

    /// <summary>Initializes a new instance of the <see cref="ThemesDictionary"/> class for the Windows theme.</summary>
    public ThemesDictionary() => Load(ApplicationThemeManager.GetApplicationTheme(SystemThemeManager.GetCachedSystemTheme()));

    /// <summary>Gets or sets the application theme.</summary>
    public ApplicationTheme Theme
    {
        get => _theme;
        set
        {
            if (value == ApplicationTheme.Unknown || value == _theme)
            {
                return;
            }

            Load(value);
        }
    }

    /// <summary>Finds the file with the colors of a high contrast theme.</summary>
    /// <param name="systemTheme">The Windows theme.</param>
    /// <returns>The file name without its extension.</returns>
    internal static string GetHighContrastThemeName(SystemTheme systemTheme) => systemTheme switch
    {
        SystemTheme.HC1 => "HC1",
        SystemTheme.HC2 => "HC2",
        SystemTheme.HCWhite => "HCWhite",
        _ => "HCBlack",
    };

    /// <summary>Creates the dictionary of one theme file.</summary>
    /// <param name="themeName">The file name without its extension.</param>
    /// <returns>A dictionary around the file. WinUI does not let the accent colors replace values in the file itself.</returns>
    private static ResourceDictionary Create(string themeName)
    {
        var theme = new ResourceDictionary();
        theme.MergedDictionaries.Add(new() { Source = LibraryResources.GetThemeUri(themeName) });
        return theme;
    }

    /// <summary>Fills the three theme slots. A forced high contrast theme takes all of them.</summary>
    /// <param name="theme">The theme to load.</param>
    private void Load(ApplicationTheme theme)
    {
        var usesHighContrast = _theme == ApplicationTheme.HighContrast;
        var isFirstLoad = _theme == ApplicationTheme.Unknown;
        _theme = theme;
        var isHighContrast = theme == ApplicationTheme.HighContrast;
        if (!isFirstLoad && !isHighContrast && !usesHighContrast)
        {
            return;
        }

        var highContrast = GetHighContrastThemeName(SystemThemeManager.GetCachedSystemTheme());
        ThemeDictionaries[DarkKey] = Create(isHighContrast ? highContrast : "Dark");
        ThemeDictionaries[LightKey] = Create(isHighContrast ? highContrast : "Light");
        ThemeDictionaries[HighContrastKey] = Create(highContrast);
    }
}
