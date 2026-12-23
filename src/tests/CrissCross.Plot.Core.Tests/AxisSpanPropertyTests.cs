// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks spans keep their edges in order, follow the pointer and stay visible.</summary>
public sealed class AxisSpanPropertyTests
{
    /// <summary>The largest coordinate.</summary>
    private const int Maximum = 20;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>The width and height of the picture.</summary>
    private const int Size = 100;

    /// <summary>Checks the pointer takes hold of an edge before the middle, and moves only what it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dragging_MovesWhatThePointerHolds()
    {
        var inputs =
            from first in Gen.Int[-Maximum, Maximum]
            from second in Gen.Int[-Maximum, Maximum]
            from pointer in Gen.Int[-Maximum, Maximum]
            from target in Gen.Int[-Maximum, Maximum]
            from isResizable in Gen.Bool
            from isDraggable in Gen.Bool
            from isVertical in Gen.Bool
            select (First: first, Second: second, Pointer: pointer, Target: target, IsResizable: isResizable, IsDraggable: isDraggable, IsVertical: isVertical);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var span = Create(input.First, input.Second, input.IsVertical);
            (span.IsResizable, span.IsDraggable) = (input.IsResizable, input.IsDraggable);
            var held = span.UnderMouse(CreatePointer(input.Pointer));
            var isOnEdge = input.IsResizable && (input.Pointer == input.First || input.Pointer == input.Second);
            var isInside = input.Pointer >= Math.Min(input.First, input.Second) && input.Pointer <= Math.Max(input.First, input.Second);
            if (span.IsUnderMouse(CreatePointer(input.Pointer)) != (held is not null) || (held is not null) != (isOnEdge || (input.IsDraggable && isInside)))
            {
                return false;
            }

            if (held is null)
            {
                return true;
            }

            held.DragTo(new(input.Target, input.Target));
            var (low, high) = GetEdges(span);
            var isResizedRightWay = held.IsResizing == isOnEdge && held.IsMoving != isOnEdge
                && held.IsResizingVertically == (isOnEdge && input.IsVertical) && held.IsResizingHorizontally == (isOnEdge && !input.IsVertical);
            if (!isOnEdge)
            {
                var moved = input.Target - input.Pointer;
                return isResizedRightWay && IsClose(low, Math.Min(input.First, input.Second) + moved) && IsClose(high, Math.Max(input.First, input.Second) + moved);
            }

            var still = input.Pointer == input.First ? input.Second : input.First;
            return isResizedRightWay && IsClose(low, Math.Min(still, input.Target)) && IsClose(high, Math.Max(still, input.Target));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a span changes the limits of its own axis, unless that is turned off.</summary>
    /// <param name="isVertical">Whether the span is vertical.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Limits_CoverOneAxis(bool isVertical)
    {
        var span = Create(Maximum, 1, isVertical);
        var limits = span.GetAxisLimits();
        var (own, other) = isVertical ? (limits.YRange, limits.XRange) : (limits.XRange, limits.YRange);
        await Assert.That((own.Min, own.Max)).IsEqualTo((1D, (double)Maximum));
        await Assert.That(double.IsFinite(other.Span)).IsFalse();

        span.EnableAutoscale = false;
        await Assert.That(span.GetAxisLimits()).IsEqualTo(AxisLimits.NoLimits);
    }

    /// <summary>Checks a span with no width is still drawn, on normal and reversed axes.</summary>
    /// <param name="isVertical">Whether the span is vertical.</param>
    /// <param name="isReversed">Whether the axes are reversed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task EmptySpan_IsDrawnAsALine([Matrix(true, false)] bool isVertical, [Matrix(true, false)] bool isReversed)
    {
        using var plot = new Plot();
        plot.HideAxesAndGrid();
        var span = Create(0, 0, isVertical);
        (span.FillColor, span.LineWidth) = (Colors.Red, 0);
        _ = plot.Add.Plottable(span);
        var (low, high) = isReversed ? (1, -1) : (-1, 1);
        plot.Axes.SetLimits(low, high, low, high);
        using var picture = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(picture);
        plot.Render(canvas, Size, Size);
        canvas.Flush();

        var changed = 0;
        foreach (var pixel in picture.Pixels)
        {
            changed += pixel == SKColors.White ? 0 : 1;
        }

        await Assert.That(changed).IsBetween(Size, Size + Size);
    }

    /// <summary>Creates a span.</summary>
    /// <param name="first">The first edge.</param>
    /// <param name="second">The second edge.</param>
    /// <param name="isVertical">Whether the span is vertical.</param>
    /// <returns>The span.</returns>
    private static AxisSpan Create(double first, double second, bool isVertical) =>
        isVertical ? new VerticalSpan { Bottom = first, Top = second } : new HorizontalSpan { Left = first, Right = second };

    /// <summary>Gets the edges of a span in order.</summary>
    /// <param name="span">The span.</param>
    /// <returns>The lower and upper edges.</returns>
    private static (double Low, double High) GetEdges(AxisSpan span)
    {
        var range = span is VerticalSpan vertical ? vertical.YRange : ((HorizontalSpan)span).XRange;
        return (range.Min, range.Max);
    }

    /// <summary>Creates the area around the pointer, which is smaller than the distance between whole numbers.</summary>
    /// <param name="position">The position of the pointer on both axes.</param>
    /// <returns>The area.</returns>
    private static CoordinateRect CreatePointer(double position)
    {
        const double Radius = 0.25;
        return new(position - Radius, position + Radius, position - Radius, position + Radius);
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>Whether they are.</returns>
    private static bool IsClose(double first, double second) => Math.Abs(first - second) < Tolerance;
}
