// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AxisRules;

/// <summary>Moves the ends of an axis to its major ticks after the view changes.</summary>
internal static class TickSnapping
{
    /// <summary>The fewest ticks that show the distance between ticks.</summary>
    private const int MinimumTicks = 2;

    /// <summary>The most times to correct a range whose ticks keep changing.</summary>
    private const int MaximumCorrections = 4;

    /// <summary>The part of a tick interval that a pan must cover before the view moves.</summary>
    private const double PanThreshold = 0.5;

    /// <summary>The rounding error allowed when comparing coordinates.</summary>
    private const double Tolerance = 1e-12;

    /// <summary>Snaps an axis whose limits differ from the last render.</summary>
    /// <param name="rp">The render.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="length">The length of the axis, in pixels.</param>
    /// <param name="startLocked">Whether the start of the axis must stay where it was.</param>
    /// <param name="endLocked">Whether the end of the axis must stay where it was.</param>
    internal static void Snap(RenderPack rp, IAxis axis, float length, bool startLocked, bool endLocked)
    {
        var before = rp.Plot.LastRender.AxisLimitsByAxis[axis];
        var after = axis.Range.ToCoordinateRange;
        if (IsClose(after.Value1, before.Value1) && IsClose(after.Value2, before.Value2))
        {
            return;
        }

        if (!TryGetTicks(rp, axis, length, after.IsInverted, out var ticks))
        {
            return;
        }

        var snapped = GetSnappedRange(before, after, ticks);
        SetRange(axis, KeepLocked(before, snapped, startLocked, endLocked));

        // A new range can change how far apart the ticks are, and the range for those ticks can change it again.
        for (var correction = 0; correction < MaximumCorrections; correction++)
        {
            if (!TryGetTicks(rp, axis, length, after.IsInverted, out var newTicks) || IsClose(newTicks.Step, ticks.Step))
            {
                return;
            }

            ticks = newTicks;
            snapped = GetRealignedRange(before, after, snapped, ticks);
            SetRange(axis, KeepLocked(before, snapped, startLocked, endLocked));
        }
    }

    /// <summary>Gets the range that ends on ticks: outside the view, or inside the old view at an end that was zoomed in.</summary>
    /// <param name="before">The range of the last render.</param>
    /// <param name="after">The range now.</param>
    /// <param name="ticks">The ticks of the range now.</param>
    /// <returns>The range.</returns>
    internal static CoordinateRange GetSnappedRange(in CoordinateRange before, in CoordinateRange after, in TickSpan ticks)
    {
        var (startMovedIn, endMovedIn) = GetMovedIn(before, after);
        var isPan = startMovedIn != endMovedIn && !IsClose(after.Value1, before.Value1) && !IsClose(after.Value2, before.Value2);
        if (isPan && Math.Abs(after.Value2 - before.Value2) < Math.Abs(ticks.Step) * PanThreshold)
        {
            return before;
        }

        var start = ticks.First - ticks.Step;
        var end = ticks.Last + ticks.Step;
        var direction = Math.Sign(ticks.Step);

        // The distances are signed, so a step longer than the old view cannot jump past the place to stop.
        while (endMovedIn && (end - before.Value1) * direction >= before.Length)
        {
            end -= ticks.Step;
        }

        while (startMovedIn && (before.Value2 - start) * direction >= before.Length)
        {
            start += ticks.Step;
        }

        return new(start, end);
    }

    /// <summary>Moves the ends of a snapped range onto ticks that have changed.</summary>
    /// <param name="before">The range of the last render.</param>
    /// <param name="after">The range before snapping.</param>
    /// <param name="snapped">The snapped range.</param>
    /// <param name="ticks">The ticks of the snapped range.</param>
    /// <returns>The range.</returns>
    private static CoordinateRange GetRealignedRange(in CoordinateRange before, in CoordinateRange after, in CoordinateRange snapped, in TickSpan ticks)
    {
        var (startMovedIn, endMovedIn) = GetMovedIn(before, after);
        return new(
            startMovedIn || IsClose(snapped.Value1, ticks.First) ? ticks.First : ticks.First - ticks.Step,
            endMovedIn || IsClose(snapped.Value2, ticks.Last) ? ticks.Last : ticks.Last + ticks.Step);
    }

    /// <summary>Checks which ends moved closer to the opposite end of the old range. Neither does when the axis turns around.</summary>
    /// <param name="before">The range of the last render.</param>
    /// <param name="after">The range now.</param>
    /// <returns>Whether the start and the end moved in.</returns>
    private static (bool Start, bool End) GetMovedIn(in CoordinateRange before, in CoordinateRange after) =>
        before.IsInverted == after.IsInverted
            ? (Math.Abs(after.Value1 - before.Value2) < before.Length, Math.Abs(after.Value2 - before.Value1) < before.Length)
            : (false, false);

    /// <summary>Puts locked ends back.</summary>
    /// <param name="before">The range of the last render.</param>
    /// <param name="range">The new range.</param>
    /// <param name="startLocked">Whether the start is locked.</param>
    /// <param name="endLocked">Whether the end is locked.</param>
    /// <returns>The range.</returns>
    private static CoordinateRange KeepLocked(in CoordinateRange before, in CoordinateRange range, bool startLocked, bool endLocked) =>
        new(startLocked ? before.Value1 : range.Value1, endLocked ? before.Value2 : range.Value2);

    /// <summary>Sets the range of an axis, unless it has no length.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="range">The range.</param>
    private static void SetRange(IAxis axis, in CoordinateRange range)
    {
        if (IsClose(range.Value1, range.Value2))
        {
            return;
        }

        axis.Range.Set(range);
    }

    /// <summary>Creates the ticks of an axis and finds the major ones at each end.</summary>
    /// <param name="rp">The render.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="length">The length of the axis, in pixels.</param>
    /// <param name="inverted">Whether values fall along the axis.</param>
    /// <param name="ticks">The ticks, in the direction of the axis.</param>
    /// <returns>Whether there are enough ticks.</returns>
    private static bool TryGetTicks(RenderPack rp, IAxis axis, float length, bool inverted, out TickSpan ticks)
    {
        axis.RegenerateTicks(new(length), rp.Paint);
        var positions = new List<double>();
        foreach (var tick in axis.TickGenerator.Ticks)
        {
            if (tick.IsMajor)
            {
                positions.Add(tick.Position);
            }
        }

        if (positions.Count < MinimumTicks)
        {
            ticks = default;
            return false;
        }

        positions.Sort();
        var step = positions[1] - positions[0];
        ticks = inverted ? new(positions[^1], positions[0], -step) : new(positions[0], positions[^1], step);
        return true;
    }

    /// <summary>Compares two coordinates, allowing for rounding.</summary>
    /// <param name="first">The first coordinate.</param>
    /// <param name="second">The second coordinate.</param>
    /// <returns>Whether they are the same.</returns>
    private static bool IsClose(double first, double second) =>
        Math.Abs(first - second) <= Tolerance * Math.Max(1, Math.Max(Math.Abs(first), Math.Abs(second)));

    /// <summary>The major ticks of an axis, in the direction of the axis.</summary>
    /// <param name="First">The tick nearest the start.</param>
    /// <param name="Last">The tick nearest the end.</param>
    /// <param name="Step">The distance from one tick to the next, which is negative on a reversed axis.</param>
    internal readonly record struct TickSpan(double First, double Last, double Step);
}
