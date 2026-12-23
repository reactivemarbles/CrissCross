// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the date and time rules of <see cref="DateTimePicker"/>.</summary>
public sealed class DateTimePickerTests
{
    /// <summary>Only a time that has passed today moves to the next whole hour.</summary>
    /// <param name="day">The selected day.</param>
    /// <param name="time">The selected time.</param>
    /// <param name="now">The current local time.</param>
    /// <param name="expected">The expected date and time.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("2024-05-10", "08:00", "2024-05-10T09:30:00", "2024-05-10T10:00:00")]
    [Arguments("2024-05-10", "09:30", "2024-05-10T09:30:00", "2024-05-10T09:30:00")]
    [Arguments("2024-05-10", "09:30", "2024-05-10T09:30:01", "2024-05-10T10:00:00")]
    [Arguments("2024-05-10", "18:45", "2024-05-10T09:30:00", "2024-05-10T18:45:00")]
    [Arguments("2024-05-09", "08:00", "2024-05-10T09:30:00", "2024-05-09T08:00:00")]
    [Arguments("2024-05-11", "08:00", "2024-05-10T09:30:00", "2024-05-11T08:00:00")]
    [Arguments("2024-12-31", "08:00", "2024-12-31T23:15:00", "2025-01-01T00:00:00")]
    public async Task Combine_MovesAPassedTimeToTheNextHour(string day, string time, string now, string expected) =>
        await Assert.That(DateTimePicker.Combine(ParseDay(day), ParseTime(time), ParseDate(now))).IsEqualTo(ParseDate(expected));

    /// <summary>The lists show steps of five minutes, so the minutes between two steps count as shown.</summary>
    /// <param name="selection">The selected local time.</param>
    /// <param name="day">The day in the calendar.</param>
    /// <param name="time">The time in the lists.</param>
    /// <param name="expected">Whether the parts show the selection.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("2024-05-10T09:30:00", "2024-05-10", "09:30", true)]
    [Arguments("2024-05-10T09:34:59", "2024-05-10", "09:30", true)]
    [Arguments("2024-05-10T09:35:00", "2024-05-10", "09:30", false)]
    [Arguments("2024-05-10T10:30:00", "2024-05-10", "09:30", false)]
    [Arguments("2024-05-10T09:30:00", "2024-05-11", "09:30", false)]
    public async Task IsShown_ComparesTheDayTheHourAndTheStep(string selection, string day, string time, bool expected) =>
        await Assert.That(DateTimePicker.IsShown(ParseDate(selection), ParseDay(day), ParseTime(time))).IsEqualTo(expected);

    /// <summary>The offset follows daylight saving time of the zone.</summary>
    /// <param name="local">The local time.</param>
    /// <param name="hours">The expected offset in hours.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("2024-01-10T09:30:00", 0)]
    [Arguments("2024-07-10T09:30:00", 1)]
    public async Task ToOffset_UsesTheZone(string local, int hours)
    {
        var date = DateTimePicker.ToOffset(ParseDate(local), TimeZoneInfo.FindSystemTimeZoneById("Europe/London"));

        await Assert.That(date.DateTime).IsEqualTo(ParseDate(local));
        await Assert.That(date.Offset).IsEqualTo(TimeSpan.FromHours(hours));
    }

    /// <summary>A date moves to the nearest limit, and the start wins in a reversed range.</summary>
    /// <param name="date">The day of the date.</param>
    /// <param name="start">The day of the start.</param>
    /// <param name="end">The day of the end.</param>
    /// <param name="expected">The expected day.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(15, 10, 20, 15)]
    [Arguments(10, 10, 20, 10)]
    [Arguments(20, 10, 20, 20)]
    [Arguments(5, 10, 20, 10)]
    [Arguments(25, 10, 20, 20)]
    [Arguments(25, 20, 10, 20)]
    [Arguments(15, 20, 10, 20)]
    [Arguments(5, 20, 10, 20)]
    public async Task Limit_KeepsTheDateInTheRange(int date, int start, int end, int expected) =>
        await Assert.That(DateTimePicker.Limit(ToDate(date), ToDate(start), ToDate(end))).IsEqualTo(ToDate(expected));

    /// <summary>The picker keeps its selection in the range, and moves an early end to the start.</summary>
    /// <param name="start">The day of the start.</param>
    /// <param name="end">The day of the end.</param>
    /// <param name="selected">The selected day.</param>
    /// <param name="expectedEnd">The expected day of the end.</param>
    /// <param name="expected">The expected selected day.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(10, 20, 15, 20, 15)]
    [Arguments(10, 20, 25, 20, 20)]
    [Arguments(10, 20, 5, 20, 10)]
    [Arguments(20, 10, 15, 20, 20)]
    public async Task SelectedDate_StaysInTheRange(int start, int end, int selected, int expectedEnd, int expected)
    {
        var (shownEnd, shown) = await WinUiThread.Run(() =>
        {
            var picker = new DateTimePicker { DisplayDateStart = ToDate(start), DisplayDateEnd = ToDate(end), SelectedDate = ToDate(selected) };
            return (picker.DisplayDateEnd, picker.SelectedDate);
        });

        await Assert.That(shownEnd).IsEqualTo(ToDate(expectedEnd));
        await Assert.That(shown).IsEqualTo(ToDate(expected));
    }

    /// <summary>Reads a day.</summary>
    /// <param name="text">The day in ISO form.</param>
    /// <returns>The day.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DateOnly ParseDay(string text) => DateOnly.Parse(text, CultureInfo.InvariantCulture);

    /// <summary>Reads a time.</summary>
    /// <param name="text">The hour and the minute.</param>
    /// <returns>The time.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TimeOnly ParseTime(string text) => TimeOnly.Parse(text, CultureInfo.InvariantCulture);

    /// <summary>Reads a date and time.</summary>
    /// <param name="text">The date and time in ISO form.</param>
    /// <returns>The date and time without a zone.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DateTime ParseDate(string text) => DateTime.Parse(text, CultureInfo.InvariantCulture);

    /// <summary>Creates a date from a number of days.</summary>
    /// <param name="day">The number of days.</param>
    /// <returns>The date that many days after a fixed one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DateTimeOffset ToDate(int day) => DateTimeOffset.UnixEpoch.AddDays(day);
}
