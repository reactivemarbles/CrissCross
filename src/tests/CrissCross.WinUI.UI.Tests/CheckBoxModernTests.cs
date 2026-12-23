// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="CheckBoxModern"/>.</summary>
public sealed class CheckBoxModernTests
{
    /// <summary>A check wins over the disabled state, and the disabled state wins over the pointer.</summary>
    /// <param name="isChecked">Whether the box is checked.</param>
    /// <param name="isEnabled">Whether the box accepts input.</param>
    /// <param name="isPointerOver">Whether the pointer is over the box.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, true, false, "Normal")]
    [Arguments(false, true, true, "PointerOver")]
    [Arguments(false, false, false, "Disabled")]
    [Arguments(false, false, true, "Disabled")]
    [Arguments(true, true, false, "Checked")]
    [Arguments(true, true, true, "Checked")]
    [Arguments(true, false, true, "Checked")]
    public async Task GetState_FitsTheBox(bool isChecked, bool isEnabled, bool isPointerOver, string expected) =>
        await Assert.That(CheckBoxModern.GetState(isChecked, isEnabled, isPointerOver)).IsEqualTo(expected);

    /// <summary>Every icon has its own character.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetIcon_IsDifferentForEveryIcon()
    {
        var characters = Array.FindAll(Array.ConvertAll(Enum.GetValues<Icons>(), CheckBoxModern.GetIcon), static character => character.Length > 0);

        await Assert.That(characters.Length).IsGreaterThan(0);
        await Assert.That(new HashSet<string>(characters).Count).IsEqualTo(characters.Length);
    }

    /// <summary>The common icons have the characters of the Wingdings 2 font.</summary>
    /// <param name="icon">The icon.</param>
    /// <param name="expected">The expected character.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Icons.Tick, "P")]
    [Arguments(Icons.Cross, "O")]
    [Arguments((Icons)(-1), "")]
    public async Task GetIcon_ReturnsTheFontCharacter(Icons icon, string expected) => await Assert.That(CheckBoxModern.GetIcon(icon)).IsEqualTo(expected);
}
