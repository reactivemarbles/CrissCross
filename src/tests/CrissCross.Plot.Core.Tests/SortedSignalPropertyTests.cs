// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how sorted signals are drawn, whichever way their values are stored.</summary>
public sealed class SortedSignalPropertyTests
{
    /// <summary>The largest rounding error allowed in a pixel position.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>The largest rounding error in the edge of a row or column. Values are whole numbers, so no other point is this close.</summary>
    private const double EdgeRounding = 1e-9;

    /// <summary>The part of a pixel by which rows overlap.</summary>
    private const double RowOverlap = 0.01;

    /// <summary>The largest pixel position in a generated line.</summary>
    private const int MaximumPosition = 50;

    /// <summary>Checks the same values draw the same pixels from arrays, lists, whole numbers and a logger.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EverySource_DrawsTheSamePixels()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create(), static scene =>
        {
            var wholeXs = Array.ConvertAll(scene.Xs, static value => (int)value);
            var wholeYs = Array.ConvertAll(scene.Ys, static value => (short)value);
            var doubles = scene.Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));
            var array = scene.Configure(new SignalXYSourceGenericArray<int, short>(wholeXs, wholeYs));
            var list = scene.Configure(new SignalXYSourceGenericList<int, short>(wholeXs, wholeYs));
            return scene.Draw((pack, axes) =>
            {
                var pixels = doubles.GetPixelsToDraw(pack, axes, scene.Style);
                return pixels.SequenceEqual(array.GetPixelsToDraw(pack, axes, scene.Style))
                    && pixels.SequenceEqual(list.GetPixelsToDraw(pack, axes, scene.Style))
                    && pixels.SequenceEqual(scene.Rotated ? doubles.GetPixelsToDrawVertically(pack, axes, scene.Style) : doubles.GetPixelsToDrawHorizontally(pack, axes, scene.Style))
                    && doubles.GetAxisLimits() == array.GetAxisLimits()
                    && doubles.GetAxisLimits() == list.GetAxisLimits()
                    && LoggerMatches(scene, pack, axes);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each pixel column spans exactly the points behind it, starting and ending at the first and last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EachLine_SpansThePointsBehindIt()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create().Where(static scene => scene.Last >= scene.First), static scene =>
        {
            var source = scene.Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));
            var shown = new IndexRange(scene.First, scene.Last);
            return scene.Draw((pack, axes) =>
            {
                var length = scene.Rotated ? pack.DataRect.Height : pack.DataRect.Width;
                for (var line = 0; line < length; line++)
                {
                    Pixel[] pixels = [.. scene.Rotated ? source.GetColumnPixelsY(line, shown, pack, axes) : source.GetColumnPixelsX(line, shown, pack, axes)];
                    if (!SpansPoints(scene, axes, line, length, pixels))
                    {
                        return false;
                    }
                }

                return true;
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a point in view is drawn by one column, even when it sits exactly between two. Rows overlap, so two may draw it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EveryPointInView_IsDrawnOnce()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create().Where(static scene => scene.Last >= scene.First), static scene =>
        {
            var source = scene.Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));
            var x = (scene.Xs[scene.First] * scene.Scale) + scene.Offset;
            var isInView = x > Math.Min(scene.Start, scene.End) && x < Math.Max(scene.Start, scene.End);
            var shown = new IndexRange(scene.First, scene.First);
            return scene.Draw((pack, axes) =>
            {
                var length = scene.Rotated ? pack.DataRect.Height : pack.DataRect.Width;
                var drawn = 0;
                for (var line = 0; line < length; line++)
                {
                    Pixel[] pixels = [.. scene.Rotated ? source.GetColumnPixelsY(line, shown, pack, axes) : source.GetColumnPixelsX(line, shown, pack, axes)];
                    drawn += pixels.Length;
                }

                return !isInView || drawn == 1 || (scene.Rotated && drawn > 1);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a point moved to the edge of the plot stays on the line it came from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OutsidePoints_StayOnTheirLine()
    {
        var position = Gen.Int[1, MaximumPosition - 1];
        var distance = Gen.Int[MaximumPosition + 1, MaximumPosition * MaximumPosition];
        var inputs = Gen.Select(position, position, distance, Gen.Int[-MaximumPosition, MaximumPosition], Gen.Enum<ConnectStyle>(), Gen.Bool, Gen.Bool);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (along, across, distance, outsideAcross, style, rotated, before) = input;
            var plot = new PixelRect(0, MaximumPosition, MaximumPosition, 0);

            // Vertical pixels count from the top, so a line that rises starts below the plot.
            var outsideAlong = before == rotated ? distance : MaximumPosition - distance;
            var inside = rotated ? new Pixel(across, along) : new Pixel(along, across);
            var outside = rotated ? new Pixel(outsideAcross, outsideAlong) : new Pixel(outsideAlong, outsideAcross);
            Pixel[] pixels = before ? [outside, inside, inside] : [inside, inside, outside];
            SignalInterpolation.InterpolateOutside(plot, pixels, style, rotated, before, !before);

            var moved = before ? pixels[0] : pixels[^1];
            var (first, second) = before ? (outside, inside) : (inside, outside);
            var corner = style == ConnectStyle.StepHorizontal ? new Pixel(second.X, first.Y) : new Pixel(first.X, second.Y);
            var edge = rotated ? moved.Y : moved.X;
            return (Math.Abs(edge + 1) < Tolerance || Math.Abs(edge - MaximumPosition - 1) < Tolerance)
                && (style == ConnectStyle.Straight ? IsBetween(first, moved, second) : IsBetween(first, moved, corner) || IsBetween(corner, moved, second));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks lines that are too short, or that run along the edge, are left alone, and unknown styles are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Interpolation_LeavesOtherLinesAlone()
    {
        var plot = new PixelRect(0, MaximumPosition, MaximumPosition, 0);
        Pixel[] shortLine = [new(-MaximumPosition, 0), new(1, 1)];
        Pixel[] along = [new(1, -MaximumPosition), new(1, 1), new(1, MaximumPosition)];
        Pixel[] expected = [.. along];
        Pixel[] unknown = [new(-MaximumPosition, 0), new(1, 1), new(MaximumPosition, 1)];

        SignalInterpolation.InterpolateOutside(plot, shortLine, ConnectStyle.Straight, rotated: false, hasBefore: true, hasAfter: true);
        SignalInterpolation.InterpolateOutside(plot, along, ConnectStyle.Straight, rotated: false, hasBefore: true, hasAfter: true);

        await Assert.That(shortLine[0].X).IsEqualTo(-MaximumPosition);
        await Assert.That(along.SequenceEqual(expected)).IsTrue();
        await Assert.That(() => SignalInterpolation.InterpolateOutside(plot, unknown, (ConnectStyle)(-1), rotated: false, hasBefore: true, hasAfter: false)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks sources refuse unpaired values, and refuse to draw values that go backwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidValues_AreRefused()
    {
        var scene = new SignalScene([1, 0], [0, 0], 1, 0, 0, 1, ConnectStyle.Straight, false, -MaximumPosition, MaximumPosition);
        var source = scene.Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));

        await Assert.That(static () => new SignalXYSourceDoubleArray([1], [])).Throws<ArgumentException>();
        await Assert.That(static () => new SignalXYSourceGenericArray<int, int>([1], [])).Throws<ArgumentException>();
        await Assert.That(static () => new SignalXYSourceGenericList<int, int>([1], [])).Throws<ArgumentException>();
        await Assert.That(() => scene.Draw((pack, axes) => source.GetPixelsToDraw(pack, axes, scene.Style).Count > 0)).Throws<InvalidDataException>();
    }

    /// <summary>Checks a list source shows points added later, and ignores a value whose partner has not arrived.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListSource_FollowsItsLists()
    {
        List<double> xs = [0];
        List<double> ys = [0];
        var source = new SignalXYSourceGenericList<double, double>(xs, ys);

        xs.Add(1);
        await Assert.That(source.Count).IsEqualTo(1);
        await Assert.That(source.MaximumIndex).IsEqualTo(0);

        ys.Add(1);
        await Assert.That(source.Count).IsEqualTo(xs.Count);
        await Assert.That(source.MaximumIndex).IsEqualTo(1);
        await Assert.That(source.GetIndex(1)).IsEqualTo(1);
    }

    /// <summary>Checks turning a signal swaps the values that its data source reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rotated_SwapsReportedValues()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create().Where(static scene => scene.Last >= scene.First), static scene =>
        {
            IDataSource source = scene.Configure(new SignalXYSourceGenericArray<double, double>(scene.Xs, scene.Ys));
            IDataSource list = scene.Configure(new SignalXYSourceGenericList<double, double>(scene.Xs, scene.Ys));
            var stored = new Coordinates(scene.Xs[scene.Last], scene.Ys[scene.Last]);
            var scaled = new Coordinates((stored.X * scene.Scale) + scene.Offset, (stored.Y * scene.Scale) - scene.Offset);
            var reported = new Coordinates(source.GetX(scene.Last), source.GetY(scene.Last));
            var reportedScaled = new Coordinates(source.GetXScaled(scene.Last), source.GetYScaled(scene.Last));
            return source.GetCoordinate(scene.Last) == stored
                && list.GetCoordinate(scene.Last) == stored
                && source.GetCoordinateScaled(scene.Last) == scaled
                && reported == (scene.Rotated ? new(stored.Y, stored.X) : stored)
                && reportedScaled == (scene.Rotated ? new(scaled.Y, scaled.X) : scaled)
                && source.GetXClosestIndex(scene.Rotated ? new(0, scaled.X) : new(scaled.X, 0)) == scene.Last
                && source.IsSorted()
                && !source.PreferCoordinates;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a logger draws the same pixels as a source, when both show every point.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="pack">The render.</param>
    /// <param name="axes">The axes.</param>
    /// <returns>Whether the pixels match.</returns>
    private static bool LoggerMatches(SignalScene scene, RenderPack pack, IAxes axes)
    {
        var points = new List<Coordinates>();
        for (var index = 0; index < scene.Xs.Length; index++)
        {
            points.Add(new(scene.Xs[index] * scene.Scale, scene.Ys[index]));
        }

        var logger = new DataLoggerSource(points) { XOffset = scene.Offset, YOffset = -scene.Offset, YScale = scene.Scale };
        var source = (scene with { First = 0, Last = scene.Xs.Length - 1 }).Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));
        var expected = source.GetPixelsToDraw(pack, axes, scene.Style);
        return expected.SequenceEqual(scene.Rotated ? logger.GetPixelsToDrawVertically(pack, axes, scene.Style) : logger.GetPixelsToDrawHorizontally(pack, axes, scene.Style));
    }

    /// <summary>Compares the pixels of one line with the points that belong to it. A point exactly on an edge may round to either side of it.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="line">The column or row.</param>
    /// <param name="length">The number of columns or rows.</param>
    /// <param name="pixels">The pixels drawn.</param>
    /// <returns>Whether they show the points.</returns>
    private static bool SpansPoints(SignalScene scene, IAxes axes, int line, float length, Pixel[] pixels) =>
        IsSpan(scene, GetPositionsBehind(scene, axes, line, length, EdgeRounding, EdgeRounding), pixels)
        || IsSpan(scene, GetPositionsBehind(scene, axes, line, length, EdgeRounding, -EdgeRounding), pixels)
        || IsSpan(scene, GetPositionsBehind(scene, axes, line, length, -EdgeRounding, EdgeRounding), pixels)
        || IsSpan(scene, GetPositionsBehind(scene, axes, line, length, -EdgeRounding, -EdgeRounding), pixels);

    /// <summary>Checks pixels start, end and spread like the positions they stand for.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="behind">The positions, in the order they are drawn.</param>
    /// <param name="pixels">The pixels drawn.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsSpan(SignalScene scene, float[] behind, Pixel[] pixels)
    {
        var drawn = Array.ConvertAll(pixels, pixel => scene.Rotated ? pixel.X : pixel.Y);
        if (behind.Length == 0 || drawn.Length == 0)
        {
            return behind.Length == drawn.Length;
        }

        var startsAndEndsTogether = Math.Abs(drawn[0] - behind[0]) < Tolerance && Math.Abs(drawn[^1] - behind[^1]) < Tolerance;
        Array.Sort(drawn);
        Array.Sort(behind);
        return startsAndEndsTogether
            && Math.Abs(drawn[0] - behind[0]) < Tolerance
            && Math.Abs(drawn[^1] - behind[^1]) < Tolerance;
    }

    /// <summary>Looks at every point to find those that belong to one line.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="line">The column or row.</param>
    /// <param name="length">The number of columns or rows.</param>
    /// <param name="lowRounding">How far to move the lower edge.</param>
    /// <param name="highRounding">How far to move the higher edge.</param>
    /// <returns>The pixel position of each Y value, in the order they are drawn.</returns>
    private static float[] GetPositionsBehind(SignalScene scene, IAxes axes, int line, float length, double lowRounding, double highRounding)
    {
        var unit = (scene.End - scene.Start) / length;
        var from = scene.Start + (unit * line);
        var to = from + unit + (scene.Rotated ? unit * RowOverlap : 0);
        var (lowest, highest) = (Math.Min(from, to) + lowRounding, Math.Max(from, to) + highRounding);
        var behind = new List<float>();
        for (var index = scene.First; index <= scene.Last; index++)
        {
            var x = (scene.Xs[index] * scene.Scale) + scene.Offset;
            var y = (scene.Ys[index] * scene.Scale) - scene.Offset;
            if (x >= lowest && x < highest)
            {
                behind.Add(scene.Rotated ? axes.GetPixelX(y) : axes.GetPixelY(y));
            }
        }

        if (unit < 0)
        {
            behind.Reverse();
        }

        return [.. behind];
    }

    /// <summary>Checks a pixel lies on the straight line between two others.</summary>
    /// <param name="start">One end.</param>
    /// <param name="pixel">The pixel.</param>
    /// <param name="end">The other end.</param>
    /// <returns>Whether it lies on the line.</returns>
    private static bool IsBetween(Pixel start, Pixel pixel, Pixel end)
    {
        var direct = start.DistanceFrom(end);
        var through = start.DistanceFrom(pixel) + pixel.DistanceFrom(end);
        return through - direct < Tolerance;
    }
}
