// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.TimeUnits;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the ticks that a date axis chooses for itself, and the ends of the calendar.</summary>
public sealed class DateTimeAutomaticPropertyTests
{
    /// <summary>The length of the axis in pixels. It is long enough to always have room for a tick.</summary>
    private const int AxisLength = 1_000;

    /// <summary>The number of the first date an axis can show.</summary>
    private const double FirstDate = -657_434;

    /// <summary>The number of the last date an axis can show.</summary>
    private const double LastDate = 2_958_465;

    /// <summary>The number of a date in recent times.</summary>
    private const double RecentDate = 45_000;

    /// <summary>The largest rounding error allowed in pixels.</summary>
    private const double Tolerance = 0.01;

    /// <summary>The base of the powers that lengths are made from.</summary>
    private const double PowerBase = 10;

    /// <summary>The number of a date a few months before the last one.</summary>
    private const double NearLastDate = LastDate - 100;

    /// <summary>The number of a day after the last date.</summary>
    private const double PastLastDate = LastDate + 10;

    /// <summary>Makes the length of an axis in days, from about a second to centuries.</summary>
    private static readonly Gen<double> Lengths = Gen.Double[-4.9, 5.5].Select(static power => Math.Pow(PowerBase, power));

    /// <summary>Makes the start and length of an axis, in days. Dates before 1900 only have whole days in view.</summary>
    private static readonly Gen<(double Start, double Length)> Ranges = Gen.OneOf(
        Gen.Select(Gen.Double[1, 80_000], Lengths),
        Gen.Select(Gen.Double[2_950_000, 2_960_000], Lengths),
        Gen.Select(Gen.Double[-660_000, -1], Gen.Double[1_000, 100_000]));

    /// <summary>Checks ticks are in view, in order, on whole units, and far enough apart for their labels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ticks_FitTheAxis() =>
        await Assert.That(static () => Gen.Select(Ranges, Gen.Bool).Sample(static (range, isInverted) =>
        {
            var end = range.Start + range.Length;
            var view = isInverted ? new CoordinateRange(end, range.Start) : new CoordinateRange(range.Start, end);
            var generator = new DateTimeAutomatic();
            using var paint = Paint.NewDisposablePaint();
            var style = new LabelStyle();
            generator.Regenerate(view, Edge.Bottom, new(AxisLength), paint, style);
            var ticks = generator.Ticks;
            var isOnCalendar = range.Start >= FirstDate && end <= LastDate;
            return (ticks.Length > 0 || !isOnCalendar) && HasReadableTicks(ticks, view, generator.TimeUnit!, paint, style);
        })).ThrowsNothing();

    /// <summary>Checks labels can be replaced, and axes that cannot show dates have no ticks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ticks_UseTheFormatter()
    {
        var generator = new DateTimeAutomatic { LabelFormatter = static date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) };
        using var paint = Paint.NewDisposablePaint();
        generator.Regenerate(new(RecentDate, RecentDate + 1), Edge.Bottom, new(AxisLength), paint, new());
        await Assert.That(generator.Ticks).IsNotEmpty();
        await Assert.That(generator.Ticks[0].Label).IsEqualTo("2023-03-15");

        generator.Regenerate(new(RecentDate, RecentDate + 1), Edge.Bottom, new(0), paint, new());
        await Assert.That(generator.Ticks).IsEmpty();
        generator.Regenerate(new(double.NaN, RecentDate), Edge.Bottom, new(AxisLength), paint, new());
        await Assert.That(generator.Ticks).IsEmpty();
        generator.Regenerate(new(double.MinValue, double.MaxValue), Edge.Bottom, new(AxisLength), paint, new());
        await Assert.That(generator.Ticks).IsEmpty();
        await Assert.That(generator.ConvertToCoordinateSpace([DateTime.FromOADate(RecentDate)])).IsEquivalentTo([RecentDate]);
    }

    /// <summary>Checks a fixed interval stops at the last date, with one tick for each date.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixedInterval_StopsAtTheLastDate() =>
        await Assert.That(static () => Gen.Select(
            Gen.OneOf<ITimeUnit>(new Year(), new Month(), new Day(), new Hour()),
            Gen.Double[NearLastDate, PastLastDate],
            Gen.Double[0, 100]).Sample(static (unit, start, length) =>
        {
            var generator = new DateTimeFixedInterval(unit, 1, unit);
            using var paint = Paint.NewDisposablePaint();
            generator.Regenerate(new(start, start + length), Edge.Bottom, new(AxisLength), paint, new());
            return IsInOrder(generator.Ticks);
        })).ThrowsNothing();

    /// <summary>Checks each tick is in view, on a whole unit, and clear of the label before it.</summary>
    /// <param name="ticks">The ticks.</param>
    /// <param name="view">The range in view.</param>
    /// <param name="unit">The unit between ticks.</param>
    /// <param name="paint">The paint to measure labels with.</param>
    /// <param name="style">The style of the labels.</param>
    /// <returns>Whether every tick can be read.</returns>
    private static bool HasReadableTicks(Tick[] ticks, in CoordinateRange view, ITimeUnit unit, Paint paint, LabelStyle style)
    {
        for (var i = 0; i < ticks.Length; i++)
        {
            var tick = ticks[i];
            var date = DateTime.FromOADate(tick.Position);
            if (!view.Contains(tick.Position) || unit.Snap(date) != date || tick.Label != date.ToString(unit.GetDateTimeFormatString(), CultureInfo.CurrentCulture))
            {
                return false;
            }

            var gap = i is 0 ? double.PositiveInfinity : (tick.Position - ticks[i - 1].Position) / view.Length * AxisLength;
            if (gap + Tolerance < style.Measure(tick.Label, paint).Size.Width)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks each tick is after the one before it.</summary>
    /// <param name="ticks">The ticks.</param>
    /// <returns>Whether the ticks are in order without repeats.</returns>
    private static bool IsInOrder(Tick[] ticks)
    {
        for (var i = 1; i < ticks.Length; i++)
        {
            if (ticks[i].Position <= ticks[i - 1].Position)
            {
                return false;
            }
        }

        return true;
    }
}
