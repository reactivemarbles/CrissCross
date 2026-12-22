// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.AxisRules;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks each axis rule gives the view it promises, on normal and reversed axes.</summary>
public sealed class AxisRulePropertyTests
{
    /// <summary>The default width of a drawing.</summary>
    private const int Width = 400;

    /// <summary>The default height of a drawing.</summary>
    private const int Height = 300;

    /// <summary>The largest value on an axis.</summary>
    private const int MaximumValue = 100;

    /// <summary>Half of the distance between whole numbers.</summary>
    private const double HalfUnit = 0.5;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Makes ranges, half of them reversed.</summary>
    private static readonly Gen<CoordinateRange> _ranges =
        from start in Gen.Int[-MaximumValue, MaximumValue]
        from length in Gen.Int[1, MaximumValue]
        from reversed in Gen.Bool
        select reversed ? new CoordinateRange(start + length, start) : new CoordinateRange(start, start + length);

    /// <summary>Makes a view, and limits for a rule to apply.</summary>
    private static readonly Gen<(CoordinateRange X, CoordinateRange Y, CoordinateRange LimitX, CoordinateRange LimitY)> _views =
        Gen.Select(_ranges, _ranges, _ranges.Select(static range => range.Rectified()), _ranges.Select(static range => range.Rectified()));

    /// <summary>Makes a view, limits to move it to, and which ends are locked. A locked end never meets the other end, as that leaves no axis.</summary>
    private static readonly Gen<((CoordinateRange X, CoordinateRange Y, CoordinateRange LimitX, CoordinateRange LimitY) View, bool LocksStart, bool LocksEnd)> _snapViews =
        Gen.Select(Gen.Select(_ranges, _ranges, _ranges, _ranges, static (x, y, limitX, limitY) => (X: x, Y: y, LimitX: limitX, LimitY: limitY)), Gen.Bool, Gen.Bool)
            .Where(static input => HasLength(input.Item1.X, input.Item1.LimitX, input.Item2, input.Item3) && HasLength(input.Item1.Y, input.Item1.LimitY, input.Item2, input.Item3));

    /// <summary>Checks a maximum boundary keeps the view inside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumBoundary_HoldsTheView()
    {
        var checks = PropertyCheck.Holds(_views, static view => Applies(
            view.X,
            view.Y,
            plot => new MaximumBoundary(plot.Axes.Bottom, plot.Axes.Left, new(view.LimitX, view.LimitY)),
            (x, y) => Holds(view.LimitX, x) && Holds(view.LimitY, y) && (!Holds(view.LimitX, view.X) || IsSame(x, view.X))));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a minimum boundary is always in view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinimumBoundary_IsHeldByTheView()
    {
        var checks = PropertyCheck.Holds(_views, static view => Applies(
            view.X,
            view.Y,
            plot => new MinimumBoundary(plot.Axes.Bottom, plot.Axes.Left, new(view.LimitX, view.LimitY)),
            (x, y) => Holds(x, view.LimitX) && Holds(y, view.LimitY) && (!Holds(view.X, view.LimitX) || IsSame(x, view.X))));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks span rules change the length of the view around its middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpanRules_LimitTheLength()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
            Applies(
                view.X,
                view.Y,
                plot => new MaximumSpan(plot.Axes.Bottom, plot.Axes.Left, view.LimitX.Span, view.LimitY.Span),
                (x, y) => IsLength(x, view.X, Math.Min(view.X.Length, view.LimitX.Length)) && IsLength(y, view.Y, Math.Min(view.Y.Length, view.LimitY.Length)))
            && Applies(
                view.X,
                view.Y,
                plot => new MinimumSpan(plot.Axes.Bottom, plot.Axes.Left, view.LimitX.Span, view.LimitY.Span),
                (x, y) => IsLength(x, view.X, Math.Max(view.X.Length, view.LimitX.Length)) && IsLength(y, view.Y, Math.Max(view.Y.Length, view.LimitY.Length))));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks square rules make a unit the same size along both axes, without moving the middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareRules_MakeUnitsEqual()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
            Applies(view.X, view.Y, static plot => new SquarePreserveX(plot.Axes.Bottom, plot.Axes.Left), (x, y) => IsSame(x, view.X) && IsSquare(x, y) && IsClose(y.Center, view.Y.Center))
            && Applies(view.X, view.Y, static plot => new SquarePreserveY(plot.Axes.Bottom, plot.Axes.Left), (x, y) => IsSame(y, view.Y) && IsSquare(x, y) && IsClose(x.Center, view.X.Center))
            && Applies(view.X, view.Y, static plot => new SquareZoomOut(plot.Axes.Bottom, plot.Axes.Left), (x, y) => IsSquare(x, y) && Holds(x, view.X) && Holds(y, view.Y)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks locking rules fix what they name and leave the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LockRules_FixWhatTheyName()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            // The other limits are whole numbers, so a locked edge never meets the opposite one.
            var value = view.LimitX.Min + HalfUnit;
            return Locks(view.X, view.Y, plot => new LockedLeft(plot.Axes.Bottom, value), (x, y) => IsSame(x, new(value, view.X.Value2)) && IsSame(y, view.Y))
                && Locks(view.X, view.Y, plot => new LockedRight(plot.Axes.Bottom, value), (x, y) => IsSame(x, new(view.X.Value1, value)) && IsSame(y, view.Y))
                && Locks(view.X, view.Y, plot => new LockedBottom(plot.Axes.Left, value), (x, y) => IsSame(y, new(value, view.Y.Value2)) && IsSame(x, view.X))
                && Locks(view.X, view.Y, plot => new LockedTop(plot.Axes.Left, value), (x, y) => IsSame(y, new(view.Y.Value1, value)) && IsSame(x, view.X))
                && Locks(view.X, view.Y, plot => new LockedHorizontal(plot.Axes.Bottom, view.LimitX.Min, view.LimitX.Max), (x, y) => IsSame(x, view.LimitX) && IsSame(y, view.Y))
                && Locks(view.X, view.Y, plot => new LockedVertical(plot.Axes.Left, view.LimitY.Min, view.LimitY.Max), (x, y) => IsSame(y, view.LimitY) && IsSame(x, view.X))
                && Applies(view.X, view.Y, plot => new LockedCenterX(plot.Axes.Bottom, value), (x, _) => IsClose(x.Center, value) && IsClose(x.Length, view.X.Length))
                && Applies(view.X, view.Y, plot => new LockedCenterY(plot.Axes.Left, value), (_, y) => IsClose(y.Center, value) && IsClose(y.Length, view.Y.Length));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a new view snaps to the ticks, except at a locked edge.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapRules_EndOnTicks()
    {
        var checks = PropertyCheck.Holds(_snapViews, static input =>
        {
            var (view, locksStart, locksEnd) = input;
            using var plot = Open(view.X, view.Y, hasTicks: true);
            plot.Axes.Rules.Add(new SnapToTicksX(plot.Axes.Bottom));
            plot.Axes.Rules.Add(new SnapToTicksY(plot.Axes.Left));
            if (locksStart)
            {
                plot.Axes.Rules.Add(new LockedLeft(plot.Axes.Bottom, view.X.Value1));
                plot.Axes.Rules.Add(new LockedBottom(plot.Axes.Left, view.Y.Value1));
            }

            if (locksEnd)
            {
                plot.Axes.Rules.Add(new LockedRight(plot.Axes.Bottom, view.X.Value2));
                plot.Axes.Rules.Add(new LockedTop(plot.Axes.Left, view.Y.Value2));
            }

            plot.Axes.SetLimits(view.LimitX.Value1, view.LimitX.Value2, view.LimitY.Value1, view.LimitY.Value2);
            plot.DrawLayout();
            return Snaps(plot.Axes.Bottom, view.X, view.LimitX, locksStart, locksEnd) && Snaps(plot.Axes.Left, view.Y, view.LimitY, locksStart, locksEnd);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks fixing the horizontal or vertical axis also stops it snapping.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapRules_LeaveLockedAxesAlone()
    {
        using var plot = Open(new(0, 1), new(0, 1), hasTicks: true);
        var locked = new CoordinateRange(1.0 / MaximumValue, 1);
        plot.Axes.Rules.Add(new LockedHorizontal(plot.Axes.Bottom, locked.Min, locked.Max));
        plot.Axes.Rules.Add(new LockedVertical(plot.Axes.Left, locked.Min, locked.Max));
        plot.Axes.Rules.Add(new SnapToTicksX(plot.Axes.Bottom));
        plot.Axes.Rules.Add(new SnapToTicksY(plot.Axes.Left));

        plot.DrawLayout();

        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(locked, locked));
    }

    /// <summary>Checks expanding to fit the data never hides anything, and keeps a reversed axis reversed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleExpand_OnlyGrowsTheView()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            using var plot = Open(view.X, view.Y);
            _ = plot.Add.Marker(view.LimitX.Min, view.LimitY.Max);
            plot.Axes.AutoScaleExpandX();
            var x = plot.Axes.Bottom.Range.ToCoordinateRange;
            var onlyX = IsSame(plot.Axes.Left.Range.ToCoordinateRange, view.Y);
            plot.Axes.AutoScaleExpandY();
            plot.Axes.AutoScaleExpand();
            var y = plot.Axes.Left.Range.ToCoordinateRange;
            return onlyX
                && Holds(x, view.X)
                && Holds(y, view.Y)
                && x.Contains(view.LimitX.Min)
                && y.Contains(view.LimitY.Max)
                && x.IsInverted == view.X.IsInverted
                && y.IsInverted == view.Y.IsInverted;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Draws a view with a rule, and checks the result keeps its direction.</summary>
    /// <param name="x">The horizontal range before.</param>
    /// <param name="y">The vertical range before.</param>
    /// <param name="create">Creates the rule.</param>
    /// <param name="check">Checks the ranges after.</param>
    /// <returns>Whether the check passes and both axes keep their direction.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Applies(in CoordinateRange x, in CoordinateRange y, Func<Plot, IAxisRule> create, Func<CoordinateRange, CoordinateRange, bool> check)
    {
        var (reversedX, reversedY) = (x.IsInverted, y.IsInverted);
        return Locks(x, y, create, (newX, newY) => newX.IsInverted == reversedX && newY.IsInverted == reversedY && check(newX, newY));
    }

    /// <summary>Draws a view with a rule, and checks the result.</summary>
    /// <param name="x">The horizontal range before.</param>
    /// <param name="y">The vertical range before.</param>
    /// <param name="create">Creates the rule.</param>
    /// <param name="check">Checks the ranges after.</param>
    /// <returns>Whether the check passes.</returns>
    private static bool Locks(in CoordinateRange x, in CoordinateRange y, Func<Plot, IAxisRule> create, Func<CoordinateRange, CoordinateRange, bool> check)
    {
        using var plot = Open(x, y);
        plot.Axes.Rules.Add(create(plot));
        plot.DrawLayout();
        return check(plot.Axes.Bottom.Range.ToCoordinateRange, plot.Axes.Left.Range.ToCoordinateRange);
    }

    /// <summary>Opens a plot with a square drawing area.</summary>
    /// <param name="x">The horizontal range.</param>
    /// <param name="y">The vertical range.</param>
    /// <param name="hasTicks">Whether the axes have ticks. Measuring their labels takes most of the time.</param>
    /// <returns>The plot, drawn once.</returns>
    private static Plot Open(in CoordinateRange x, in CoordinateRange y, bool hasTicks = false)
    {
        var plot = new Plot();
        if (!hasTicks)
        {
            plot.Axes.Bottom.TickGenerator = new EmptyTickGenerator();
            plot.Axes.Left.TickGenerator = new EmptyTickGenerator();
        }

        plot.Layout.Fixed(new PixelRect(Width - Height, Width, Height, 0));
        _ = plot.Add.Marker(x.Center, y.Center);
        plot.Axes.SetLimits(x.Value1, x.Value2, y.Value1, y.Value2);
        plot.DrawLayout();
        return plot;
    }

    /// <summary>Checks the ends of an axis are where its ticks are, or where they are locked. A view that does not change, or pans less than a tick, may stay as it was.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="before">The range before.</param>
    /// <param name="wanted">The range asked for.</param>
    /// <param name="locksStart">Whether the start is locked.</param>
    /// <param name="locksEnd">Whether the end is locked.</param>
    /// <returns>Whether both ends are right.</returns>
    private static bool Snaps(IAxis axis, in CoordinateRange before, in CoordinateRange wanted, bool locksStart, bool locksEnd)
    {
        var ticks = Array.FindAll(axis.TickGenerator.Ticks, static tick => tick.IsMajor);
        var spacing = Math.Abs(ticks[1].Position - ticks[0].Position);
        var asked = Lock(before, wanted, locksStart, locksEnd);
        if (MayStay(before, asked, spacing) && IsSame(axis.Range.ToCoordinateRange, before))
        {
            return true;
        }

        return (axis.Min > axis.Max) == asked.IsInverted
            && (locksStart ? IsClose(axis.Min, before.Value1) : IsClose(Math.IEEERemainder(axis.Min, spacing), 0))
            && (locksEnd ? IsClose(axis.Max, before.Value2) : IsClose(Math.IEEERemainder(axis.Max, spacing), 0));
    }

    /// <summary>Puts the locked ends of a range back.</summary>
    /// <param name="before">The range before.</param>
    /// <param name="wanted">The range asked for.</param>
    /// <param name="locksStart">Whether the start is locked.</param>
    /// <param name="locksEnd">Whether the end is locked.</param>
    /// <returns>The range.</returns>
    private static CoordinateRange Lock(in CoordinateRange before, in CoordinateRange wanted, bool locksStart, bool locksEnd) =>
        new(locksStart ? before.Value1 : wanted.Value1, locksEnd ? before.Value2 : wanted.Value2);

    /// <summary>Checks an axis still has a length once its locked ends are put back.</summary>
    /// <param name="before">The range before.</param>
    /// <param name="limits">The limits to move to.</param>
    /// <param name="locksStart">Whether the start is locked.</param>
    /// <param name="locksEnd">Whether the end is locked.</param>
    /// <returns>Whether it does.</returns>
    private static bool HasLength(in CoordinateRange before, in CoordinateRange limits, bool locksStart, bool locksEnd) =>
        Lock(before, limits, locksStart, locksEnd).Length > 0;

    /// <summary>Checks a view does not change, or pans less than a tick.</summary>
    /// <param name="before">The range before.</param>
    /// <param name="asked">The range asked for, once locked edges are put back.</param>
    /// <param name="spacing">The distance between ticks.</param>
    /// <returns>Whether the view may stay as it was.</returns>
    private static bool MayStay(in CoordinateRange before, in CoordinateRange asked, double spacing)
    {
        var (startShift, endShift) = (asked.Value1 - before.Value1, asked.Value2 - before.Value2);
        return IsSame(asked, before) || (startShift * endShift > 0 && Math.Abs(endShift) < spacing);
    }

    /// <summary>Checks one range holds another.</summary>
    /// <param name="outer">The outer range.</param>
    /// <param name="inner">The inner range.</param>
    /// <returns>Whether it does.</returns>
    private static bool Holds(in CoordinateRange outer, in CoordinateRange inner) => inner.Min >= outer.Min - Tolerance && inner.Max <= outer.Max + Tolerance;

    /// <summary>Checks a range has a length and the same middle as before.</summary>
    /// <param name="range">The range.</param>
    /// <param name="before">The range before.</param>
    /// <param name="length">The length.</param>
    /// <returns>Whether it does.</returns>
    private static bool IsLength(in CoordinateRange range, in CoordinateRange before, double length) => IsClose(range.Length, length) && IsClose(range.Center, before.Center);

    /// <summary>Checks a unit has the same size on both axes. The drawing area is square.</summary>
    /// <param name="x">The horizontal range.</param>
    /// <param name="y">The vertical range.</param>
    /// <returns>Whether it does.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsSquare(in CoordinateRange x, in CoordinateRange y) => IsClose(x.Length, y.Length);

    /// <summary>Checks two ranges have the same ends.</summary>
    /// <param name="actual">The range found.</param>
    /// <param name="expected">The range wanted.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsSame(in CoordinateRange actual, in CoordinateRange expected) => IsClose(actual.Value1, expected.Value1) && IsClose(actual.Value2, expected.Value2);

    /// <summary>Compares two values, allowing for rounding.</summary>
    /// <param name="actual">The value found.</param>
    /// <param name="expected">The value wanted.</param>
    /// <returns>Whether they are close.</returns>
    private static bool IsClose(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;
}
