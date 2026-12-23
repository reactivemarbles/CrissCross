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

/// <summary>Checks the group of a <see cref="TreeGridHeader"/>.</summary>
public sealed class TreeGridHeaderTests
{
    /// <summary>A header keeps its group. Without one, it uses the trimmed, lowercase title.</summary>
    /// <param name="group">The current group.</param>
    /// <param name="title">The new title.</param>
    /// <param name="expected">The expected group.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("Size", "Name", "Size")]
    [Arguments(null, " Full NAME ", "full name")]
    [Arguments("", "Name", "name")]
    [Arguments("", "", "")]
    [Arguments(null, null, "")]
    public async Task GetGroup_FallsBackToTheTitle(string? group, string? title, string expected) =>
        await Assert.That(TreeGridHeader.GetGroup(group, title)).IsEqualTo(expected);
}
