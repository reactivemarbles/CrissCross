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

/// <summary>Checks which style the check box columns of a <see cref="DataGrid"/> use.</summary>
public sealed class DataGridTests
{
    /// <summary>A column follows the shared style until it gets a style of its own.</summary>
    /// <param name="current">The style of the column.</param>
    /// <param name="previousShared">The previous shared style.</param>
    /// <param name="shared">The shared style.</param>
    /// <param name="expected">The expected style.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null, null, "shared", "shared")]
    [Arguments("old", "old", "shared", "shared")]
    [Arguments("old", "old", null, null)]
    [Arguments("own", "old", "shared", "own")]
    [Arguments("own", null, "shared", "own")]
    public async Task ChooseStyle_KeepsAnOwnStyle(string? current, string? previousShared, string? shared, string? expected) =>
        await Assert.That(DataGrid.ChooseStyle(current, previousShared, shared)).IsEqualTo(expected);
}
