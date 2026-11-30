// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Calculates and formats dates using the Gregorian calendar.</summary>
internal static class DateTimeHelper
{
    /// <summary>The number of months in a year.</summary>
    private const int MonthsInYear = 12;

    /// <summary>The number of years in a decade.</summary>
    private const int YearsInDecade = 10;

    /// <summary>The offset from the start of a decade to its final year.</summary>
    private const int DecadeEndOffset = 9;

    /// <summary>The offset used to convert one-based month numbers to zero-based indexes.</summary>
    private const int MonthIndexOffset = 1;

    /// <summary>The Gregorian calendar used for date arithmetic.</summary>
    private static readonly System.Globalization.Calendar cal = new GregorianCalendar();

    /// <summary>Moves a date forward or back by whole days.</summary>
    /// <param name="time">The starting date and time.</param>
    /// <param name="days">The signed number of days to add.</param>
    /// <returns>The shifted date and time, or null if the calendar rejects the change.</returns>
    internal static DateTime? AddDays(DateTime time, int days)
    {
        try
        {
            return cal.AddDays(time, days);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    /// <summary>Moves a date by whole months and adjusts the day if the new month is shorter.</summary>
    /// <param name="time">The starting date and time.</param>
    /// <param name="months">The signed number of months to add.</param>
    /// <returns>The shifted date and time, or null if the calendar rejects the change.</returns>
    internal static DateTime? AddMonths(DateTime time, int months)
    {
        try
        {
            return cal.AddMonths(time, months);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    /// <summary>Moves a date by whole years. February 29 becomes February 28 in a common year.</summary>
    /// <param name="time">The starting date and time.</param>
    /// <param name="years">The signed number of years to add.</param>
    /// <returns>The shifted date and time, or null if the calendar rejects the change.</returns>
    internal static DateTime? AddYears(DateTime time, int years)
    {
        try
        {
            return cal.AddYears(time, years);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    /// <summary>Moves a date into the requested year using Gregorian year arithmetic.</summary>
    /// <param name="date">The source date and time.</param>
    /// <param name="year">The Gregorian year to set.</param>
    /// <returns>The date in the requested year, or null if the calendar rejects the change.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTime? SetYear(DateTime date, int year) => AddYears(date, year - date.Year);

    /// <summary>Changes the year first and then the month, adjusting the day if needed at either step.</summary>
    /// <param name="date">The source date and time.</param>
    /// <param name="yearMonth">The date that supplies the target year and month.</param>
    /// <returns>The adjusted date, or null if either step falls outside the supported calendar range.</returns>
    internal static DateTime? SetYearMonth(DateTime date, DateTime yearMonth)
    {
        var target = SetYear(date, yearMonth.Year);
        if (target.HasValue)
        {
            target = AddMonths(target.Value, yearMonth.Month - date.Month);
        }

        return target;
    }

    /// <summary>Compares two calendar dates without using the time of day.</summary>
    /// <param name="dt1">The first date to compare.</param>
    /// <param name="dt2">The second date to compare.</param>
    /// <returns>A negative number if the first date is earlier, zero if the dates match, or a positive number if it is later.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int CompareDays(DateTime dt1, DateTime dt2) =>
        DateTime.Compare(DiscardTime(dt1)!.Value, DiscardTime(dt2)!.Value);

    /// <summary>Compares two dates by year and month only.</summary>
    /// <param name="dt1">The date that supplies the first year and month.</param>
    /// <param name="dt2">The date that supplies the second year and month.</param>
    /// <returns>The signed number of months from the second month to the first.</returns>
    internal static int CompareYearMonth(DateTime dt1, DateTime dt2) =>
        ((dt1.Year - dt2.Year) * MonthsInYear) + (dt1.Month - dt2.Month);

    /// <summary>Rounds the year down to a multiple of ten.</summary>
    /// <param name="date">The date that supplies the year.</param>
    /// <returns>The first year of the decade as a number, which can be zero for years 1 to 9.</returns>
    internal static int DecadeOfDate(DateTime date) => date.Year - (date.Year % YearsInDecade);

    /// <summary>Moves a date to midnight on the first day of its month.</summary>
    /// <param name="d">The date that supplies the year, month and date-time kind.</param>
    /// <returns>The start of that month with the input's date-time kind.</returns>
    internal static DateTime DiscardDayTime(DateTime d) => new(d.Year, d.Month, 1, 0, 0, 0, d.Kind);

    /// <summary>Moves a date and time to midnight on the same calendar day.</summary>
    /// <param name="d">The date to trim, or null if there is no date.</param>
    /// <returns>The date at midnight with its original kind, or null if the input is null.</returns>
    internal static DateTime? DiscardTime(DateTime? d) =>
        d switch
        {
            null => null,
            _ => new DateTime(d.Value.Year, d.Value.Month, d.Value.Day, 0, 0, 0, d.Value.Kind),
        };

    /// <summary>Finds the final year of a date's decade.</summary>
    /// <param name="date">The date that supplies the year.</param>
    /// <returns>The last year of the decade as a number ending in nine.</returns>
    internal static int EndOfDecade(DateTime date) => DecadeOfDate(date) + DecadeEndOffset;

    /// <summary>Finds Gregorian date formatting for the current culture.</summary>
    /// <returns>The formatting information for the current culture, or the invariant fallback.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTimeFormatInfo GetCurrentDateFormat() => GetDateFormat(CultureInfo.CurrentCulture);

    // returns if the date is included in the range
    /// <summary>Checks whether a day falls in an inclusive calendar range.</summary>
    /// <param name="date">The date to test. Its time of day does not affect membership.</param>
    /// <param name="range">The calendar range that supplies both boundaries.</param>
    /// <returns><c>true</c> if the day is within the range; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool InRange(DateTime date, CalendarDateRange range) => InRange(date, range.Start, range.End);

    /// <summary>Checks whether a day falls between two boundaries, including both boundary days.</summary>
    /// <param name="date">The date to test, ignoring its time of day.</param>
    /// <param name="start">The inclusive start of the range.</param>
    /// <param name="end">The inclusive end. A value earlier than the start makes the range empty.</param>
    /// <returns><c>true</c> if the date is within the range; otherwise, <c>false</c>.</returns>
    internal static bool InRange(DateTime date, DateTime start, DateTime end) =>
        start <= end && CompareDays(date, start) > -1 && CompareDays(date, end) < 1;

    /// <summary>Formats the Gregorian day of the month as a number.</summary>
    /// <param name="date">The date that supplies the day number.</param>
    /// <param name="culture">The culture used to choose the format.</param>
    /// <returns>The day text, or an empty string for a missing date.</returns>
    internal static string ToDayString(DateTime? date, CultureInfo culture)
    {
        var result = string.Empty;
        var format = GetDateFormat(culture);

        if (date.HasValue && format is not null)
        {
            result = date.Value.Day.ToString(format);
        }

        return result;
    }

    /// <summary>Formats a date using the chosen culture's Gregorian year and month pattern.</summary>
    /// <param name="date">The date that supplies the year and month.</param>
    /// <param name="culture">The culture used to choose the pattern.</param>
    /// <returns>The year and month text, or an empty string for a missing date.</returns>
    internal static string ToYearMonthPatternString(DateTime? date, CultureInfo culture)
    {
        var result = string.Empty;
        var format = GetDateFormat(culture);

        if (date.HasValue && format is not null)
        {
            result = date.Value.ToString(format.YearMonthPattern, format);
        }

        return result;
    }

    /// <summary>Formats the Gregorian year as a number.</summary>
    /// <param name="date">The date that supplies the year.</param>
    /// <param name="culture">The culture used to choose the format.</param>
    /// <returns>The year text, or an empty string for a missing date.</returns>
    internal static string ToYearString(DateTime? date, CultureInfo culture)
    {
        var result = string.Empty;
        var format = GetDateFormat(culture);

        if (date.HasValue && format is not null)
        {
            result = date.Value.Year.ToString(format);
        }

        return result;
    }

    /// <summary>Finds the abbreviated Gregorian month name for a date.</summary>
    /// <param name="date">The date that supplies the month.</param>
    /// <param name="culture">The culture used to choose the month names.</param>
    /// <returns>The abbreviated month, or an empty string when no date or month name is available.</returns>
    internal static string ToAbbreviatedMonthString(DateTime? date, CultureInfo culture)
    {
        var result = string.Empty;
        var format = GetDateFormat(culture);

        if (date.HasValue && format is not null)
        {
            var monthNames = format.AbbreviatedMonthNames;

            if (monthNames?.Length > 0)
            {
                result = monthNames[(date.Value.Month - MonthIndexOffset) % monthNames.Length];
            }
        }

        return result;
    }

    /// <summary>Formats a date with the culture's long Gregorian date pattern.</summary>
    /// <param name="date">The date to format.</param>
    /// <param name="culture">The culture used to choose the long date pattern.</param>
    /// <returns>The formatted date, or an empty string for a missing date.</returns>
    internal static string ToLongDateString(DateTime? date, CultureInfo culture)
    {
        var result = string.Empty;
        var format = GetDateFormat(culture);

        if (date.HasValue && format is not null)
        {
            result = date.Value.ToString(format.LongDatePattern, format);
        }

        return result;
    }

    /// <summary>Finds date formatting that uses a Gregorian calendar.</summary>
    /// <param name="culture">The preferred culture. Its default or optional calendars determine whether it can be used.</param>
    /// <returns>The culture's Gregorian format, or the invariant format when that culture offers no Gregorian calendar.</returns>
    internal static DateTimeFormatInfo GetDateFormat(CultureInfo culture)
    {
        if (culture.Calendar is GregorianCalendar)
        {
            return culture.DateTimeFormat;
        }

        GregorianCalendar? foundCal = default;
        foreach (var optionalCalendar in culture.OptionalCalendars)
        {
            if (optionalCalendar is not GregorianCalendar)
            {
                continue;
            }

            // Return the first Gregorian calendar with CalendarType == Localized
            // Otherwise return the first Gregorian calendar
            foundCal ??= optionalCalendar as GregorianCalendar;

            if (((GregorianCalendar)cal).CalendarType != GregorianCalendarTypes.Localized)
            {
                continue;
            }

            foundCal = cal as GregorianCalendar;

            break;
        }

        DateTimeFormatInfo dtfi;
        if (foundCal is null)
        {
            // if there are no GregorianCalendars in the OptionalCalendars list, use the invariant dtfi
            dtfi = ((CultureInfo)CultureInfo.InvariantCulture.Clone()).DateTimeFormat;
            dtfi.Calendar = new GregorianCalendar();
        }
        else
        {
            dtfi = ((CultureInfo)culture.Clone()).DateTimeFormat;
            dtfi.Calendar = foundCal;
        }

        return dtfi;
    }
}
