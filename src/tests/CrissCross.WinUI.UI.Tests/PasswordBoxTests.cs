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

/// <summary>Checks the rules of <see cref="PasswordBox"/>.</summary>
public sealed class PasswordBoxTests
{
    /// <summary>The text is the password when it is revealed, or else one mask character for each of its characters.</summary>
    /// <param name="password">The password.</param>
    /// <param name="isRevealed">Whether the password is shown.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("pass", false, "****")]
    [Arguments("pass", true, "pass")]
    [Arguments("", false, "")]
    [Arguments("", true, "")]
    [Arguments(null, false, "")]
    [Arguments(null, true, "")]
    public async Task GetDisplayText_HidesThePassword(string? password, bool isRevealed, string expected) =>
        await Assert.That(PasswordBox.GetDisplayText(password, '*', isRevealed)).IsEqualTo(expected);
}
