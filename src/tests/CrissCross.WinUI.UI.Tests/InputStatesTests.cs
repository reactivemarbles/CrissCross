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

/// <summary>Checks the states of <see cref="InputStates"/>.</summary>
public sealed class InputStatesTests
{
    /// <summary>Disabled wins over focus, and focus wins over the pointer.</summary>
    /// <param name="isEnabled">Whether the control is enabled.</param>
    /// <param name="isFocused">Whether the input has the focus.</param>
    /// <param name="isPointerOver">Whether the pointer is over the control.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, false, false, "Normal")]
    [Arguments(true, false, true, "PointerOver")]
    [Arguments(true, true, false, "Focused")]
    [Arguments(true, true, true, "Focused")]
    [Arguments(false, false, false, "Disabled")]
    [Arguments(false, true, true, "Disabled")]
    public async Task GetState_FitsTheInput(bool isEnabled, bool isFocused, bool isPointerOver, string expected) =>
        await Assert.That(InputStates.GetState(isEnabled, isFocused, isPointerOver)).IsEqualTo(expected);
}
