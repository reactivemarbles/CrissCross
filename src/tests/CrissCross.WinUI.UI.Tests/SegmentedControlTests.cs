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

/// <summary>Checks the rules of <see cref="SegmentedControl"/>.</summary>
public sealed class SegmentedControlTests
{
    /// <summary>A segment is selected when its key is the selected key, with the same case.</summary>
    /// <param name="selectedKey">The selected key.</param>
    /// <param name="expected">Whether the segment is selected.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("day", true)]
    [Arguments("Day", false)]
    [Arguments("week", false)]
    [Arguments(null, false)]
    public async Task IsSelected_ComparesTheKey(string? selectedKey, bool expected) =>
        await Assert.That(SegmentedControl.IsSelected(new SegmentItem("day", "Day"), selectedKey)).IsEqualTo(expected);

    /// <summary>An item that is not a segment is never selected.</summary>
    /// <param name="item">The item.</param>
    /// <param name="selectedKey">The selected key.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("day", "day")]
    [Arguments(null, "day")]
    [Arguments(null, null)]
    public async Task IsSelected_IgnoresOtherItems(object? item, string? selectedKey) =>
        await Assert.That(SegmentedControl.IsSelected(item, selectedKey)).IsFalse();
}
