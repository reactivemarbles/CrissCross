// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>
/// Experimental tick generator designed for displaying financial time series data
/// where values are evenly spaced visually despite having DateTimes which may contain gaps.
/// </summary>
/// <param name="dates">The dates represented by the financial series.</param>
[System.Diagnostics.DebuggerDisplay("FinancialTickGenerator: {Ticks}")]
public class FinancialTickGenerator(DateTime[] dates) : ITickGenerator
{
    /// <summary>Gets the generated ticks.</summary>
    public Tick[] Ticks { get; private set; } = [];

    /// <summary>Gets or sets the maximum number of ticks to generate.</summary>
    public int MaxTickCount { get; set; } = 1000;

    /// <summary>
    /// Gets nOTE: Using a tick generator like this for financial charting is probably not the best solution.
    /// Tick generators are for things like tick marks and grid lines.
    /// Tick marks strictly have a single text label, but financial charts may benefit
    /// from stacked labels like month on top and day on bottom.
    /// A custom plottable may be ideal for displaying DateTime labels outside the data area.
    /// This class works somewhat, but is limited in how much it can do.
    /// </summary>
    private DateTime[] Dates { get; } = dates;

    /// <summary>Regenerates ticks for the visible range.</summary>
    /// <param name="range">The visible coordinate range.</param>
    /// <param name="edge">The axis edge.</param>
    /// <param name="size">The axis size.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="labelStyle">The tick-label style.</param>
    public void Regenerate(CoordinateRange range, Edge edge, PixelLength size, Paint paint, LabelStyle labelStyle)
    {
        const int ShortRangeThresholdDays = 45;
        const int DaysPerYear = 365;
        const int YearsForMonthTicks = 2;

        if (Dates.Length == 0)
        {
            if (Ticks.Length > 0)
            {
                Ticks = [];
            }

            return;
        }

        // TODO: add different functions for year, month and day, day, etc. based on range
        var minIndexInView = (int)(Math.Max(0, range.Min));
        var maxIndexInView = (int)(Math.Min(Dates.Length - 1, range.Max));
        if (minIndexInView >= maxIndexInView)
        {
            Ticks = [];
            return;
        }

        var timeSpanInView = Dates[maxIndexInView] - Dates[minIndexInView];

        if (timeSpanInView.TotalDays < ShortRangeThresholdDays)
        {
            Ticks = GetDayTicks();
        }
        else if (timeSpanInView.TotalDays < DaysPerYear * YearsForMonthTicks)
        {
            Ticks = GetMonthTicks();
        }
        else
        {
            Ticks = []; // TODO: year ticks
        }
    }

    /// <summary>Checks whether two dates are in the same month of the same year.</summary>
    /// <param name="first">The first date.</param>
    /// <param name="second">The second date.</param>
    /// <returns><see langword="true"/> when they are; otherwise, <see langword="false"/>.</returns>
    private static bool IsSameMonth(DateTime first, DateTime second) => first.Month == second.Month && first.Year == second.Year;

    /// <summary>Creates ticks at month boundaries.</summary>
    /// <returns>The generated month ticks.</returns>
    private Tick[] GetMonthTicks()
    {
        List<Tick> ticks = [];

        for (int i = 1; i < Dates.Length; i++)
        {
            var date = Dates[i];
            if (!IsSameMonth(date, Dates[i - 1]))
            {
                ticks.Add(Tick.Major(i, date.ToString("MMM")));
            }
        }

        return [.. ticks];
    }

    /// <summary>Creates ticks at day boundaries.</summary>
    /// <returns>The generated day ticks.</returns>
    private Tick[] GetDayTicks()
    {
        List<Tick> ticks = [];

        for (int i = 1; i < Dates.Length; i++)
        {
            var date = Dates[i];
            var previous = Dates[i - 1];
            var isSameMonth = IsSameMonth(date, previous);
            if (!isSameMonth || date.Day != previous.Day)
            {
                ticks.Add(Tick.Major(i, isSameMonth ? date.Day.ToString() : date.ToString("MMM")));
            }
        }

        return [.. ticks];
    }
}
