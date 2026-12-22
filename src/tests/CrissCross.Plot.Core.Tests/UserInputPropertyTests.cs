// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that dragging, scrolling and zooming move the view the way the cursor suggests.</summary>
public sealed class UserInputPropertyTests
{
    /// <summary>The largest error allowed, as a part of the visible range.</summary>
    private const double Tolerance = 1e-4;

    /// <summary>The space around the plot, which holds the axes.</summary>
    private const int Padding = 50;

    /// <summary>The start of the drawing area where the cursor moves, away from its edges.</summary>
    private const int Near = 130;

    /// <summary>The end of the drawing area where the cursor moves.</summary>
    private const int Far = 190;

    /// <summary>The largest value on an axis.</summary>
    private const int MaximumValue = 100;

    /// <summary>The shortest move that counts as a drag.</summary>
    private const int DragDistance = 5;

    /// <summary>The largest scale of a plot. Everything still fits the drawing at this size.</summary>
    private const double LargeScale = 1.25;

    /// <summary>A scale that makes a plot smaller.</summary>
    private const double SmallScale = 0.8;

    /// <summary>Makes a view, its scale, and two cursor positions inside the plot.</summary>
    private static readonly Gen<View> _views =
        from left in Gen.Int[-MaximumValue, MaximumValue]
        from width in Gen.Int[1, MaximumValue]
        from bottom in Gen.Int[-MaximumValue, MaximumValue]
        from height in Gen.Int[1, MaximumValue]
        from reverseX in Gen.Bool
        from reverseY in Gen.Bool
        from scale in Gen.OneOf(1, SmallScale, LargeScale)
        from start in Gen.Select(Gen.Int[Near, Far], Gen.Int[Near, Far])
        from end in Gen.Select(Gen.Int[Near, Far], Gen.Int[Near, Far])
        select new View(
            reverseX ? new(left + width, left) : new(left, left + width),
            reverseY ? new(bottom + height, bottom) : new(bottom, bottom + height),
            scale,
            new(start.Item1, start.Item2),
            new(end.Item1, end.Item2));

    /// <summary>Checks the point under the cursor follows it while panning.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeftDrag_KeepsThePointUnderTheCursor()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            var control = view.Open();
            var grabbed = control.Plot.GetCoordinates(view.From);
            control.LeftClickDrag(view.From, view.To);
            return view.IsNear(control.Plot.GetCoordinates(view.To), grabbed)
                && IsClose(control.Plot.Axes.Bottom.Range.Span, view.X.Span, view.X.Span)
                && IsClose(control.Plot.Axes.Left.Range.Span, view.Y.Span, view.Y.Span);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks holding a key while panning keeps one axis still.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeftDrag_WithKey_KeepsOneAxisStill()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            var control = view.Open();
            control.PressShift();
            control.LeftClickDrag(view.From, view.To);
            var horizontalStayed = view.ShowsX(control.Plot, view.X.Value1, view.X.Value2);
            control.ReleaseShift();

            var other = view.Open();
            other.PressCtrl();
            other.LeftClickDrag(view.From, view.To);
            return horizontalStayed && view.ShowsY(other.Plot, view.Y.Value1, view.Y.Value2);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks scrolling zooms around the cursor, and scrolling back returns to the same view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wheel_ZoomsAroundTheCursor()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            var control = view.Open();
            var target = control.Plot.GetCoordinates(view.From);
            control.ScrollWheelUp(view.From);
            var stayed = view.IsNear(control.Plot.GetCoordinates(view.From), target);
            var closer = Math.Abs(control.Plot.Axes.Bottom.Range.Span) < Math.Abs(view.X.Span)
                && Math.Abs(control.Plot.Axes.Left.Range.Span) < Math.Abs(view.Y.Span);
            control.ScrollWheelDown(view.From);
            return stayed && closer && view.IsShownBy(control.Plot);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a rectangle dragged with the middle button becomes the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MiddleDrag_ShowsTheRectangle()
    {
        var checks = PropertyCheck.Holds(_views.Where(static view => view.IsDrag), static view =>
        {
            var control = view.Open();
            var plot = control.Plot;
            var first = plot.GetCoordinates(view.From);
            var second = plot.GetCoordinates(view.To);
            control.MiddleMouseDown(view.From);
            control.MoveMouse(view.To);
            var visible = plot.ZoomRectangle.IsVisible;
            control.MiddleMouseUp(view.To);
            var (left, right) = view.X.IsInverted ? (Math.Max(first.X, second.X), Math.Min(first.X, second.X)) : (Math.Min(first.X, second.X), Math.Max(first.X, second.X));
            var (bottom, top) = view.Y.IsInverted ? (Math.Max(first.Y, second.Y), Math.Min(first.Y, second.Y)) : (Math.Min(first.Y, second.Y), Math.Max(first.Y, second.Y));
            return visible
                && !plot.ZoomRectangle.IsVisible
                && view.ShowsX(plot, left, right)
                && view.ShowsY(plot, bottom, top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks dragging with the right button zooms around the middle: closer to the right and up, further to the left and down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RightDrag_ZoomsAroundTheMiddle()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            var control = view.Open();
            control.RightClickDrag(view.From, view.To);
            var horizontal = control.Plot.Axes.Bottom.Range;
            var vertical = control.Plot.Axes.Left.Range;
            return IsClose(horizontal.Center, view.X.Center, view.X.Span)
                && IsClose(vertical.Center, view.Y.Center, view.Y.Span)
                && Math.Sign(Math.Round(Math.Abs(view.X.Span) - Math.Abs(horizontal.Span), Padding / DragDistance)) == Math.Sign(view.To.X - view.From.X)
                && Math.Sign(Math.Round(Math.Abs(view.Y.Span) - Math.Abs(vertical.Span), Padding / DragDistance)) == Math.Sign(view.From.Y - view.To.Y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an arrow key pans by whole steps, and the opposite key returns to the same view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrowKeys_PanAndReturn()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_views, Gen.Bool, Gen.Bool), static input =>
        {
            var (view, large, fine) = input;
            var control = view.Open();
            control.MoveMouse(view.From);
            if (large)
            {
                control.PressShift();
            }

            if (fine)
            {
                control.PressAlt();
            }

            control.TapRightArrow();
            control.TapUpArrow();
            var moved = !view.ShowsX(control.Plot, view.X.Value1, view.X.Value2) && !view.ShowsY(control.Plot, view.Y.Value1, view.Y.Value2);
            control.TapLeftArrow();
            control.TapDownArrow();
            return moved && view.IsShownBy(control.Plot);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a press outside every plot does nothing, even after an earlier drag, and later input still works.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DragFromOutside_IsIgnored()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_views, Gen.Bool), static input =>
        {
            var (view, draggedBefore) = input;
            var control = view.Open();
            if (draggedBefore)
            {
                control.RightClickDrag(view.From, view.To);
            }

            var before = control.Plot.Axes.GetLimits();
            var outside = new Pixel(-Padding, -Padding);
            control.LeftClickDrag(outside, view.To);
            control.RightClickDrag(outside, view.To);
            control.MiddleClickDrag(outside, view.To);
            var stayed = control.Plot.Axes.GetLimits() == before;

            control.ScrollWheelUp(view.From);
            return stayed && control.Plot.Axes.GetLimits() != before;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a rectangle started on an axis with nothing on it does not change the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MiddleDrag_OnUnusedAxis_IsIgnored()
    {
        var checks = PropertyCheck.Holds(_views.Where(static view => view.IsDrag), static view =>
        {
            var control = view.Open();
            control.Plot.Axes.Right.Range.Set(0, 1);
            control.Refresh();
            var onAxis = new Pixel(control.Width - ((Padding - DragDistance) * (float)view.Scale), view.From.Y);
            control.MiddleClickDrag(onAxis, view.To);
            return view.IsShownBy(control.Plot);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares two values, allowing for rounding.</summary>
    /// <param name="actual">The value found.</param>
    /// <param name="expected">The value wanted.</param>
    /// <param name="span">The visible range.</param>
    /// <returns>Whether they are close.</returns>
    private static bool IsClose(double actual, double expected, double span) => Math.Abs(actual - expected) <= Math.Abs(span) * Tolerance;

    /// <summary>What a plot shows, and where the cursor goes.</summary>
    /// <param name="X">The horizontal range, which may be reversed.</param>
    /// <param name="Y">The vertical range, which may be reversed.</param>
    /// <param name="Scale">The scale of the plot.</param>
    /// <param name="From">The first cursor position.</param>
    /// <param name="To">The second cursor position.</param>
    private sealed record View(CoordinateRange X, CoordinateRange Y, double Scale, Pixel From, Pixel To)
    {
        /// <summary>Gets a value indicating whether the cursor moves far enough along both axes to count as a drag.</summary>
        internal bool IsDrag => Math.Abs(From.X - To.X) >= DragDistance && Math.Abs(From.Y - To.Y) >= DragDistance;

        /// <summary>Opens a control that shows this view, with a layout that does not depend on its labels.</summary>
        /// <returns>The control.</returns>
        internal MockPlotControl Open()
        {
            var control = new MockPlotControl();
            control.Plot.ScaleFactor = Scale;
            control.Plot.Layout.Fixed(new PixelPadding(Padding));
            _ = control.Plot.Add.Marker(0, 0);
            control.Plot.Axes.SetLimits(X.Value1, X.Value2, Y.Value1, Y.Value2);
            control.Refresh();
            return control;
        }

        /// <summary>Checks two locations are at almost the same place in this view.</summary>
        /// <param name="actual">The location found.</param>
        /// <param name="expected">The location wanted.</param>
        /// <returns>Whether they are close.</returns>
        internal bool IsNear(Coordinates actual, Coordinates expected) => IsClose(actual.X, expected.X, X.Span) && IsClose(actual.Y, expected.Y, Y.Span);

        /// <summary>Checks a plot shows this view.</summary>
        /// <param name="plot">The plot.</param>
        /// <returns>Whether it does.</returns>
        internal bool IsShownBy(Plot plot) => ShowsX(plot, X.Value1, X.Value2) && ShowsY(plot, Y.Value1, Y.Value2);

        /// <summary>Checks the ends of the horizontal axis.</summary>
        /// <param name="plot">The plot.</param>
        /// <param name="left">The value at the left.</param>
        /// <param name="right">The value at the right.</param>
        /// <returns>Whether they match.</returns>
        internal bool ShowsX(Plot plot, double left, double right) => IsClose(plot.Axes.Bottom.Min, left, X.Span) && IsClose(plot.Axes.Bottom.Max, right, X.Span);

        /// <summary>Checks the ends of the vertical axis.</summary>
        /// <param name="plot">The plot.</param>
        /// <param name="bottom">The value at the bottom.</param>
        /// <param name="top">The value at the top.</param>
        /// <returns>Whether they match.</returns>
        internal bool ShowsY(Plot plot, double bottom, double top) => IsClose(plot.Axes.Left.Min, bottom, Y.Span) && IsClose(plot.Axes.Left.Max, top, Y.Span);
    }
}
