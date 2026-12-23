// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Checks the choices of <see cref="ThemeSwitcher"/>.</summary>
public sealed class ThemeSwitcherTests
{
    /// <summary>A choice is read from a value or its name, and anything else follows the system.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected choice.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ThemeChoice.Dark, ThemeChoice.Dark)]
    [Arguments("light", ThemeChoice.Light)]
    [Arguments("99", ThemeChoice.System)]
    [Arguments("other", ThemeChoice.System)]
    [Arguments(null, ThemeChoice.System)]
    public async Task ParseChoice_ReturnsAKnownChoice(object? value, ThemeChoice expected) =>
        await Assert.That(ThemeSwitcher.ParseChoice(value)).IsEqualTo(expected);
}
