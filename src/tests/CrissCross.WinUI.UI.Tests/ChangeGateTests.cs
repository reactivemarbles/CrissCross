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

/// <summary>Checks that <see cref="ChangeGate"/> admits one change at a time.</summary>
public sealed class ChangeGateTests
{
    /// <summary>A second change must wait until the first one ends.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TryEnter_AdmitsOneChange()
    {
        var gate = new ChangeGate();
        await Assert.That(gate.IsRunning).IsFalse();

        await Assert.That(gate.TryEnter()).IsTrue();
        await Assert.That(gate.IsRunning).IsTrue();
        await Assert.That(gate.TryEnter()).IsFalse();
        await Assert.That(gate.IsRunning).IsTrue();

        gate.Exit();
        await Assert.That(gate.IsRunning).IsFalse();
        await Assert.That(gate.TryEnter()).IsTrue();
    }
}
