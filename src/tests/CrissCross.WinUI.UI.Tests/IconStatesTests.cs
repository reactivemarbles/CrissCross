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

/// <summary>Checks the states of <see cref="IconStates"/>.</summary>
public sealed class IconStatesTests
{
    /// <summary>The state tells whether there is an icon and whether it needs a margin.</summary>
    /// <param name="icon">The icon.</param>
    /// <param name="content">The content.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null, "Save", "NoIcon")]
    [Arguments(null, null, "NoIcon")]
    [Arguments("icon", "Save", "IconAndContent")]
    [Arguments("icon", 0, "IconAndContent")]
    [Arguments("icon", null, "IconOnly")]
    [Arguments("icon", "", "IconOnly")]
    public async Task GetState_FitsTheContent(object? icon, object? content, string expected) =>
        await Assert.That(IconStates.GetState(icon, content)).IsEqualTo(expected);
}
