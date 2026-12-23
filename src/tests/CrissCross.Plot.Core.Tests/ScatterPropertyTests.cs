// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.PathStrategies;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how scatter lines join their points, and what they fill.</summary>
public sealed class ScatterPropertyTests
{
    /// <summary>The largest value on an axis.</summary>
    private const int MaximumValue = 20;

    /// <summary>The largest scale and offset.</summary>
    private const int MaximumScale = 3;

    /// <summary>The most points in a line.</summary>
    private const int MaximumCount = 8;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-3;

    /// <summary>How tightly a curve follows its points in the checks.</summary>
    private const double Tension = 0.4;

    /// <summary>Makes values, some of which are missing.</summary>
    private static readonly Gen<double> _values = Gen.Frequency((1, Gen.Const(double.NaN)), (MaximumCount, Gen.Int[-MaximumValue, MaximumValue].Select(static value => (double)value)));

    /// <summary>Makes filled lines on normal and reversed axes.</summary>
    private static readonly Gen<Fill> _fills =
        from ys in _values.Array[2, MaximumCount]
        from baseline in Gen.Int[-MaximumValue - MaximumScale, MaximumValue + MaximumScale]
        from offset in Gen.Int[-MaximumScale, MaximumScale]
        from above in Gen.Bool
        from below in Gen.Bool
        from reversedX in Gen.Bool
        from reversedY in Gen.Bool
        from gradient in Gen.Enum<AxisGradientDirection>().Nullable()
        select new Fill(ys, baseline, offset, above, below, reversedX, reversedY, gradient);

    /// <summary>Checks every way to join points passes through all of them, and leaves a gap at each missing one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_JoinNeighboursOnly()
    {
        IPathStrategy[] strategies = [new Straight(), new CubicSpline(), new CubicSpline { Tension = Tension }, new QuadHalfPoint()];
        var checks = PropertyCheck.Holds(Gen.Select(_values.Array[0, MaximumCount], Gen.Int[0, strategies.Length - 1]), input =>
        {
            var (ys, kind) = input;
            var pixels = new Pixel[ys.Length];
            for (var index = 0; index < pixels.Length; index++)
            {
                pixels[index] = new(index, ys[index]);
            }

            using var path = strategies[kind].GetPath(pixels);
            using var measure = new SKPathMeasure(path);
            var corners = path.Points;
            for (var index = 0; index < pixels.Length; index++)
            {
                var (joinsBefore, joinsAfter) = GetJoins(ys, index);
                var point = pixels[index].ToSKPoint();
                if ((joinsBefore || joinsAfter) && !Array.Exists(corners, corner => SKPoint.Distance(corner, point) < Tolerance))
                {
                    return false;
                }

                if (joinsAfter && !joinsBefore && SKPoint.Distance(measure.GetPosition(0), point) > Tolerance)
                {
                    return false;
                }

                if (!joinsBefore || joinsAfter)
                {
                    continue;
                }

                if (SKPoint.Distance(measure.GetPosition(measure.Length), point) > Tolerance)
                {
                    return false;
                }

                _ = measure.NextContour();
            }

            return measure.Length <= 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a stepped line visits every point, and only moves straight across or straight up and down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Steps_TurnOnceBetweenPoints()
    {
        var points = Gen.Select(Gen.Int[0, MaximumValue], Gen.Int[0, MaximumValue], static (x, y) => new Pixel(x, y)).Array[1, MaximumCount];
        var checks = PropertyCheck.Holds(Gen.Select(points, Gen.Bool), static input =>
        {
            var (pixels, right) = input;
            var steps = Scatter.GetStepDisplayPixels(pixels, right);
            for (var index = 0; index < pixels.Length; index++)
            {
                if (steps[index + index] != pixels[index])
                {
                    return false;
                }

                if (index == 0)
                {
                    continue;
                }

                var (before, after) = (pixels[index - 1], pixels[index]);
                if (steps[index + index - 1] != (right ? new Pixel(after.X, before.Y) : new Pixel(before.X, after.Y)))
                {
                    return false;
                }
            }

            return steps.Count == pixels.Length + pixels.Length - 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits just hold every point and the base of the fill, whatever the scale and offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_HoldThePointsAndTheFill()
    {
        var scales = Gen.OneOf(-MaximumScale, -1, 1, MaximumScale);
        var offsets = Gen.Int[-MaximumScale, MaximumScale];
        var points = Gen.Select(Gen.Int[-MaximumValue, MaximumValue], Gen.Int[-MaximumValue, MaximumValue], static (x, y) => new Coordinates(x, y)).Array[1, MaximumCount];
        var checks = PropertyCheck.Holds(Gen.Select(points, scales, scales, offsets, offsets, Gen.Int[-MaximumValue, MaximumValue], Gen.Bool), static input =>
        {
            var (coordinates, scaleX, scaleY, offsetX, offsetY, baseline, fills) = input;
            using var plot = new Plot();
            var scatter = plot.Add.Scatter(coordinates);
            (scatter.ScaleX, scatter.ScaleY, scatter.OffsetX, scatter.OffsetY) = (scaleX, scaleY, offsetX, offsetY);
            (scatter.FillY, scatter.FillYValue) = (fills, baseline);
            var (bottom, top) = fills ? (baseline + (double)offsetY, baseline + (double)offsetY) : (double.PositiveInfinity, double.NegativeInfinity);
            var (left, right) = (double.PositiveInfinity, double.NegativeInfinity);
            foreach (var point in coordinates)
            {
                var (x, y) = ((point.X * scaleX) + offsetX, (point.Y * scaleY) + offsetY);
                (left, right) = (Math.Min(left, x), Math.Max(right, x));
                (bottom, top) = (Math.Min(bottom, y), Math.Max(top, y));
            }

            return scatter.GetAxisLimits() == new AxisLimits(left, right, bottom, top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares every pixel of a fill with the area between the line and its base, apart from those too near an edge to tell.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fill_LiesBetweenTheLineAndItsBase()
    {
        var checks = PropertyCheck.Holds(_fills, static fill => fill.IsDrawnRight());

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the short ways to set colors and curves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shortcuts_SetTheirParts()
    {
        using var plot = new Plot();
        var scatter = plot.Add.Scatter(1, 1);
        scatter.Color = Colors.Red;
        scatter.FillYColor = Colors.Green;

        await Assert.That(scatter.Color).IsEqualTo(Colors.Red);
        await Assert.That(scatter.MarkerStyle.FillColor).IsEqualTo(Colors.Red);
        await Assert.That((scatter.FillYAboveColor, scatter.FillYBelowColor, scatter.FillYColor)).IsEqualTo((Colors.Green, Colors.Green, Colors.Green));
        await Assert.That(scatter.Smooth).IsFalse();
        await Assert.That(Exactly.Same(scatter.SmoothTension, 0)).IsTrue();
        scatter.Smooth = true;
        await Assert.That(Exactly.Same(scatter.SmoothTension, 1)).IsTrue();
        scatter.SmoothTension = Tension;
        await Assert.That(Exactly.Same(scatter.SmoothTension, Tension)).IsTrue();
        scatter.Smooth = false;
        await Assert.That(scatter.PathStrategy).IsTypeOf<Straight>();
        scatter.ConnectStyle = (ConnectStyle)MaximumValue;
        await Assert.That(() => plot.DrawLayout()).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks which neighbours a point joins.</summary>
    /// <param name="ys">The values.</param>
    /// <param name="index">The index of the point.</param>
    /// <returns>Whether it joins the point before, and the point after.</returns>
    private static (bool Before, bool After) GetJoins(double[] ys, int index)
    {
        var isThere = !double.IsNaN(ys[index]);
        return (isThere && index > 0 && !double.IsNaN(ys[index - 1]), isThere && index < ys.Length - 1 && !double.IsNaN(ys[index + 1]));
    }

    /// <summary>A filled line, with points at 0, 1, 2 and so on.</summary>
    /// <param name="Ys">The values, some of which may be missing.</param>
    /// <param name="Baseline">The value at the base of the fill, before its offset.</param>
    /// <param name="Offset">The offset of the values.</param>
    /// <param name="Above">Whether to fill above the base.</param>
    /// <param name="Below">Whether to fill below the base.</param>
    /// <param name="ReversedX">Whether the horizontal axis runs backwards.</param>
    /// <param name="ReversedY">Whether the vertical axis runs backwards.</param>
    /// <param name="Gradient">The direction of a gradient, or <see langword="null"/> for plain colors.</param>
    private sealed record Fill(double[] Ys, int Baseline, int Offset, bool Above, bool Below, bool ReversedX, bool ReversedY, AxisGradientDirection? Gradient)
    {
        /// <summary>The width and height of the drawing.</summary>
        private const int Size = 64;

        /// <summary>The distance between the pixels to check.</summary>
        private const int Stride = 3;

        /// <summary>How far from an edge a pixel must be, in pixels.</summary>
        private const float Margin = 1.5F;

        /// <summary>The value at the end of the vertical axis.</summary>
        private const int Limit = MaximumValue + MaximumScale + MaximumScale + 1;

        /// <inheritdoc/>
        public override string ToString() =>
            $"[{string.Join(", ", Ys)}] + {Offset} from {Baseline}, above {Above}, below {Below}, reversed {ReversedX} {ReversedY}, gradient {Gradient}";

        /// <summary>Draws the fill and checks its pixels.</summary>
        /// <returns>Whether every pixel has the right color.</returns>
        internal bool IsDrawnRight()
        {
            using var plot = new Plot();
            plot.Layout.Frameless();
            plot.HideGrid();
            var xs = new double[Ys.Length];
            for (var index = 0; index < xs.Length; index++)
            {
                xs[index] = index;
            }

            var scatter = plot.Add.Scatter(xs, Ys);
            (scatter.LineWidth, scatter.MarkerSize, scatter.OffsetY) = (0, 0, Offset);
            (scatter.FillY, scatter.FillYValue, scatter.FillYAbove, scatter.FillYBelow) = (true, Baseline, Above, Below);
            (scatter.FillYAboveColor, scatter.FillYBelowColor) = (Colors.Red, Colors.Blue);
            if (Gradient is { } direction)
            {
                scatter.AxisGradientDirection = direction;
                scatter.ColorPositions.Add(new(Colors.Green, -Limit));
                scatter.ColorPositions.Add(new(Colors.Green, Limit));
            }

            var last = Ys.Length - 1;
            plot.Axes.SetLimits(ReversedX ? last : 0, ReversedX ? 0 : last, ReversedY ? Limit : -Limit, ReversedY ? -Limit : Limit);
            using var bitmap = new SKBitmap(Size, Size, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var canvas = new SKCanvas(bitmap);
            plot.Render(canvas, Size, Size);
            canvas.Flush();
            var pixels = bitmap.Pixels;
            for (var index = 0; index < pixels.Length; index += Stride)
            {
                var (row, column) = Math.DivRem(index, Size);
                if (GetColor(plot, column, row) is { } expected && Color.FromSKColor(pixels[index]) != expected)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Works out the color of a pixel.</summary>
        /// <param name="plot">The plot.</param>
        /// <param name="column">The column of the pixel.</param>
        /// <param name="row">The row of the pixel.</param>
        /// <returns>The color, or <see langword="null"/> too near an edge to tell.</returns>
        private Color? GetColor(Plot plot, int column, int row)
        {
            (bool IsUnderLine, bool IsOverLine, bool IsOverBase)? found = null;
            for (var x = column - Margin; x <= column + 1 + Margin; x++)
            {
                for (var y = row - Margin; y <= row + 1 + Margin; y++)
                {
                    var region = GetRegion(plot.GetCoordinates(x, y));
                    found ??= region;
                    if (region != found)
                    {
                        return null;
                    }
                }
            }

            var (isUnderLine, isOverLine, isOverBase) = found.GetValueOrDefault();
            var (isFilled, plain) = isOverBase ? (Above && isUnderLine, Colors.Red) : (Below && isOverLine, Colors.Blue);
            var filled = Gradient is null ? plain : Colors.Green;
            return isFilled ? filled : Colors.White;
        }

        /// <summary>Compares a location with the line and the base.</summary>
        /// <param name="location">The location.</param>
        /// <returns>Whether it is under the line, over the line and over the base. It is neither under nor over a missing line.</returns>
        private (bool IsUnderLine, bool IsOverLine, bool IsOverBase) GetRegion(Coordinates location)
        {
            var before = (int)Math.Floor(location.X);
            var line = before < 0 || before >= Ys.Length - 1
                ? double.NaN
                : Ys[before] + ((Ys[before + 1] - Ys[before]) * (location.X - before)) + Offset;
            return (line > location.Y, location.Y > line, location.Y > Baseline + Offset);
        }
    }
}
