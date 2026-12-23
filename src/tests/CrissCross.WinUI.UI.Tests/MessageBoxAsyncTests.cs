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

/// <summary>Checks the results of a <see cref="MessageBoxAsync"/>.</summary>
public sealed class MessageBoxAsyncTests
{
    /// <summary>Each custom button has a result of its own.</summary>
    /// <param name="index">The position of the button.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, CustomMessageBoxResult.Custom0)]
    [Arguments(5, CustomMessageBoxResult.Custom5)]
    [Arguments(MessageBoxAsync.MaximumCustomButtons - 1, CustomMessageBoxResult.Custom9)]
    public async Task GetCustomResult_FollowsThePosition(int index, CustomMessageBoxResult expected) =>
        await Assert.That(MessageBoxAsync.GetCustomResult(index)).IsEqualTo(expected);
}
