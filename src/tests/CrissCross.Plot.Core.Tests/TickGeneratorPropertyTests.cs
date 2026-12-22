// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.TimeUnits;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the ticks of fixed, manual, price and log axes.</summary>
public sealed class TickGeneratorPropertyTests
{
    /// <summary>The largest position on an axis.</summary>
    private const int MaximumPosition = 100;

    /// <summary>The most days or steps in a sample.</summary>
    private const int MaximumSteps = 40;

    /// <summary>The days from a date in November to the same day number in December.</summary>
    private const int DaysInNovember = 30;

    /// <summary>The most gaps after the first one, so that the prices still span less than 45 days.</summary>
    private const int LaterGaps = 6;

    /// <summary>The furthest that two ways of working out a position may differ.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>The first day of a date axis.</summary>
    private static readonly DateTime FirstDay = new(2_023, 11, 28, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>The steps between one and ten that a log axis marks.</summary>
    private static readonly double[] LogSteps = [2, 4, 6, 8];

    /// <summary>Makes a position on an axis.</summary>
    private static readonly Gen<int> Positions = Gen.Int[-MaximumPosition, MaximumPosition];

    /// <summary>Checks a fixed interval gives every multiple in view, from either end of the axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NumericInterval_GivesEveryMultipleInView() =>
        await Assert.That(static () => Gen.Select(Positions, Positions, Gen.Int[1, MaximumSteps]).Sample(static (start, end, interval) =>
        {
            var positions = GetPositions(new NumericFixedInterval(interval), new(start, end));
            Array.Sort(positions);
            List<double> expected = [];
            for (var position = Math.Min(start, end); position <= Math.Max(start, end); position++)
            {
                if (position % interval == 0)
                {
                    expected.Add(position);
                }
            }

            return positions.AsSpan().SequenceEqual(expected.ToArray());
        })).ThrowsNothing();

    /// <summary>Checks daily ticks start where they are told, and hourly ticks fill the gaps without covering a day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateInterval_GivesDaysAndHours() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, MaximumSteps], Gen.Int[1, MaximumSteps]).Sample(static (startHour, hours) =>
        {
            const int HoursPerDay = 24;
            const int MinorHours = 6;
            var start = FirstDay.AddHours(startHour);
            DateTimeFixedInterval generator = new(new Day(), 1, new Hour(), MinorHours, new Day().Snap) { LabelFormatter = static date => date.ToString("dd", CultureInfo.InvariantCulture) };
            var ticks = Regenerate(generator, new(start.ToOADate(), start.AddHours(hours).ToOADate()));
            var expected = 0;
            for (var hour = startHour; hour <= startHour + hours; hour++)
            {
                if (hour % MinorHours != 0)
                {
                    continue;
                }

                expected++;
                var date = FirstDay.AddHours(hour);
                var isDay = hour % HoursPerDay == 0;
                var match = Array.Find(ticks, tick => Math.Abs(tick.Position - date.ToOADate()) < Tolerance);
                if (match.IsMajor != isDay || (isDay && match.Label != date.ToString("dd", CultureInfo.InvariantCulture)))
                {
                    return false;
                }
            }

            return ticks.Length == expected;
        })).ThrowsNothing();

    /// <summary>Checks an interval that is far too small for the axis stops at the tick limit.</summary>
    /// <param name="hasMinorTicks">Whether the small interval is for the minor ticks.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task DateInterval_StopsAtTheLimit(bool hasMinorTicks)
    {
        DateTimeFixedInterval generator = hasMinorTicks ? new(new Year(), 1, new Millisecond()) : new(new Millisecond());
        generator.MaxTickCount = MaximumSteps;
        var ticks = Regenerate(generator, new(FirstDay.ToOADate(), FirstDay.AddYears(1).ToOADate()));

        await Assert.That(ticks.Length).IsLessThanOrEqualTo(MaximumSteps);
    }

    /// <summary>Checks dates become the same numbers that an axis uses.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateInterval_ConvertsDates()
    {
        List<double> numbers = [.. new DateTimeFixedInterval(new Day()).ConvertToCoordinateSpace([FirstDay])];

        await Assert.That(numbers.Count).IsEqualTo(1);
        await Assert.That(numbers[0]).IsEqualTo(FirstDay.ToOADate());
    }

    /// <summary>Checks added dates show only while they are in view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ManualDates_ShowOnlyInView()
    {
        const string Label = "Start";
        const int DaysInView = 2;
        DateTimeManual generator = new([FirstDay], [Label]);
        generator.AddMinor(FirstDay.AddDays(1));
        generator.AddMajor(FirstDay.AddDays(MaximumSteps), Label);
        var ticks = Regenerate(generator, new(FirstDay.ToOADate(), FirstDay.AddDays(DaysInView).ToOADate()));

        await Assert.That(ticks.Length).IsEqualTo(DaysInView);
        await Assert.That(ticks[0].IsMajor && ticks[0].Label == Label).IsTrue();
        await Assert.That(ticks[1].IsMajor).IsFalse();
        await Assert.That(Regenerate(new DateTimeManual(ticks), new(0, 1)).Length).IsEqualTo(0);
        await Assert.That(static () => new DateTimeManual([FirstDay], [])).Throws<ArgumentException>();
    }

    /// <summary>Checks a price axis marks each new day with its number, or with the month when that is new too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceDays_AreMarkedWhenTheyChange() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(0, 1, DaysInNovember), Gen.Int[0, 2].Array[0, LaterGaps]).Sample(static (firstGap, gaps) =>
        {
            var dates = MakeDates([firstGap, .. gaps]);
            var ticks = Regenerate(new FinancialTickGenerator(dates), new(0, dates.Length - 1));
            return HasTickPerChange(ticks, dates, static date => date, static (date, isNewMonth) => isNewMonth ? date.ToString("MMM") : date.Day.ToString());
        })).ThrowsNothing();

    /// <summary>Checks a longer price axis marks each new month, even when a year passes between two prices.</summary>
    /// <param name="firstGap">The days between the first two prices.</param>
    /// <param name="secondGap">The days between the last two prices.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(60, 1)]
    [Arguments(1, 60)]
    [Arguments(366, 40)]
    public async Task PriceMonths_AreMarkedWhenTheyChange(int firstGap, int secondGap)
    {
        var dates = MakeDates([firstGap, secondGap]);
        var ticks = Regenerate(new FinancialTickGenerator(dates), new(0, dates.Length - 1));

        await Assert.That(HasTickPerChange(ticks, dates, static date => new(date.Year, date.Month, 1, 0, 0, 0, DateTimeKind.Unspecified), static (date, _) => date.ToString("MMM"))).IsTrue();
    }

    /// <summary>Checks a price axis has no ticks without prices, without two prices in view, or over many years.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceAxis_CanBeEmpty()
    {
        const int ManyYears = 3_000;
        var dates = MakeDates([1, 1]);

        await Assert.That(Regenerate(new FinancialTickGenerator([]), new(0, 1)).Length).IsEqualTo(0);
        await Assert.That(Regenerate(new FinancialTickGenerator(dates), new(MaximumPosition, MaximumPosition + 1)).Length).IsEqualTo(0);
        await Assert.That(Regenerate(new FinancialTickGenerator(MakeDates([ManyYears])), new(0, 1)).Length).IsEqualTo(0);
    }

    /// <summary>Checks log minor ticks sit at even steps between two powers of ten.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LogMinorTicks_AreEvenBetweenPowers()
    {
        const double LogBase = 10;
        const int Decimals = 6;
        List<double> values = [];
        foreach (var position in new LogMinorTickGenerator().GetMinorTicks([0, 1], new(0, 1)))
        {
            if (position is > 0 and < 1)
            {
                values.Add(Math.Round(Math.Pow(LogBase, position), Decimals));
            }
        }

        await Assert.That(values.ToArray().SequenceEqual(LogSteps)).IsTrue();
    }

    /// <summary>Checks log minor ticks need two different major ticks in order.</summary>
    /// <param name="first">The first major tick.</param>
    /// <param name="second">The second major tick.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1, 1)]
    [Arguments(2, 1)]
    public async Task LogMinorTicks_NeedRisingMajorTicks(double first, double second)
    {
        LogMinorTickGenerator generator = new();

        await Assert.That(generator.GetMinorTicks([first, second], new(0, 1)).GetEnumerator().MoveNext()).IsFalse();
        await Assert.That(generator.GetMinorTicks([first], new(0, 1)).GetEnumerator().MoveNext()).IsFalse();
        await Assert.That(static () => new LogMinorTickGenerator { Divisions = 0 }.GetMinorTicks([0, 1], new(0, 1))).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks there is a labelled tick at every date that differs from the one before, and nowhere else.</summary>
    /// <param name="ticks">The ticks.</param>
    /// <param name="dates">The dates.</param>
    /// <param name="round">Rounds a date to the unit of the ticks.</param>
    /// <param name="label">Makes the label of a date, given whether its month is new.</param>
    /// <returns><see langword="true"/> when the ticks match; otherwise, <see langword="false"/>.</returns>
    private static bool HasTickPerChange(Tick[] ticks, DateTime[] dates, Func<DateTime, DateTime> round, Func<DateTime, bool, string> label)
    {
        var next = 0;
        for (var i = 1; i < dates.Length; i++)
        {
            if (round(dates[i]) == round(dates[i - 1]))
            {
                continue;
            }

            var isNewMonth = dates[i].ToString("yyyyMM", CultureInfo.InvariantCulture) != dates[i - 1].ToString("yyyyMM", CultureInfo.InvariantCulture);
            if (next >= ticks.Length || !Exactly.Same(ticks[next].Position, i) || ticks[next].Label != label(dates[i], isNewMonth))
            {
                return false;
            }

            next++;
        }

        return next == ticks.Length;
    }

    /// <summary>Makes dates from the days between them.</summary>
    /// <param name="gaps">The days between each date and the next.</param>
    /// <returns>The dates.</returns>
    private static DateTime[] MakeDates(int[] gaps)
    {
        var dates = new DateTime[gaps.Length + 1];
        dates[0] = FirstDay;
        for (var i = 0; i < gaps.Length; i++)
        {
            dates[i + 1] = dates[i].AddDays(gaps[i]);
        }

        return dates;
    }

    /// <summary>Makes the ticks for a range of a horizontal axis.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="range">The range.</param>
    /// <returns>The ticks.</returns>
    private static Tick[] Regenerate(ITickGenerator generator, in CoordinateRange range)
    {
        using var paint = Paint.NewDisposablePaint();
        generator.Regenerate(range, Edge.Bottom, new(MaximumPosition), paint, new());
        return generator.Ticks;
    }

    /// <summary>Makes the tick positions for a range of a horizontal axis.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="range">The range.</param>
    /// <returns>The positions.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double[] GetPositions(ITickGenerator generator, in CoordinateRange range) =>
        Array.ConvertAll(Regenerate(generator, range), static tick => tick.Position);
}
