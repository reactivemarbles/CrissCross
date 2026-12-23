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

/// <summary>Checks the text and the states of <see cref="TimePicker"/>.</summary>
public sealed class TimePickerTests
{
    /// <summary>The 12-hour clock starts each half of the day at 12.</summary>
    /// <param name="hours">The hours.</param>
    /// <param name="minutes">The minutes.</param>
    /// <param name="clock">The clock system.</param>
    /// <param name="hour">The expected hour text.</param>
    /// <param name="minute">The expected minute text.</param>
    /// <param name="period">The expected half of the day.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 0, ClockIdentifier.Clock12Hour, "12", "00", "AM")]
    [Arguments(1, 5, ClockIdentifier.Clock12Hour, "1", "05", "AM")]
    [Arguments(11, 59, ClockIdentifier.Clock12Hour, "11", "59", "AM")]
    [Arguments(12, 0, ClockIdentifier.Clock12Hour, "12", "00", "PM")]
    [Arguments(23, 30, ClockIdentifier.Clock12Hour, "11", "30", "PM")]
    [Arguments(0, 0, ClockIdentifier.Clock24Hour, "0", "00", "AM")]
    [Arguments(12, 5, ClockIdentifier.Clock24Hour, "12", "05", "PM")]
    [Arguments(23, 30, ClockIdentifier.Clock24Hour, "23", "30", "PM")]
    public async Task Format_FollowsTheClock(int hours, int minutes, ClockIdentifier clock, string hour, string minute, string period) =>
        await Assert.That(TimePicker.Format(new(hours, minutes, 0), clock)).IsEqualTo((hour, minute, period));

    /// <summary>Without a time, the columns show their names.</summary>
    /// <param name="clock">The clock system.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ClockIdentifier.Clock12Hour)]
    [Arguments(ClockIdentifier.Clock24Hour)]
    public async Task Format_WithoutATime_NamesTheColumns(ClockIdentifier clock) =>
        await Assert.That(TimePicker.Format(null, clock)).IsEqualTo(("hour", "minute", "AM"));

    /// <summary>The names are those of the system clocks.</summary>
    /// <param name="clock">The clock system.</param>
    /// <param name="expected">The expected name.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ClockIdentifier.Clock12Hour, "12HourClock")]
    [Arguments(ClockIdentifier.Clock24Hour, "24HourClock")]
    public async Task GetSystemClock_NamesTheClock(ClockIdentifier clock, string expected) =>
        await Assert.That(TimePicker.GetSystemClock(clock)).IsEqualTo(expected);

    /// <summary>The list accepts steps from 1 to 59 minutes.</summary>
    /// <param name="increment">The requested step.</param>
    /// <param name="expected">The expected step.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-5, 1)]
    [Arguments(0, 1)]
    [Arguments(1, 1)]
    [Arguments(15, 15)]
    [Arguments(59, 59)]
    [Arguments(60, 59)]
    public async Task LimitIncrement_KeepsTheStepInRange(int increment, int expected) =>
        await Assert.That(TimePicker.LimitIncrement(increment)).IsEqualTo(expected);

    /// <summary>A disabled button ignores input, and a press wins over the pointer.</summary>
    /// <param name="isEnabled">Whether the button accepts input.</param>
    /// <param name="isPressed">Whether the button is down.</param>
    /// <param name="isPointerOver">Whether the pointer is over the button.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, false, false, "Normal")]
    [Arguments(true, false, true, "PointerOver")]
    [Arguments(true, true, false, "Pressed")]
    [Arguments(true, true, true, "Pressed")]
    [Arguments(false, false, false, "Disabled")]
    [Arguments(false, true, true, "Disabled")]
    public async Task GetCommonState_FollowsTheInput(bool isEnabled, bool isPressed, bool isPointerOver, string expected) =>
        await Assert.That(TimePicker.GetCommonState(isEnabled, isPressed, isPointerOver)).IsEqualTo(expected);

    /// <summary>The time follows the selection and keeps the last time when the selection is empty.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Time_KeepsTheLastSelection()
    {
        var expected = TimeSpan.FromHours(1);
        var time = await WinUiThread.Run(() =>
        {
            var picker = new TimePicker { SelectedTime = expected };
            picker.SelectedTime = null;
            return picker.Time;
        });

        await Assert.That(time).IsEqualTo(expected);
    }
}
