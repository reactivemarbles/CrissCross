// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the theme of the operating system is found and sorted into light, dark and high contrast.</summary>
public sealed class SystemThemeManagerTests
{
    /// <summary>Checks every detected theme is in exactly one group, and an unknown one is in none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EveryTheme_IsInOneGroup()
    {
        foreach (var theme in Enum.GetValues<SystemTheme>())
        {
            var groups = Convert.ToInt32(SystemThemeManager.IsLight(theme)) + Convert.ToInt32(SystemThemeManager.IsDark(theme)) + Convert.ToInt32(SystemThemeManager.IsHighContrast(theme));
            await Assert.That(groups).IsEqualTo(theme is SystemTheme.Unknown or SystemTheme.Custom ? 0 : 1);
        }
    }

    /// <summary>Checks the stored theme is a detected one, and the shortcuts use it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StoredTheme_IsDetected()
    {
        SystemThemeManager.UpdateSystemThemeCache();
        var theme = SystemThemeManager.GetSystemTheme();
        await Assert.That(theme is SystemTheme.Light or SystemTheme.Dark).IsTrue();
        await Assert.That(SystemThemeManager.IsLight()).IsEqualTo(theme == SystemTheme.Light);
        await Assert.That(SystemThemeManager.IsDark()).IsEqualTo(theme == SystemTheme.Dark);
        await Assert.That(SystemThemeManager.IsHighContrast()).IsFalse();
    }

    /// <summary>Checks the name of a GTK theme decides the theme on Linux.</summary>
    /// <param name="name">The name.</param>
    /// <param name="expected">The theme.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, SystemTheme.Light)]
    [Arguments("", SystemTheme.Light)]
    [Arguments("Adwaita", SystemTheme.Light)]
    [Arguments("Adwaita:dark", SystemTheme.Dark)]
    [Arguments("Yaru-Dark", SystemTheme.Dark)]
    public async Task GtkTheme_DecidesTheTheme(string? name, SystemTheme expected) =>
        await Assert.That(SystemThemeManager.FromGtkTheme(name)).IsEqualTo(expected);

    /// <summary>Checks only a setting of zero turns the dark theme on in Windows.</summary>
    /// <param name="setting">The setting.</param>
    /// <param name="expected">The theme.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, SystemTheme.Light)]
    [Arguments(0, SystemTheme.Dark)]
    [Arguments(1, SystemTheme.Light)]
    [Arguments("0", SystemTheme.Light)]
    public async Task WindowsSetting_DecidesTheTheme(object? setting, SystemTheme expected) =>
        await Assert.That(SystemThemeManager.FromWindowsSetting(setting)).IsEqualTo(expected);
}
