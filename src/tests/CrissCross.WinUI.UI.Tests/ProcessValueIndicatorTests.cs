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

/// <summary>Checks the states of <see cref="ProcessValueIndicator"/>.</summary>
public sealed class ProcessValueIndicatorTests
{
    /// <summary>A value that cannot be trusted goes before an alarm.</summary>
    /// <param name="status">The status.</param>
    /// <param name="isAlarm">Whether the value is in alarm.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ProcessValueStatus.Normal, false, "Normal")]
    [Arguments(ProcessValueStatus.LowAlarm, true, "Alarm")]
    [Arguments(ProcessValueStatus.HighAlarm, true, "Alarm")]
    [Arguments(ProcessValueStatus.BadQuality, false, "BadQuality")]
    [Arguments(ProcessValueStatus.BadQuality, true, "BadQuality")]
    [Arguments(ProcessValueStatus.InvalidConfiguration, false, "InvalidConfiguration")]
    [Arguments(ProcessValueStatus.InvalidConfiguration, true, "InvalidConfiguration")]
    public async Task GetStatusState_PutsBadDataFirst(ProcessValueStatus status, bool isAlarm, string expected) =>
        await Assert.That(await WinUiThread.Run(() => ProcessValueIndicator.GetStatusState(status, isAlarm))).IsEqualTo(expected);
}
