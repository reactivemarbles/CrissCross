// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Calculates the positions on a round dial. Angles are in degrees, clockwise from the right.</summary>
internal static class GaugeGeometry
{
    /// <summary>The degrees in a half turn, used to convert angles to radians.</summary>
    private const double SemiCircleDegrees = 180.0;

    /// <summary>The divisor that finds the middle of two angles.</summary>
    private const double MiddleDivisor = 2.0;

    /// <summary>The number of reading change checks per second.</summary>
    private const int DetectionChecksPerSecond = 2;

    /// <summary>The pointer animation time for each degree, in milliseconds.</summary>
    private const int MillisecondsPerDegree = 6;

    /// <summary>The largest number of divisions that a scale draws.</summary>
    private const int MaximumDivisions = 1_000;

    /// <summary>The largest number of decimal places that rounding accepts.</summary>
    private const int MaximumPrecision = 15;

    /// <summary>The part of a division that a rounding error may take away.</summary>
    private const double DivisionTolerance = 1E-9;

    /// <summary>Finds how far a value is along the scale.</summary>
    /// <param name="value">The value. The result stays on the scale for values outside it.</param>
    /// <param name="minimum">The lower limit of the scale.</param>
    /// <param name="maximum">The upper limit of the scale.</param>
    /// <param name="sweepAngle">The angle that the whole scale covers.</param>
    /// <returns>The angle from the start of the scale. It is zero for a scale without length.</returns>
    internal static double GetSweepOffset(double value, double minimum, double maximum, double sweepAngle) =>
        maximum > minimum && !double.IsNaN(value)
            ? (Math.Clamp(value, minimum, maximum) - minimum) / (maximum - minimum) * sweepAngle
            : 0;

    /// <summary>Limits the optimal range to the scale.</summary>
    /// <param name="minimum">The lower limit of the scale.</param>
    /// <param name="maximum">The upper limit of the scale.</param>
    /// <param name="start">The requested start of the optimal range.</param>
    /// <param name="end">The requested end of the optimal range.</param>
    /// <returns>The part of the range on the scale. The end is not lower than the start.</returns>
    internal static (double Start, double End) GetOptimalRange(double minimum, double maximum, double start, double end)
    {
        var first = Math.Min(Math.Max(start, minimum), maximum);
        return (first, Math.Max(first, Math.Min(end, maximum)));
    }

    /// <summary>Finds the part of the scale that holds a reading.</summary>
    /// <param name="value">The reading.</param>
    /// <param name="optimalRange">The optimal range. Both limits belong to it.</param>
    /// <returns>The part of the scale.</returns>
    internal static GaugeRange GetRange(double value, (double Start, double End) optimalRange)
    {
        if (value > optimalRange.End)
        {
            return GaugeRange.Above;
        }

        return value < optimalRange.Start ? GaugeRange.Below : GaugeRange.Optimal;
    }

    /// <summary>Limits a number of divisions to one that a scale can draw.</summary>
    /// <param name="divisions">The requested number. It can have a fraction.</param>
    /// <returns>The number, or zero if the request is not a positive number.</returns>
    internal static double GetDivisionCount(double divisions) => divisions > 0 ? Math.Min(divisions, MaximumDivisions) : 0;

    /// <summary>Counts the ticks that fit on part of a scale, without the one at its start.</summary>
    /// <param name="divisions">The length of the part, in divisions between ticks.</param>
    /// <returns>The number of whole divisions.</returns>
    internal static int CountTicks(double divisions) => (int)Math.Floor(divisions + DivisionTolerance);

    /// <summary>Counts the minor ticks inside one major division.</summary>
    /// <param name="majorIndex">The zero-based number of the major division.</param>
    /// <param name="majorDivisions">The number of major divisions on the scale.</param>
    /// <param name="minorDivisions">The number of minor divisions in each major division.</param>
    /// <returns>The number of ticks. It leaves out places with a major tick and places after the end of the scale.</returns>
    internal static int CountMinorTicks(int majorIndex, double majorDivisions, double minorDivisions)
    {
        var inside = (int)Math.Ceiling(minorDivisions - DivisionTolerance) - 1;
        return Math.Max(0, Math.Min(inside, CountTicks((majorDivisions - majorIndex) * minorDivisions)));
    }

    /// <summary>Gets the value at a major tick.</summary>
    /// <param name="index">The zero-based number of the tick.</param>
    /// <param name="divisions">The number of major divisions on the scale.</param>
    /// <param name="minimum">The lower limit of the scale.</param>
    /// <param name="maximum">The upper limit of the scale.</param>
    /// <param name="precision">The number of decimal places to keep.</param>
    /// <returns>The value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double GetTickValue(int index, double divisions, double minimum, double maximum, int precision) =>
        Math.Round(minimum + ((maximum - minimum) * index / divisions), Math.Clamp(precision, 0, MaximumPrecision));

    /// <summary>Finds a point at a given angle and distance from a center.</summary>
    /// <param name="center">The horizontal and vertical position of the center.</param>
    /// <param name="radius">The distance from the center.</param>
    /// <param name="angle">The angle.</param>
    /// <returns>The position of the point.</returns>
    internal static (double X, double Y) GetPoint(double center, double radius, double angle)
    {
        var (sine, cosine) = Math.SinCos(angle * Math.PI / SemiCircleDegrees);
        return (center + (radius * cosine), center + (radius * sine));
    }

    /// <summary>Finds the angle halfway between two angles.</summary>
    /// <param name="start">One angle.</param>
    /// <param name="end">The other angle.</param>
    /// <returns>The angle in the middle.</returns>
    internal static double GetMiddle(double start, double end) => start + ((end - start) / MiddleDivisor);

    /// <summary>Gets how long the pointer takes for a turn.</summary>
    /// <param name="from">The angle at the start of the turn.</param>
    /// <param name="to">The angle at the end of the turn.</param>
    /// <returns>The time. It grows with the angle.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static TimeSpan GetPointerDuration(double from, double to) =>
        TimeSpan.FromMilliseconds(Math.Abs(to - from) * MillisecondsPerDegree);

    /// <summary>Decides whether a reading that does not change is an error.</summary>
    /// <param name="hasChanged">True if the reading changed since the last check.</param>
    /// <param name="unchangedChecks">The number of checks in a row without a change.</param>
    /// <param name="timeOutSeconds">How long a reading can stay the same.</param>
    /// <returns>The new number of checks, and true for an error, false for none, or null to leave the display alone.</returns>
    internal static (int UnchangedChecks, bool? IsError) CheckReading(bool hasChanged, int unchangedChecks, int timeOutSeconds)
    {
        if (hasChanged)
        {
            return (0, false);
        }

        var checks = unchangedChecks + 1;
        return checks >= (long)timeOutSeconds * DetectionChecksPerSecond ? (0, true) : (checks, null);
    }
}
