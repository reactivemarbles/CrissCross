// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WindowsDayOfWeek = Windows.Globalization.DayOfWeek;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the date rules of <see cref="Calendar"/>.</summary>
public sealed class CalendarTests
{
    /// <summary>Both types name the same day.</summary>
    /// <param name="day">The day.</param>
    /// <param name="expected">The day for the calendar.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(DayOfWeek.Sunday, WindowsDayOfWeek.Sunday)]
    [Arguments(DayOfWeek.Monday, WindowsDayOfWeek.Monday)]
    [Arguments(DayOfWeek.Tuesday, WindowsDayOfWeek.Tuesday)]
    [Arguments(DayOfWeek.Wednesday, WindowsDayOfWeek.Wednesday)]
    [Arguments(DayOfWeek.Thursday, WindowsDayOfWeek.Thursday)]
    [Arguments(DayOfWeek.Friday, WindowsDayOfWeek.Friday)]
    [Arguments(DayOfWeek.Saturday, WindowsDayOfWeek.Saturday)]
    public async Task ToWindowsDay_KeepsTheDay(DayOfWeek day, WindowsDayOfWeek expected) =>
        await Assert.That(Calendar.ToWindowsDay(day)).IsEqualTo(expected);

    /// <summary>A day starts at midnight in the local time zone, whatever the offset of the date.</summary>
    /// <param name="date">The date.</param>
    /// <param name="expected">The expected day.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("2024-05-10T23:59:59+09:00", "2024-05-10")]
    [Arguments("2024-05-10T00:00:00-09:00", "2024-05-10")]
    [Arguments("2024-01-10T12:00:00+00:00", "2024-01-10")]
    public async Task ToDay_StartsAtLocalMidnight(string date, string expected)
    {
        var midnight = DateTime.Parse(expected, System.Globalization.CultureInfo.InvariantCulture);

        var day = Calendar.ToDay(Parse(date));

        await Assert.That(day.DateTime).IsEqualTo(midnight);
        await Assert.That(day.Offset).IsEqualTo(TimeZoneInfo.Local.GetUtcOffset(midnight));
    }

    /// <summary>A date outside the years of the calendar moves to the nearest day it can show.</summary>
    /// <param name="date">The date.</param>
    /// <param name="expected">The expected date.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("0001-01-01T00:00:00+00:00", "1602-01-01T00:00:00+00:00")]
    [Arguments("1601-12-31T00:00:00+00:00", "1602-01-01T00:00:00+00:00")]
    [Arguments("1602-01-01T08:00:00+00:00", "1602-01-01T08:00:00+00:00")]
    [Arguments("2024-05-10T09:30:00+02:00", "2024-05-10T09:30:00+02:00")]
    [Arguments("9998-12-31T00:00:00+00:00", "9998-12-31T00:00:00+00:00")]
    [Arguments("9999-01-01T00:00:00+00:00", "9998-12-31T00:00:00+00:00")]
    [Arguments("9999-12-31T00:00:00+00:00", "9998-12-31T00:00:00+00:00")]
    public async Task ToShownDate_MovesToTheNearestDay(string date, string expected) =>
        await Assert.That(Calendar.ToShownDate(Parse(date))).IsEqualTo(Parse(expected));

    /// <summary>The first and the last day count as a whole, and a day outside them shows no selection.</summary>
    /// <param name="date">The selected date.</param>
    /// <param name="isShown">Whether the calendar shows the date.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("2024-05-10T00:00:00+00:00", true)]
    [Arguments("2024-05-15T12:00:00+00:00", true)]
    [Arguments("2024-05-20T23:59:59+00:00", true)]
    [Arguments("2024-05-09T23:59:59+00:00", false)]
    [Arguments("2024-05-21T00:00:00+00:00", false)]
    public async Task GetShownSelection_IncludesTheLimits(string date, bool isShown)
    {
        var selected = Parse(date);

        var shown = Calendar.GetShownSelection(selected, Parse("2024-05-10T08:00:00+00:00"), Parse("2024-05-20T08:00:00+00:00"));

        await Assert.That(shown).IsEqualTo(isShown ? selected : (DateTimeOffset?)null);
    }

    /// <summary>No date shows no selection.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetShownSelection_WithoutADate_IsNull() =>
        await Assert.That(Calendar.GetShownSelection(null, DateTimeOffset.MinValue, DateTimeOffset.MaxValue)).IsNull();

    /// <summary>The calendar shows a selected day only inside its range, and keeps it in the property.</summary>
    /// <param name="date">The selected date.</param>
    /// <param name="count">The expected number of selected days.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("2024-05-15T12:00:00+00:00", 1)]
    [Arguments("2024-07-15T12:00:00+00:00", 0)]
    public async Task SelectedDate_ShowsInsideTheRange(string date, int count)
    {
        var (selected, shown) = await WinUiThread.Run(() =>
        {
            var calendar = new Calendar();
            calendar.SetRange(Parse("2024-05-10T12:00:00+00:00"), Parse("2024-05-20T12:00:00+00:00"));
            calendar.SelectedDate = Parse(date);
            return (calendar.SelectedDate, calendar.SelectedDates.Count);
        });

        await Assert.That(selected).IsEqualTo(Parse(date));
        await Assert.That(shown).IsEqualTo(count);
    }

    /// <summary>Reads a date with its offset.</summary>
    /// <param name="text">The date in ISO form.</param>
    /// <returns>The date.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DateTimeOffset Parse(string text) => DateTimeOffset.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
}
