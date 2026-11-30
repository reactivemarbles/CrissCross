// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Markup;
#else
namespace CrissCross.WPF.UI.Markup;
#endif

/// <summary>Loads the built-in resources for a light, dark or high-contrast WPF theme.</summary>
/// <example>
/// <code lang="xml">
/// &lt;Application
///     xmlns:ui="https://github.com/reactivemarbles/CrissCross.ui"&gt;
///     &lt;Application.Resources&gt;
///         &lt;ResourceDictionary&gt;
///             &lt;ResourceDictionary.MergedDictionaries&gt;
///                 &lt;ui:ThemesDictionary Theme = "Dark" /&gt;
///             &lt;/ResourceDictionary.MergedDictionaries&gt;
///         &lt;/ResourceDictionary&gt;
///     &lt;/Application.Resources&gt;
/// &lt;/Application&gt;
/// </code>
/// </example>
[Localizability(LocalizationCategory.Ignore)]
[Ambient]
[UsableDuringInitialization(true)]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ThemesDictionary : ResourceDictionary
{
    /// <summary>Initializes a new instance of the <see cref="ThemesDictionary"/> class.</summary>
    public ThemesDictionary() => SetSourceBasedOnSelectedTheme(GetSystemApplicationTheme());

    /// <summary>Gets or sets the application theme.</summary>
    /// <remarks>Reading this property reports the Windows theme. Setting it loads resources for the requested theme.</remarks>
    public ApplicationTheme Theme
    {
        get => GetSystemApplicationTheme();
        set => SetSourceBasedOnSelectedTheme(value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Maps the current Windows theme to a packaged application theme.</summary>
    /// <returns>The dark or high-contrast theme when Windows uses one; otherwise, the light theme.</returns>
    private static ApplicationTheme GetSystemApplicationTheme() =>
        ApplicationThemeManager.GetSystemTheme() switch
        {
            SystemTheme.Dark or SystemTheme.Glow or SystemTheme.CapturedMotion => ApplicationTheme.Dark,
            SystemTheme.HCBlack or SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCWhite =>
                ApplicationTheme.HighContrast,
            _ => ApplicationTheme.Light,
        };

    /// <summary>Resolves the closest packaged high-contrast palette for the current system theme.</summary>
    /// <returns>The packaged high-contrast resource name without its extension.</returns>
    private static string GetHighContrastThemeName() =>
        SystemThemeManager.GetCachedSystemTheme() switch
        {
            SystemTheme.HC1 => "HC1",
            SystemTheme.HC2 => "HC2",
            SystemTheme.HCWhite => "HCWhite",
            _ => "HCBlack",
        };

    /// <summary>Sets the resource dictionary source to the requested packaged theme.</summary>
    /// <param name="selectedApplicationTheme">The requested theme, or <see langword="null"/> to use the light theme.</param>
    private void SetSourceBasedOnSelectedTheme(ApplicationTheme? selectedApplicationTheme)
    {
        var themeName = selectedApplicationTheme switch
        {
            ApplicationTheme.Dark => "Dark",
            ApplicationTheme.HighContrast => GetHighContrastThemeName(),
            _ => "Light",
        };

        Source = new($"{ApplicationThemeManager.ThemesDictionaryPath}{themeName}.xaml", UriKind.Absolute);
    }
}
