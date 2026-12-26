// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks Gregorian calendar calculations and formatting used by the pickers.</summary>
public sealed class DateTimeHelperTests
{
    /// <summary>Calendar offsets roll days across months and clamp days in shorter months.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CalendarOffsets_ClampToTheLastDayOfShorterMonths()
    {
        var lastDay = ParseDate("2024-01-31T14:30:00Z");
        var leapDay = ParseDate("2024-02-29T14:30:00Z");
        var nextYear = ParseDate("2025-02-28T14:30:00Z");
        var changedYearAndMonth = ParseDate("2025-03-28T14:30:00Z");

        await Assert.That(DateTimeHelper.AddDays(lastDay, 1)).IsEqualTo(ParseDate("2024-02-01T14:30:00Z"));
        await Assert.That(DateTimeHelper.AddMonths(lastDay, 1)).IsEqualTo(leapDay);
        await Assert.That(DateTimeHelper.AddYears(leapDay, 1)).IsEqualTo(nextYear);
        await Assert.That(DateTimeHelper.SetYear(leapDay, nextYear.Year)).IsEqualTo(nextYear);
        await Assert.That(DateTimeHelper.SetYearMonth(leapDay, changedYearAndMonth)).IsEqualTo(changedYearAndMonth);
    }

    /// <summary>Offsets outside the calendar return no date at either supported endpoint.</summary>
    /// <param name="upper">Whether to start at the maximum date.</param>
    /// <param name="offset">The amount and direction to move.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, -1)]
    [Arguments(true, 1)]
    public async Task CalendarOffsets_ReturnNoDateBeyondTheCalendar(bool upper, int offset)
    {
        var bound = upper ? DateTime.MaxValue : DateTime.MinValue;

        await Assert.That(DateTimeHelper.AddDays(bound, offset)).IsNull();
        await Assert.That(DateTimeHelper.AddMonths(bound, offset)).IsNull();
        await Assert.That(DateTimeHelper.AddYears(bound, offset)).IsNull();
        await Assert.That(DateTimeHelper.SetYear(bound, bound.Year + offset)).IsNull();
    }

    /// <summary>Date-only comparisons ignore time, include both boundaries, and reject reversed ranges.</summary>
    /// <param name="day">The date to compare.</param>
    /// <param name="end">The end of the range.</param>
    /// <param name="expected">Whether the day belongs to the range.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("2024-07-09T23:00:00Z", "2024-07-20T09:00:00Z", false)]
    [Arguments("2024-07-10T01:00:00Z", "2024-07-20T09:00:00Z", true)]
    [Arguments("2024-07-15T12:00:00Z", "2024-07-20T09:00:00Z", true)]
    [Arguments("2024-07-20T23:00:00Z", "2024-07-20T09:00:00Z", true)]
    [Arguments("2024-07-21T01:00:00Z", "2024-07-20T09:00:00Z", false)]
    [Arguments("2024-07-10T12:00:00Z", "2024-07-09T09:00:00Z", false)]
    public async Task InRange_IncludesTheBoundaryDays(string day, string end, bool expected) =>
        await Assert.That(DateTimeHelper.InRange(ParseDate(day), ParseDate("2024-07-10T09:00:00Z"), ParseDate(end))).IsEqualTo(expected);

    /// <summary>Trimming a date preserves UTC and month comparison crosses year boundaries.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task DateParts_KeepTheCalendarDayAndTimeKind()
    {
        var date = ParseDate("2024-12-27T12:30:00Z");
        var newYear = ParseDate("2025-01-01T00:00:00Z");
        var trimmed = DateTimeHelper.DiscardTime(date);
        var monthStart = DateTimeHelper.DiscardDayTime(date);

        await Assert.That(trimmed).IsEqualTo(ParseDate("2024-12-27T00:00:00Z"));
        await Assert.That(trimmed?.Kind).IsEqualTo(DateTimeKind.Utc);
        await Assert.That(DateTimeHelper.DiscardTime(null)).IsNull();
        await Assert.That(monthStart).IsEqualTo(ParseDate("2024-12-01T00:00:00Z"));
        await Assert.That(monthStart.Kind).IsEqualTo(DateTimeKind.Utc);
        await Assert.That(DateTimeHelper.CompareDays(date, trimmed!.Value)).IsEqualTo(0);
        await Assert.That(DateTimeHelper.CompareYearMonth(newYear, date)).IsEqualTo(1);
    }

    /// <summary>Decade bounds group every year by its final digit.</summary>
    /// <param name="year">The Gregorian year to group.</param>
    /// <param name="first">The first year of the decade.</param>
    /// <param name="last">The last year of the decade.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1, 0, 9)]
    [Arguments(1999, 1990, 1999)]
    [Arguments(2000, 2000, 2009)]
    [Arguments(9999, 9990, 9999)]
    public async Task DecadeOfDate_GroupsYearsByTens(int year, int first, int last)
    {
        var date = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

        await Assert.That(DateTimeHelper.DecadeOfDate(date)).IsEqualTo(first);
        await Assert.That(DateTimeHelper.EndOfDecade(date)).IsEqualTo(last);
    }

    /// <summary>Text uses the configured Gregorian names and patterns and is empty for a missing date.</summary>
    /// <param name="hasDate">Whether a date is selected.</param>
    /// <param name="day">The expected numeric day.</param>
    /// <param name="year">The expected numeric year.</param>
    /// <param name="month">The expected abbreviated month.</param>
    /// <param name="yearMonth">The expected text for the year and month.</param>
    /// <param name="longDate">The expected long date.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, "27", "2024", "Dec", "2024|12", "12|27|2024")]
    [Arguments(false, "", "", "", "", "")]
    public async Task DateText_UsesTheConfiguredPatterns(bool hasDate, string day, string year, string month, string yearMonth, string longDate)
    {
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.DateTimeFormat.YearMonthPattern = "yyyy'|'MM";
        culture.DateTimeFormat.LongDatePattern = "MM'|'dd'|'yyyy";
        DateTime? date = hasDate ? ParseDate("2024-12-27T12:30:00Z") : null;

        await Assert.That(DateTimeHelper.ToDayString(date, culture)).IsEqualTo(day);
        await Assert.That(DateTimeHelper.ToYearString(date, culture)).IsEqualTo(year);
        await Assert.That(DateTimeHelper.ToAbbreviatedMonthString(date, culture)).IsEqualTo(month);
        await Assert.That(DateTimeHelper.ToYearMonthPatternString(date, culture)).IsEqualTo(yearMonth);
        await Assert.That(DateTimeHelper.ToLongDateString(date, culture)).IsEqualTo(longDate);
    }

    /// <summary>The localized Gregorian calendar takes precedence over other Gregorian variants.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task FindGregorianCalendar_PrefersTheLocalizedCalendar()
    {
        var other = new GregorianCalendar(GregorianCalendarTypes.USEnglish);
        var localized = new GregorianCalendar();
        var nonGregorian = new JapaneseCalendar();

        await Assert.That(DateTimeHelper.FindGregorianCalendar([nonGregorian, other, localized])).IsSameReferenceAs(localized);
        await Assert.That(DateTimeHelper.FindGregorianCalendar([nonGregorian, other])).IsSameReferenceAs(other);
        await Assert.That(DateTimeHelper.FindGregorianCalendar([nonGregorian])).IsNull();
        await Assert.That(DateTimeHelper.GetCurrentDateFormat().Calendar).IsTypeOf<GregorianCalendar>();
    }

    /// <summary>Reads an ISO date with its UTC kind.</summary>
    /// <param name="text">The ISO date and time.</param>
    /// <returns>The parsed date.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DateTime ParseDate(string text) => DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
}
