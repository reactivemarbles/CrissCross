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

/// <summary>Checks the rules of <see cref="ToggleSwitch"/>.</summary>
public sealed class ToggleSwitchTests
{
    /// <summary>The shared content wins. Without it, the position selects the content.</summary>
    /// <param name="content">The content for both positions.</param>
    /// <param name="isChecked">The position.</param>
    /// <param name="expected">The expected content.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("Wi-Fi", true, "Wi-Fi")]
    [Arguments("Wi-Fi", false, "Wi-Fi")]
    [Arguments(null, true, "On")]
    [Arguments(null, false, "Off")]
    [Arguments("", true, "On")]
    [Arguments("", false, "Off")]
    [Arguments(null, null, null)]
    [Arguments("Wi-Fi", null, "Wi-Fi")]
    public async Task SelectContent_PrefersTheSharedContent(string? content, bool? isChecked, string? expected) =>
        await Assert.That(ToggleSwitch.SelectContent(content, "On", "Off", isChecked)).IsEqualTo(expected);

    /// <summary>Only missing content and empty text count as empty.</summary>
    /// <param name="content">The content.</param>
    /// <param name="expected">Whether it is empty.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null, true)]
    [Arguments("", true)]
    [Arguments(" ", false)]
    [Arguments(0, false)]
    public async Task IsEmpty_FindsMissingContent(object? content, bool expected) => await Assert.That(ToggleSwitch.IsEmpty(content)).IsEqualTo(expected);
}
