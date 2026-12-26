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

/// <summary>Checks the rules of <see cref="CommandButton"/>.</summary>
public sealed class CommandButtonTests
{
    /// <summary>A state shows its own content, or the normal content when it has none.</summary>
    /// <param name="state">The state.</param>
    /// <param name="executing">The content for a running command.</param>
    /// <param name="error">The content for a failed command.</param>
    /// <param name="expected">The expected content.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(CommandButtonState.Idle, "Saving", "Failed", "Save")]
    [Arguments(CommandButtonState.Executing, "Saving", "Failed", "Saving")]
    [Arguments(CommandButtonState.Executing, null, "Failed", "Save")]
    [Arguments(CommandButtonState.Succeeded, "Saving", "Failed", "Save")]
    [Arguments(CommandButtonState.Failed, "Saving", "Failed", "Failed")]
    [Arguments(CommandButtonState.Failed, "Saving", null, "Save")]
    public async Task SelectContent_FitsTheState(CommandButtonState state, string? executing, string? error, string expected) =>
        await Assert.That(CommandButton.SelectContent(state, "Save", executing, error)).IsEqualTo(expected);
}
