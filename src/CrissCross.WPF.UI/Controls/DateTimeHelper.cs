// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides WPF calendar range and formatting adapters.</summary>
internal static partial class DateTimeHelper
{
    // returns if the date is included in the range
    /// <summary>Checks whether a day falls in an inclusive calendar range.</summary>
    /// <param name="date">The date to test. Its time of day does not affect membership.</param>
    /// <param name="range">The calendar range that supplies both boundaries.</param>
    /// <returns><c>true</c> if the day is within the range; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool InRange(DateTime date, CalendarDateRange range) => InRange(date, range.Start, range.End);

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
