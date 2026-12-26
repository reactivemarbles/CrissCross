// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which colors a <see cref="ThemesDictionary"/> loads.</summary>
public sealed class ThemesDictionaryTests
{
    /// <summary>The dark theme resource key.</summary>
    private const string DefaultThemeKey = "Default";

    /// <summary>The light theme resource key.</summary>
    private const string LightThemeKey = "Light";

    /// <summary>Switching between normal themes retains resources and ignores an unknown theme.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Theme_NormalTransitions_RetainResourceDictionaries()
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var dictionary = new ThemesDictionary { Theme = ApplicationTheme.Light };
            var dark = dictionary.ThemeDictionaries[DefaultThemeKey];
            var light = dictionary.ThemeDictionaries[LightThemeKey];
            dictionary.Theme = ApplicationTheme.Dark;
            await Assert.That(dictionary.Theme).IsEqualTo(ApplicationTheme.Dark);
            await Assert.That(dictionary.ThemeDictionaries[DefaultThemeKey]).IsSameReferenceAs(dark);
            await Assert.That(dictionary.ThemeDictionaries[LightThemeKey]).IsSameReferenceAs(light);
            dictionary.Theme = ApplicationTheme.Unknown;
            dictionary.Theme = ApplicationTheme.Dark;
            await Assert.That(dictionary.Theme).IsEqualTo(ApplicationTheme.Dark);
            await Assert.That(dictionary.ThemeDictionaries[DefaultThemeKey]).IsSameReferenceAs(dark);
            finalStateMatches = ReferenceEquals(dictionary.ThemeDictionaries[LightThemeKey], light);
        });

        await Assert.That(finalStateMatches).IsTrue();
    }

    /// <summary>Forced high contrast replaces both normal theme resources and leaving it restores their distinct files.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Theme_HighContrastTransitions_ReloadResourceDictionaries()
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var dictionary = new ThemesDictionary { Theme = ApplicationTheme.Light };
            var normal = dictionary.ThemeDictionaries[DefaultThemeKey];
            dictionary.Theme = ApplicationTheme.HighContrast;
            var highContrast = dictionary.ThemeDictionaries[DefaultThemeKey];
            await Assert.That(highContrast).IsNotSameReferenceAs(normal);
            var dark = (Microsoft.UI.Xaml.ResourceDictionary)highContrast;
            var light = (Microsoft.UI.Xaml.ResourceDictionary)dictionary.ThemeDictionaries[LightThemeKey];
            await Assert.That(dark.MergedDictionaries[0].Source).IsEqualTo(light.MergedDictionaries[0].Source);
            dictionary.Theme = ApplicationTheme.Light;
            await Assert.That(dictionary.ThemeDictionaries[DefaultThemeKey]).IsNotSameReferenceAs(highContrast);
            dark = (Microsoft.UI.Xaml.ResourceDictionary)dictionary.ThemeDictionaries[DefaultThemeKey];
            light = (Microsoft.UI.Xaml.ResourceDictionary)dictionary.ThemeDictionaries[LightThemeKey];
            finalStateMatches = dark.MergedDictionaries[0].Source != light.MergedDictionaries[0].Source;
        });

        await Assert.That(finalStateMatches).IsTrue();
    }

    /// <summary>Each high contrast theme has its own file. Black is used for all other themes.</summary>
    /// <param name="theme">The Windows theme.</param>
    /// <param name="expected">The expected file.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(SystemTheme.HC1, "HC1")]
    [Arguments(SystemTheme.HC2, "HC2")]
    [Arguments(SystemTheme.HCWhite, "HCWhite")]
    [Arguments(SystemTheme.HCBlack, "HCBlack")]
    [Arguments(SystemTheme.Light, "HCBlack")]
    [Arguments(SystemTheme.Unknown, "HCBlack")]
    public async Task GetHighContrastThemeName_FollowsWindows(SystemTheme theme, string expected) =>
        await Assert.That(ThemesDictionary.GetHighContrastThemeName(theme)).IsEqualTo(expected);
}
