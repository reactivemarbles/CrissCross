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
