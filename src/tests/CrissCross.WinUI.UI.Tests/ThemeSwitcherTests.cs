// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="ThemeSwitcher"/> reads and maps themes.</summary>
public sealed class ThemeSwitcherTests
{
    /// <summary>A choice can be a value or text, and anything else means the system theme.</summary>
    /// <param name="value">The request.</param>
    /// <param name="expected">The expected choice.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ThemeChoice.Dark, ThemeChoice.Dark)]
    [Arguments("Light", ThemeChoice.Light)]
    [Arguments("highcontrast", ThemeChoice.HighContrast)]
    [Arguments("unknown", ThemeChoice.System)]
    [Arguments("", ThemeChoice.System)]
    [Arguments(null, ThemeChoice.System)]
    [Arguments("99", ThemeChoice.System)]
    public async Task ParseChoice_ReadsValuesAndText(object? value, ThemeChoice expected) =>
        await Assert.That(ThemeSwitcher.ParseChoice(value)).IsEqualTo(expected);

    /// <summary>Only dark and high contrast have a theme of their own.</summary>
    /// <param name="choice">The choice.</param>
    /// <param name="expected">The expected theme.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ThemeChoice.Dark, ApplicationTheme.Dark)]
    [Arguments(ThemeChoice.HighContrast, ApplicationTheme.HighContrast)]
    [Arguments(ThemeChoice.Light, ApplicationTheme.Light)]
    [Arguments(ThemeChoice.System, ApplicationTheme.Light)]
    public async Task ToApplicationTheme_MapsTheChoice(ThemeChoice choice, ApplicationTheme expected) =>
        await Assert.That(ThemeSwitcher.ToApplicationTheme(choice)).IsEqualTo(expected);

    /// <summary>Only dark and high contrast have a choice of their own.</summary>
    /// <param name="theme">The theme.</param>
    /// <param name="expected">The expected choice.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ApplicationTheme.Dark, ThemeChoice.Dark)]
    [Arguments(ApplicationTheme.HighContrast, ThemeChoice.HighContrast)]
    [Arguments(ApplicationTheme.Light, ThemeChoice.Light)]
    [Arguments(ApplicationTheme.Unknown, ThemeChoice.Light)]
    public async Task ToThemeChoice_MapsTheTheme(ApplicationTheme theme, ThemeChoice expected) =>
        await Assert.That(ThemeSwitcher.ToThemeChoice(theme)).IsEqualTo(expected);

    /// <summary>The switcher shows the theme of Windows before the first choice.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SystemChoice_IsReadWhenTheSwitcherLoads()
    {
        var choice = ThemeChoice.System;
        await WinUiThread.Run(async () =>
        {
            var switcher = new ThemeSwitcher { ThemeService = new TestThemeService() };
            await TestWindow.Show(switcher, () => choice = switcher.SystemChoice);
        });

        await Assert.That(choice).IsEqualTo(ThemeChoice.Dark);
    }

    /// <summary>A value from the application is kept.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SystemChoice_KeepsTheValueOfTheApplication()
    {
        var choice = ThemeChoice.System;
        await WinUiThread.Run(async () =>
        {
            var switcher = new ThemeSwitcher { ThemeService = new TestThemeService(), SystemChoice = ThemeChoice.HighContrast };
            await TestWindow.Show(switcher, () => choice = switcher.SystemChoice);
        });

        await Assert.That(choice).IsEqualTo(ThemeChoice.HighContrast);
    }
}
