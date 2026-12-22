// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks lines, rectangles and limits follow the rules of plane geometry.</summary>
public sealed class GeometryPropertyTests
{
    /// <summary>The largest position.</summary>
    private const int Maximum = 50;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-2;

    /// <summary>Halves a length.</summary>
    private const float Half = 0.5F;

    /// <summary>The slope of a steep line.</summary>
    private const int Steep = 4;

    /// <summary>Makes positions.</summary>
    private static readonly Gen<int> _positions = Gen.Int[-Maximum, Maximum];

    /// <summary>Makes four positions.</summary>
    private static readonly Gen<(int A, int B, int C, int D)> _fours = Gen.Select(_positions, _positions, _positions, _positions);

    /// <summary>Checks the points a line gives for X and Y are on the line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_GivePointsOnThemselves()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_fours, _positions), static input =>
        {
            var ((x1, y1, x2, y2), at) = input;
            CoordinateLine line = new(x1, y1, x2, y2);
            PixelLine pixels = new(x1, y1, x2, y2);
            return (y1 == y2 || (IsOnLine(line, line.X(at), at) && IsOnLine(line, pixels.X(at), at)))
                && (x1 == x2 || (IsOnLine(line, at, line.Y(at)) && IsOnLine(line, at, pixels.Y(at))));
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(new CoordinateLine(0, 0, 1, Steep).X(Steep)).IsEqualTo(1);
        await Assert.That(new CoordinateLine(1, 0, 1, Steep).X(1)).IsEqualTo(1);
        await Assert.That(new CoordinateLine(0, 0, (double)Steep).Slope).IsEqualTo(Steep);
        await Assert.That(new CoordinateLine(new(0, 0), Steep).Slope).IsEqualTo(Steep);
        await Assert.That(double.IsNaN(new CoordinateLine(1, 0, 1, Steep).Slope)).IsTrue();
        await Assert.That(float.IsNaN(new PixelLine(1, 0, 1, Steep).Slope)).IsTrue();
    }

    /// <summary>Checks an extended line reaches the bottom and top of a rectangle and keeps its slope.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtendedLines_ReachTheRectangle()
    {
        var checks = PropertyCheck.Holds(_fours, static input =>
        {
            var (x1, y1, x2, y2) = input;
            CoordinateLine line = new(x1, y1, x2, y2);
            CoordinateRect rect = new(-Maximum, Maximum, -Maximum, Maximum);
            var extended = line.ExtendTo(rect);
            var reaches = y1 == y2
                ? Exactly.Same(extended.X1, rect.Left) && Exactly.Same(extended.X2, rect.Right)
                : Exactly.Same(extended.Y1, rect.Bottom) && Exactly.Same(extended.Y2, rect.Top);
            return reaches && IsOnLine(line, extended.X1, extended.Y1) && IsOnLine(line, extended.X2, extended.Y2);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line moved back keeps its length and direction, and moves away from its tip.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackedUpLines_MoveAwayFromTheTip()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_fours, Gen.Int[0, Maximum]), static input =>
        {
            var ((x1, y1, x2, y2), distance) = input;
            PixelLine line = new(x1, y1, x2, y2);
            var moved = line.BackedUpBy(distance);
            var expected = line.Length > 0 ? line.Length + distance : 0;
            return IsNear(moved.Length, line.Length)
                && IsNear(moved.Pixel1.DistanceFrom(line.Pixel2), expected)
                && IsNear(moved.Pixel1.DistanceFrom(line.Pixel1), line.Length > 0 ? distance : 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line's measurements agree with its two points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineMeasurements_AgreeWithTheirPoints()
    {
        var checks = PropertyCheck.Holds(_fours, static input =>
        {
            var (x1, y1, x2, y2) = input;
            CoordinateLine line = new(new Coordinates(x1, y1), new Coordinates(x2, y2));
            PixelLine pixels = new(new Pixel(x1, y1), new Pixel(x2, y2));
            var box = line.BoundingBox();
            return line.Reversed().Start == line.End
                && IsNear(line.Length, line.Start.Distance(line.End))
                && IsNear(pixels.Length, line.Length)
                && box.Contains(line.Start) && box.Contains(line.End) && box.Contains(line.Center)
                && IsNear(line.Center.X, pixels.Center.X)
                && line.WithDelta(1, 1).Start == line.Start.WithDelta(1, 1)
                && (x1 == x2 || IsNear(Math.Tan(line.SlopeRadians), line.Slope))
                && (x1 == x2 || IsNear(line.SlopeDegrees, pixels.SlopeDegrees))
                && IsNear(pixels.AngleDegrees, Angle.FromRadians(pixels.AngleRadians).Degrees)
                && IsNear(pixels.DeltaX, pixels.XSpan) && IsNear(pixels.DeltaY, pixels.YSpan)
                && line.ToString().StartsWith(nameof(CoordinateLine), StringComparison.Ordinal)
                && pixels.ToString().StartsWith(nameof(PixelLine), StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a coordinate rectangle grows to hold a point, holds what it held before, and stays reversed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpandedRectangles_HoldThePointAndTheirCorners()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_fours, _positions, _positions), static input =>
        {
            var ((left, right, bottom, top), x, y) = input;
            CoordinateRect rect = new(left, right, bottom, top);
            Coordinates point = new(x, y);
            var expanded = rect.Expanded(point);
            return expanded.Contains(point)
                && expanded.Contains(rect.TopLeft) && expanded.Contains(rect.BottomRight)
                && (!rect.Contains(point) || expanded == rect)
                && (!rect.IsInvertedX || expanded.IsInvertedX)
                && (!rect.IsInvertedY || expanded.IsInvertedY);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a coordinate rectangle's parts agree with each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoordinateRectangles_AgreeWithTheirParts()
    {
        var checks = PropertyCheck.Holds(_fours, static input =>
        {
            var (x1, x2, y1, y2) = input;
            Coordinates first = new(x1, y1);
            Coordinates second = new(x2, y2);
            CoordinateRect rect = new(first, second);
            return new CoordinateRect(first, new CoordinateSize(x2 - x1, y2 - y1)) == rect
                && new CoordinateRect(new CoordinateRange(x1, x2), new CoordinateRange(y1, y2)) == rect
                && new CoordinateRect(new CoordinateRangeMutable(rect.Left, rect.Right), new CoordinateRangeMutable(rect.Bottom, rect.Top)) == rect
                && new CoordinateRect(rect.BottomLeft, rect.TopRight) == rect
                && new CoordinateRect(rect.TopLeft, rect.BottomRight) == rect
                && rect.Contains(rect.Center)
                && rect.HasArea == (x1 != x2 && y1 != y2)
                && IsNear(rect.Area, rect.Size.Area)
                && rect.WithTranslation(1, 1) == rect.WithTranslation(new(1, 1))
                && rect.XRange.Contains(x1) && rect.YRange.Contains(y1);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(CoordinateRect.Empty.HasArea).IsFalse();
        await Assert.That(new CoordinateRect(0, double.PositiveInfinity, 0, 1).HasArea).IsFalse();
        await Assert.That(CoordinateRect.UnitSquare.Area).IsEqualTo(1);
        await Assert.That(CoordinateRect.UnitSquare.ToString()).StartsWith(nameof(CoordinateRect));
    }

    /// <summary>Checks limits grow to hold each point, and ignore a missing one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_GrowToHoldEveryPoint()
    {
        var points = Gen.Select(Gen.Frequency((Steep, _positions.Select(static x => (double)x)), (1, Gen.Const(double.NaN))), _positions, static (x, y) => new Coordinates(x, y));
        var checks = PropertyCheck.Holds(points.Array[1, Maximum], static input =>
        {
            var limits = AxisLimits.NoLimits;
            foreach (var point in input)
            {
                limits = limits.Expanded(point);
            }

            var (left, right) = Extremes(Array.ConvertAll(input, static point => point.X));
            var (bottom, top) = Extremes(Array.ConvertAll(input, static point => point.Y));
            AxisLimits expected = new(left, right, bottom, top);
            return limits == expected
                && new AxisLimits(input) == expected
                && new AxisLimits(Array.ConvertAll(input, static point => new Coordinates3d(point.X, point.Y, 0))) == expected
                && limits.Expanded(AxisLimits.NoLimits) == expected
                && AxisLimits.NoLimits.Expanded(limits) == expected
                && limits.ExpandedToInclude(limits) == expected
                && limits.Expanded(limits.Rect) == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks pans, zooms and reversals can be undone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LimitChanges_CanBeUndone()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_fours, _positions, _positions), static input =>
        {
            var ((left, right, bottom, top), x, y) = input;
            AxisLimits limits = new(left, right, bottom, top);
            return limits.WithPan(x, y).WithPan(-x, -y) == limits
                && limits.WithZoom(Steep, Half).WithZoom(1D / Steep, 1 / Half) == limits
                && IsNear(limits.WithZoom(Steep, 1).HorizontalSpan * Steep, limits.HorizontalSpan)
                && limits.InvertedHorizontally().InvertedHorizontally() == limits
                && limits.InvertedVertically().InvertedVertically() == limits
                && new AxisLimits(limits.XRange, limits.YRange) == limits
                && new AxisLimits(limits.Rect) == limits
                && limits.Contains(limits.Center) && limits.Contains(left, top)
                && limits.HasArea == (left != right && bottom != top)
                && limits.HorizontalRange == limits.XRange && limits.VerticalRange == limits.YRange
                && limits.ToString(0) == limits.ToString()
                && AxisLimits.FromPoint(x, y) == AxisLimits.FromPoint(new(x, y))
                && AxisLimits.FromPoint(x, y) == new AxisLimits(new Coordinates(x, y));
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(AxisLimits.VerticalOnly(0, 1).IsRealX).IsFalse();
        await Assert.That(AxisLimits.HorizontalOnly(0, 1).IsRealY).IsFalse();
        await Assert.That(AxisLimits.Unset.HasArea).IsFalse();
        await Assert.That(AxisLimits.Default.HasArea).IsTrue();
        await Assert.That(new AxisLimits(double.MaxValue, double.MaxValue, 0, 0).HorizontalCenter).IsEqualTo(double.MaxValue);
    }

    /// <summary>Checks a pixel rectangle has no area when a side is missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelRectangles_WithAMissingSideHaveNoArea()
    {
        await Assert.That(PixelRect.NaN.HasArea).IsFalse();
        await Assert.That(PixelRect.Zero.HasArea).IsFalse();
        await Assert.That(new PixelRect(1, 1).HasArea).IsTrue();
        await Assert.That(new PixelRect([]).HasArea).IsFalse();
    }

    /// <summary>Checks the overlap of two pixel rectangles holds exactly the pixels in both.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelOverlaps_HoldThePixelsInBoth()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_fours, _fours, _positions, _positions), static input =>
        {
            var ((a, b, c, d), (e, f, g, h), x, y) = input;
            PixelRect first = new(a, b, c, d);
            PixelRect second = new(e, f, g, h);
            var isInBoth = first.Contains(x, y) && second.Contains(x, y);
            var union = first.Expand(second);
            return first.Intersect(second).Contains(x, y) == isInBoth
                && first.ContainsX(x) == first.WithPan(0, 1).ContainsX(x)
                && first.ContainsY(y) == first.WithDelta(1, 0).ContainsY(y)
                && union.Contains(first.TopLeft) && union.Contains(second.BottomRight)
                && first.ExpandX(x).ExpandY(y).Contains(new(x, y));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a pixel rectangle is the same however it is made, and holds its own edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelRectangles_AgreeWithTheirParts()
    {
        var checks = PropertyCheck.Holds(_fours, static input =>
        {
            var (a, b, c, d) = input;
            PixelRect rect = new(a, b, c, d);
            PixelOffset offset = new(rect.Left, rect.Top);
            return new PixelRect(rect.TopLeft, rect.BottomRight) == rect
                && new PixelRect(rect.TopLeft, rect.Size) == rect
                && new PixelRect(offset, rect.Size) == rect
                && new PixelRect(rect.TopLeft, rect.Width, rect.Height) == rect
                && new PixelRect(rect.Size, rect.TopLeft) == rect
                && new PixelRect(rect.Size, offset) == rect
                && new PixelRect(rect.Size).WithOffset(offset) == rect
                && new PixelRect(new PixelRangeX(a, b), new PixelRangeY(c, d)) == rect
                && new PixelRect([rect.TopLeft, rect.BottomRight, rect.Center]) == rect
                && new PixelRect(rect.Center, 1).Center == rect.Center
                && rect.Expand(1F).Contract(1F) == rect
                && rect.Expand(new PixelPadding(1F, 1F)).Contract(new PixelPadding(1F)) == rect
                && rect.Fraction(FractionRect.Full) == rect
                && rect.BottomLine.Pixel2 == rect.BottomRight && rect.TopLine.Pixel2 == rect.TopRight
                && rect.LeftLine.Pixel2 == rect.BottomLeft && rect.RightLine.Pixel2 == rect.BottomRight
                && IsNear(rect.ToSKRect().Width, rect.Width)
                && rect.ToString().StartsWith(nameof(PixelRect), StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a rectangle placed inside another touches the side it was aligned to and keeps its size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AlignedRectangles_TouchTheirSide()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Maximum], Gen.Int[1, Maximum], Gen.Enum<Alignment>()), static input =>
        {
            var (width, height, alignment) = input;
            PixelRect outer = new(-Maximum, Maximum, Maximum, -Maximum);
            PixelSize size = new((float)width, height);
            var inner = new PixelRect(size).AlignedInside(outer, alignment);
            return IsNear(inner.Width, width) && IsNear(inner.Height, height)
                && IsSamePixel(inner.GetAlignedPixel(alignment), outer.GetAlignedPixel(alignment))
                && IsSamePixel(size.ToPixelRect(Pixel.Zero, alignment).GetAlignedPixel(alignment), Pixel.Zero)
                && (!alignment.IsLeftEdge() || IsNear(inner.Left, outer.Left))
                && (!alignment.IsRightEdge() || IsNear(inner.Right, outer.Right))
                && (!alignment.IsUpperEdge() || IsNear(inner.Top, outer.Top))
                && (!alignment.IsLowerEdge() || IsNear(inner.Bottom, outer.Bottom));
        });

        await Assert.That(checks).IsGreaterThan(0);
        const Alignment Unknown = (Alignment)Maximum;
        await Assert.That(PixelRect.Zero.GetAlignedPixel(Unknown)).IsEqualTo(Pixel.NaN);
        await Assert.That(static () => PixelRect.Zero.AlignedInside(PixelRect.Zero, Unknown)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Unknown.HorizontalFraction()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Unknown.VerticalFraction()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Unknown.ToSKTextAlign()).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Finds the smallest and largest numbers that are not missing.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The smallest and largest, or NaN when every number is missing.</returns>
    private static (double Smallest, double Largest) Extremes(double[] values)
    {
        var real = Array.FindAll(values, static value => !double.IsNaN(value));
        if (real.Length == 0)
        {
            return (double.NaN, double.NaN);
        }

        Array.Sort(real);
        return (real[0], real[^1]);
    }

    /// <summary>Checks a point is on the endless line through two points, using the area of the triangle they make.</summary>
    /// <param name="line">The line.</param>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <returns>Whether the point is on the line.</returns>
    private static bool IsOnLine(in CoordinateLine line, double x, double y) =>
        Math.Abs((line.XSpan * (y - line.Y1)) - (line.YSpan * (x - line.X1))) <= Tolerance * (1 + Math.Abs(x) + Math.Abs(y));

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="actual">The first number.</param>
    /// <param name="expected">The second number.</param>
    /// <returns>Whether they are the same.</returns>
    private static bool IsNear(double actual, double expected) => Math.Abs(actual - expected) <= Tolerance;

    /// <summary>Checks two pixels are the same, allowing for rounding.</summary>
    /// <param name="actual">The first pixel.</param>
    /// <param name="expected">The second pixel.</param>
    /// <returns>Whether they are the same.</returns>
    private static bool IsSamePixel(Pixel actual, Pixel expected) => IsNear(actual.X, expected.X) && IsNear(actual.Y, expected.Y);
}
