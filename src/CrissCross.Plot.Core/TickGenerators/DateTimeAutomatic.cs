// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.TickGenerators.TimeUnits;

namespace CrissCross.Plot.TickGenerators;

/// <summary>Generates date-time ticks using automatically selected time units.</summary>
[System.Diagnostics.DebuggerDisplay("DateTimeAutomatic: {LabelFormatter}")]
public class DateTimeAutomatic : IDateTimeTickGenerator
{
    /// <summary>The supported time units in increasing order of duration.</summary>
    private static readonly List<ITimeUnit> TheseTimeUnits =
    [
        new Millisecond(),
        new Centisecond(),
        new Decisecond(),
        new Second(),
        new Minute(),
        new Hour(),
        new Day(),
        new Month(),
        new Year(),
    ];

    /// <summary>Gets or sets if assigned, this function will be used to create tick labels.</summary>
    public Func<DateTime, string>? LabelFormatter { get; set; }

    /// <summary>Gets the time unit currently used to generate ticks.</summary>
    public ITimeUnit? TimeUnit { get; private set; }

    /// <summary>Gets or sets the generated ticks.</summary>
    public Tick[] Ticks { get; set; } = [];

    /// <summary>Gets or sets the maximum number of ticks to generate.</summary>
    public int MaxTickCount { get; set; } = 10_000;

    /// <summary>Converts dates to coordinate-space values.</summary>
    /// <param name="dates">The dates to convert.</param>
    /// <returns>The coordinate-space values corresponding to the dates.</returns>
    public IEnumerable<double> ConvertToCoordinateSpace(IEnumerable<DateTime> dates)
    {
        foreach (var date in dates)
        {
            yield return NumericConversion.ToNumber(date);
        }
    }

    /// <summary>Regenerates ticks for the specified coordinate range and axis presentation.</summary>
    /// <param name="range">The visible coordinate range.</param>
    /// <param name="edge">The axis edge.</param>
    /// <param name="size">The axis size.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="labelStyle">The tick-label style.</param>
    public void Regenerate(CoordinateRange range, Edge edge, PixelLength size, Paint paint, LabelStyle labelStyle)
    {
        const int MinimumTickLabelWidth = 16;
        const int TickLabelHeight = 12;
        const int TickLabelPadding = 10;

        if (range.Length >= TimeSpan.MaxValue.Days || double.IsNaN(range.Length) || double.IsInfinity(range.Length) || (size.Length <= 0))
        {
            // cases of extreme zoom (10,000 years)
            Ticks = [];
            return;
        }

        var span = TimeSpan.FromDays(range.Length);
        var timeUnit = GetAppropriateTimeUnit(span);

        // estimate the size of the largest tick label for this unit this unit
        var maxExpectedTickLabelWidth = (int)Math.Max(MinimumTickLabelWidth, span.TotalDays / MaxTickCount);
        PixelSize tickLabelBounds = new(maxExpectedTickLabelWidth, TickLabelHeight);
        var coordinatesPerPixel = range.Length / size.Length;

        while (true)
        {
            // determine the ideal spacing to use between ticks
            var increment = coordinatesPerPixel * tickLabelBounds.Width / timeUnit.MinSize.TotalDays;
            var niceIncrement = LeastMemberGreaterThan(increment, timeUnit.Divisors);
            if (niceIncrement is null)
            {
                var largerUnit = GetLargerTimeUnit(timeUnit);
                if (largerUnit != timeUnit)
                {
                    timeUnit = largerUnit;
                    continue;
                }

                niceIncrement = (int)Math.Ceiling(increment);
            }

            TimeUnit = timeUnit;
            var (ticks, tooLarge) = GenerateTicks(range, timeUnit, niceIncrement.Value, tickLabelBounds, paint, labelStyle);
            if (tooLarge is null)
            {
                Ticks = ticks.ToArray();
                return;
            }

            // The labels would overlap, so leave more room for them and try again.
            tickLabelBounds = tickLabelBounds.Max(tooLarge.Value);
            tickLabelBounds = new(tickLabelBounds.Width + TickLabelPadding, tickLabelBounds.Height + TickLabelPadding);
        }
    }

    /// <summary>Selects a time unit appropriate for the specified span.</summary>
    /// <param name="timeSpan">The coordinate range duration.</param>
    /// <param name="targetTickCount">The target number of ticks.</param>
    /// <returns>The selected time unit.</returns>
    private static ITimeUnit GetAppropriateTimeUnit(TimeSpan timeSpan, int targetTickCount = 10)
    {
        const int TickCountTolerance = 3;

        foreach (var timeUnit in TheseTimeUnits)
        {
            var estimatedUnitTicks = timeSpan.Ticks / timeUnit.MinSize.Ticks;
            foreach (var increment in timeUnit.Divisors)
            {
                var estimatedTicks = estimatedUnitTicks / increment;
                if (estimatedTicks > targetTickCount / TickCountTolerance && estimatedTicks < targetTickCount * TickCountTolerance)
                {
                    return timeUnit;
                }
            }
        }

        return TheseTimeUnits[TheseTimeUnits.Count - 1];
    }

    /// <summary>Finds the first list member greater than the specified value.</summary>
    /// <param name="value">The value to compare.</param>
    /// <param name="list">The ordered candidate values.</param>
    /// <returns>The first greater member, or <see langword="null"/> when none exists.</returns>
    private static int? LeastMemberGreaterThan(double value, IReadOnlyList<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] > value)
            {
                return list[i];
            }
        }

        return null;
    }

    /// <summary>Gets the next larger supported unit after the specified unit.</summary>
    /// <param name="timeUnit">The current time unit.</param>
    /// <returns>The next larger supported time unit.</returns>
    private static ITimeUnit GetLargerTimeUnit(ITimeUnit timeUnit)
    {
        for (int i = 0; i < TheseTimeUnits.Count - 1; i++)
        {
            if (timeUnit.GetType() == TheseTimeUnits[i].GetType())
            {
                return TheseTimeUnits[i + 1];
            }
        }

        return TheseTimeUnits[TheseTimeUnits.Count - 1];
    }

    /// <summary>Attempts to find ticks that fit within the supplied label bounds.</summary>
    /// <param name="range">The coordinate range.</param>
    /// <param name="unit">The selected time unit.</param>
    /// <param name="increment">The increment between ticks.</param>
    /// <param name="tickLabelBounds">The maximum label size.</param>
    /// <param name="paint">The paint settings used for measuring labels.</param>
    /// <param name="labelStyle">The tick-label style.</param>
    /// <returns>The ticks, or the size of the first label that does not fit.</returns>
    private (List<Tick> Ticks, PixelSize? TooLarge) GenerateTicks(in CoordinateRange range, ITimeUnit unit, int increment, PixelSize tickLabelBounds, Paint paint, LabelStyle labelStyle)
    {
        const int MaximumTicks = 1_000;
        var rangeMin = NumericConversion.ToDateTime(range.Min);
        var rangeMax = NumericConversion.ToDateTime(range.Max);

        // Starting on a larger unit keeps the ticks on the same dates while the axis moves.
        var start = unit.Next(GetLargerTimeUnit(unit).Snap(rangeMin), -increment);
        List<Tick> ticks = [];
        for (DateTime? next = start; next is { } date && date <= rangeMax && ticks.Count < MaximumTicks; next = unit.Advance(date, increment))
        {
            // A range outside the calendar is moved to its closest date, which is not in view.
            var position = NumericConversion.ToNumber(date);
            if (date < rangeMin || !range.Contains(position))
            {
                continue;
            }

            var tickLabel = LabelFormatter is null
                ? date.ToString(unit.GetDateTimeFormatString())
                : LabelFormatter(date);

            var tickLabelSize = labelStyle.Measure(tickLabel, paint).Size;
            if (!tickLabelBounds.Contains(tickLabelSize))
            {
                return (ticks, tickLabelSize);
            }

            ticks.Add(new(position, tickLabel, isMajor: true));
        }

        return (ticks, null);
    }
}
