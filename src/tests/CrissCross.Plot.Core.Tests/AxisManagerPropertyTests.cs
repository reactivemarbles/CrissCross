// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that setting, turning, moving and zooming the view does what it says on any view.</summary>
public sealed class AxisManagerPropertyTests
{
    /// <summary>The largest error allowed, as a part of the visible range.</summary>
    private const double Tolerance = 1e-4;

    /// <summary>The largest value on an axis.</summary>
    private const int MaximumValue = 100;

    /// <summary>The start of the part of the drawing where the cursor moves.</summary>
    private const int Near = 120;

    /// <summary>The end of the part of the drawing where the cursor moves.</summary>
    private const int Far = 220;

    /// <summary>The number of steps of a quarter that a zoom covers.</summary>
    private const int ZoomSteps = 16;

    /// <summary>The size of one zoom step.</summary>
    private const double ZoomStep = 0.25;

    /// <summary>Makes ranges, half of them reversed.</summary>
    private static readonly Gen<CoordinateRange> _ranges =
        from start in Gen.Int[-MaximumValue, MaximumValue]
        from length in Gen.Int[1, MaximumValue]
        from reversed in Gen.Bool
        select reversed ? new CoordinateRange(start + length, start) : new CoordinateRange(start, start + length);

    /// <summary>Makes a view, two cursor positions and two zoom fractions.</summary>
    private static readonly Gen<View> _views =
        from x in _ranges
        from y in _ranges
        from start in Gen.Select(Gen.Int[Near, Far], Gen.Int[Near, Far])
        from end in Gen.Select(Gen.Int[Near, Far], Gen.Int[Near, Far])
        from zoom in Gen.Select(Gen.Int[1, ZoomSteps], Gen.Int[1, ZoomSteps])
        select new View(x, y, new(start.Item1, start.Item2), new(end.Item1, end.Item2), zoom.Item1 * ZoomStep, zoom.Item2 * ZoomStep);

    /// <summary>Checks every way to set limits gives those limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetLimits_OverloadsAgree()
    {
        Action<AxisManager, CoordinateRange, CoordinateRange>[] setters =
        [
            static (axes, x, y) => axes.SetLimits(x.Value1, x.Value2, y.Value1, y.Value2),
            static (axes, x, y) => axes.SetLimits(x.Value1, x.Value2, y.Value1, y.Value2, axes.Bottom, axes.Left),
            static (axes, x, y) => axes.SetLimits(left: x.Value1, right: x.Value2, bottom: y.Value1, top: (double?)y.Value2),
            static (axes, x, y) => axes.SetLimits(new AxisLimits(x.Value1, x.Value2, y.Value1, y.Value2)),
            static (axes, x, y) => axes.SetLimits(new CoordinateRect(x.Value1, x.Value2, y.Value1, y.Value2)),
            static (axes, x, y) =>
            {
                axes.SetLimitsX(new AxisLimits(x.Value1, x.Value2, 0, 0));
                axes.SetLimitsY(new AxisLimits(0, 0, y.Value1, y.Value2));
            },
            static (axes, x, y) =>
            {
                axes.SetLimitsX(new(x.Value1, x.Value2, 0, 0), axes.Bottom);
                axes.SetLimitsY(new(0, 0, y.Value1, y.Value2), axes.Left);
            },
            static (axes, x, y) =>
            {
                axes.SetLimitsX(new CoordinateRect(x.Value1, x.Value2, 0, 0));
                axes.SetLimitsY(new CoordinateRect(0, 0, y.Value1, y.Value2));
            },
        ];
        var checks = PropertyCheck.Holds(_views, view => Array.TrueForAll(setters, set =>
        {
            using var plot = new Plot();
            set(plot.Axes, view.X, view.Y);
            return IsAt(plot, view.X, view.Y) && plot.Axes.AutoScaler.InvertedX == view.X.IsInverted && plot.Axes.AutoScaler.InvertedY == view.Y.IsInverted;
        }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks turning an axis changes its direction only, and that doing it twice changes nothing more.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvertAndRectify_SetTheDirection()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            using var plot = Open(view);
            var (x, y) = (view.X.Rectified(), view.Y.Rectified());
            var (turnedX, turnedY) = (new CoordinateRange(x.Max, x.Min), new CoordinateRange(y.Max, y.Min));
            plot.Axes.InvertX();
            plot.Axes.InvertX();
            var holds = IsAt(plot, turnedX, view.Y);
            plot.Axes.InvertY();
            plot.Axes.InvertY();
            holds &= IsAt(plot, turnedX, turnedY);
            plot.Axes.RectifyX();
            holds &= IsAt(plot, x, turnedY);
            plot.Axes.RectifyY();
            return holds && IsAt(plot, x, y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks panning between two pixels moves the point at the first to the second.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pan_MovesThePointWithTheCursor()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            using var plot = Open(view);
            var point = plot.GetCoordinates(view.Start);
            plot.Axes.Pan(view.Start, view.End);
            var moved = plot.GetCoordinates(view.End);
            var holds = IsClose(moved.X, point.X, view.X) && IsClose(moved.Y, point.Y, view.Y);
            plot.Axes.Pan(view.End, view.Start);
            plot.Axes.Pan(new CoordinateOffset(view.ZoomX, -view.ZoomY));
            return holds && IsAt(plot, new(view.X.Value1 + view.ZoomX, view.X.Value2 + view.ZoomX), new(view.Y.Value1 - view.ZoomY, view.Y.Value2 - view.ZoomY));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks zooming at a pixel keeps the point there, and divides the range by the fraction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Zoom_KeepsThePointUnderTheCursor()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            using var plot = Open(view);
            var point = plot.GetCoordinates(view.Start);
            plot.Axes.Zoom(view.Start, view.ZoomX, view.ZoomY);
            var after = plot.GetCoordinates(view.Start);
            var limits = plot.Axes.GetLimits();
            return IsClose(after.X, point.X, view.X)
                && IsClose(after.Y, point.Y, view.Y)
                && IsClose(limits.HorizontalSpan * view.ZoomX, view.X.Span, view.X)
                && IsClose(limits.VerticalSpan * view.ZoomY, view.Y.Span, view.Y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each way to zoom in is undone by the matching way to zoom out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Zoom_CanBeUndone()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            using var plot = Open(view);
            plot.Axes.ZoomIn(view.ZoomX, view.ZoomY);
            plot.Axes.ZoomOut(view.ZoomX, view.ZoomY);
            var holds = IsAt(plot, view.X, view.Y);
            plot.Axes.ZoomIn(view.ZoomX, view.ZoomY);
            plot.Axes.ZoomOutX(view.ZoomX);
            plot.Axes.ZoomOutY(view.ZoomY);
            holds &= IsAt(plot, view.X, view.Y);
            plot.Axes.Zoom(view.Start, view.End);
            plot.Axes.Zoom(view.End, view.Start);
            return holds && IsAt(plot, view.X, view.Y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks margins leave the asked space around the data, whichever way the axes face.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Margins_SurroundTheData()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            using var plot = Open(view);
            var (x, y) = (view.X.Rectified(), view.Y.Rectified());
            _ = plot.Add.Line(x.Min, y.Min, x.Max, y.Max);
            var (left, right, bottom, top) = (view.ZoomX, view.ZoomY, view.ZoomY + ZoomStep, view.ZoomX + ZoomStep);
            plot.Axes.Margins(left, right, bottom, top);
            var holds = IsAt(
                plot,
                Turn(view.X, x.Min - (left * x.Length), x.Max + (right * x.Length)),
                Turn(view.Y, y.Min - (bottom * y.Length), y.Max + (top * y.Length)));
            plot.Axes.MarginsX(0);
            plot.Axes.MarginsY(0);
            holds &= IsAt(plot, view.X, view.Y);
            plot.Axes.Margins();
            plot.Axes.TightMargins();
            return holds && IsAt(plot, view.X, view.Y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks linked plots show the same range after a render, until they are unlinked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Link_CopiesTheLimits()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_views, Gen.Bool, Gen.Bool), static input =>
        {
            var (view, linksX, linksY) = input;
            using var source = Open(view);
            using var target = Open(view with { X = view.Y, Y = view.X });
            source.Axes.Link(target, linksX, linksY);
            target.Axes.Link(source, linksX, linksY);
            source.Axes.Pan(new CoordinateOffset(view.ZoomX, view.ZoomY));
            source.DrawLayout();
            var x = new CoordinateRange(view.X.Value1 + view.ZoomX, view.X.Value2 + view.ZoomX);
            var y = new CoordinateRange(view.Y.Value1 + view.ZoomY, view.Y.Value2 + view.ZoomY);
            var (targetX, targetY) = (linksX ? x : view.Y, linksY ? y : view.X);
            var holds = IsAt(target, targetX, targetY) && IsAt(source, x, y);
            source.Axes.Unlink(target);
            target.Axes.UnlinkAll();
            source.Axes.SetLimits(-1, 1, -1, 1);
            source.DrawLayout();
            return holds && IsAt(target, targetX, targetY);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Opens a plot and draws it once.</summary>
    /// <param name="view">The view.</param>
    /// <returns>The plot.</returns>
    private static Plot Open(View view)
    {
        var plot = new Plot();
        plot.Axes.SetLimits(view.X.Value1, view.X.Value2, view.Y.Value1, view.Y.Value2);
        plot.DrawLayout();
        return plot;
    }

    /// <summary>Makes a range with the direction of another.</summary>
    /// <param name="direction">The range with the direction.</param>
    /// <param name="low">The low end.</param>
    /// <param name="high">The high end.</param>
    /// <returns>The range.</returns>
    private static CoordinateRange Turn(in CoordinateRange direction, double low, double high) => direction.IsInverted ? new(high, low) : new(low, high);

    /// <summary>Checks the limits of the bottom and left axes.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="x">The horizontal range wanted.</param>
    /// <param name="y">The vertical range wanted.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsAt(Plot plot, in CoordinateRange x, in CoordinateRange y)
    {
        var limits = plot.Axes.GetLimits();
        return IsClose(limits.Left, x.Value1, x) && IsClose(limits.Right, x.Value2, x) && IsClose(limits.Bottom, y.Value1, y) && IsClose(limits.Top, y.Value2, y);
    }

    /// <summary>Compares two positions, allowing for the rounding of pixels.</summary>
    /// <param name="actual">The position found.</param>
    /// <param name="expected">The position wanted.</param>
    /// <param name="range">The visible range.</param>
    /// <returns>Whether they are close.</returns>
    private static bool IsClose(double actual, double expected, in CoordinateRange range) => Math.Abs(actual - expected) <= Tolerance * range.Length;

    /// <summary>A view to move.</summary>
    /// <param name="X">The horizontal range.</param>
    /// <param name="Y">The vertical range.</param>
    /// <param name="Start">The first cursor position.</param>
    /// <param name="End">The second cursor position.</param>
    /// <param name="ZoomX">The horizontal zoom.</param>
    /// <param name="ZoomY">The vertical zoom.</param>
    private sealed record View(CoordinateRange X, CoordinateRange Y, Pixel Start, Pixel End, double ZoomX, double ZoomY);
}
