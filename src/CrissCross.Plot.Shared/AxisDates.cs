// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Converts positions on a time axis to text. An axis can be moved past the dates that .NET supports.</summary>
internal static class AxisDates
{
    /// <summary>The position that all supported dates come after.</summary>
    private const double Lowest = -657_435;

    /// <summary>The position of the last supported date. Positions are rounded to the millisecond, so one just past it can be too late.</summary>
    private static readonly double Highest = DateTime.MaxValue.ToOADate();

    /// <summary>Checks whether a position is a date.</summary>
    /// <param name="position">The position, as an OLE Automation date.</param>
    /// <returns><see langword="true"/> when the position can be converted to a date.</returns>
    internal static bool IsSupported(double position) => position > Lowest && position <= Highest;

    /// <summary>Converts a position to text.</summary>
    /// <param name="position">The position, as an OLE Automation date.</param>
    /// <param name="format">The format of the date.</param>
    /// <returns>The date, or the position itself when it is not a date.</returns>
    internal static string ToText(double position, string format) =>
        IsSupported(position)
            ? DateTime.FromOADate(position).ToString(format, CultureInfo.CurrentCulture)
            : position.ToString("F2", CultureInfo.CurrentCulture);
}
