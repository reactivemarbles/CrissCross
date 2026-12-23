// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares the point a line finds near the pointer with a search through every point.</summary>
public sealed class NearestPointPropertyTests
{
    /// <summary>The largest rounding error allowed in a distance.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>The length of both axes.</summary>
    private const int AxisLength = 100;

    /// <summary>The width of the plot, in pixels. It differs from the height, so that mixing them up shows.</summary>
    private const int PlotWidth = 200;

    /// <summary>The height of the plot, in pixels.</summary>
    private const int PlotHeight = 100;

    /// <summary>The most points in a line.</summary>
    private const int MaximumCount = 12;

    /// <summary>The largest gap between two points, and how far the pointer can leave the axes.</summary>
    private const int MaximumStep = 20;

    /// <summary>The largest offset and scale.</summary>
    private const int MaximumOffset = 5;

    /// <summary>The largest search distance, in pixels.</summary>
    private const int MaximumDistance = 60;

    /// <summary>Makes loggers with ties, no points, turned axes and reversed axes.</summary>
    private static readonly Gen<LoggerView> _views =
        from steps in Gen.Int[0, MaximumStep].Array[0, MaximumCount]
        from ys in Gen.Int[0, AxisLength].Array[steps.Length]
        from start in Gen.Int[-MaximumStep, AxisLength]
        from pointerX in Gen.Int[-MaximumStep, AxisLength + MaximumStep]
        from pointerY in Gen.Int[-MaximumStep, AxisLength + MaximumStep]
        from offset in Gen.Int[-MaximumOffset, MaximumOffset]
        from scale in Gen.Int[1, MaximumOffset]
        from distance in Gen.Int[0, MaximumDistance]
        from rotated in Gen.Bool
        from reversed in Gen.Bool
        select new LoggerView(CreatePoints(start, steps, ys), new(pointerX, pointerY), offset, scale, distance, rotated, reversed);

    /// <summary>Checks a logger finds the point nearest the pointer, or none when all are too far.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Logger_FindsTheNearestPoint()
    {
        var checks = PropertyCheck.Holds(_views, static view => Finds(view, static (logger, view, plot) => logger.GetNearest(view.Pointer, plot, view.Distance), alongOnly: false));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a logger finds the point nearest along its X values, on either side of the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Logger_FindsTheNearestX()
    {
        var checks = PropertyCheck.Holds(_views, static view => Finds(view, static (logger, view, plot) => logger.GetNearestX(view.Pointer, plot, view.Distance), alongOnly: true));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a scatter line finds the nearest index along X, or the one at or after the pointer when its points are in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scatter_FindsTheNearestIndex()
    {
        var inputs = Gen.Select(Gen.Int[-AxisLength, AxisLength].Array[1, MaximumCount], Gen.Int[-AxisLength, AxisLength], Gen.Int[1, MaximumOffset], Gen.Int[-MaximumOffset, MaximumOffset]);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (values, pointer, scale, offset) = input;
            var points = Array.ConvertAll(values, static value => new Coordinates(value, 0));
            using var plot = new Plot();
            var scatter = plot.Add.Scatter(points);
            scatter.ScaleX = scale;
            scatter.OffsetX = offset;

            var found = ((IDataSource)scatter).GetXClosestIndex(new(pointer, 0));
            var positions = Array.ConvertAll(values, value => (value * scale) + offset);
            var isSorted = true;
            var nearest = int.MaxValue;
            var next = int.MaxValue;
            for (var index = 0; index < positions.Length; index++)
            {
                isSorted &= index == 0 || positions[index] >= positions[index - 1];
                nearest = Math.Min(nearest, Math.Abs(positions[index] - pointer));
                next = positions[index] >= pointer ? Math.Min(next, positions[index]) : next;
            }

            return isSorted
                ? positions[found] == (next == int.MaxValue ? positions[^1] : next)
                : Math.Abs(positions[found] - pointer) == nearest;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a scatter line finds its nearest point when it is scaled, moved, out of order or only partly shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scatter_FindsTheNearestShownPoint()
    {
        var points = Gen.Select(Gen.Int[0, AxisLength], Gen.Int[0, AxisLength], static (x, y) => new Coordinates(x, y));
        var inputs =
            from values in points.Array[1, MaximumCount]
            from isSorted in Gen.Bool
            from first in Gen.Int[0, values.Length - 1]
            from last in Gen.Int[first, values.Length - 1]
            from scale in Gen.OneOf(Gen.Const(1), Gen.Int[1, MaximumOffset], Gen.Int[-MaximumOffset, -1])
            from offset in Gen.Int[-MaximumOffset, MaximumOffset]
            from pointer in points
            select (Values: isSorted ? Sort(values) : values, First: first, Last: last, Scale: scale, Offset: offset, Pointer: pointer);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            using var plot = new Plot();
            var scatter = plot.Add.Scatter(input.Values);
            (scatter.MinRenderIndex, scatter.MaxRenderIndex) = (input.First, input.Last);
            (scatter.ScaleX, scatter.ScaleY, scatter.OffsetX, scatter.OffsetY) = (input.Scale, input.Scale, input.Offset, -input.Offset);
            plot.Axes.SetLimits(0, AxisLength, 0, AxisLength);
            plot.DrawLayout(PlotWidth, PlotHeight);
            var area = plot.LastRender.DataRect;
            var (perX, perY) = (area.Width / (double)AxisLength, area.Height / (double)AxisLength);
            var (nearest, nearestX) = (double.PositiveInfinity, double.PositiveInfinity);
            for (var index = input.First; index <= input.Last; index++)
            {
                nearest = Math.Min(nearest, GetDistance(index));
                nearestX = Math.Min(nearestX, GetDistanceX(index));
            }

            var found = scatter.GetNearest(input.Pointer, plot.LastRender, float.MaxValue);
            var foundX = scatter.GetNearestX(input.Pointer, plot.LastRender, float.MaxValue);
            return Math.Abs(GetDistance(found.Index) - nearest) < Tolerance && found.Coordinates == GetPoint(found.Index)
                && Math.Abs(GetDistanceX(foundX.Index) - nearestX) < Tolerance && foundX.Coordinates == GetPoint(foundX.Index)
                && found.Index >= input.First && found.Index <= input.Last && foundX.Index >= input.First && foundX.Index <= input.Last;

            Coordinates GetPoint(int index) => new((input.Values[index].X * input.Scale) + input.Offset, (input.Values[index].Y * input.Scale) - input.Offset);

            double GetDistanceX(int index) => Math.Abs(GetPoint(index).X - input.Pointer.X) * perX;

            double GetDistance(int index)
            {
                var up = (GetPoint(index).Y - input.Pointer.Y) * perY;
                return Math.Sqrt((GetDistanceX(index) * GetDistanceX(index)) + (up * up));
            }
        });

        await Assert.That(checks).IsGreaterThan(0);

        static Coordinates[] Sort(Coordinates[] values)
        {
            Coordinates[] sorted = [.. values];
            Array.Sort(sorted, static (first, second) => first.X.CompareTo(second.X));
            return sorted;
        }
    }

    /// <summary>Compares a search with one through every point.</summary>
    /// <param name="view">The logger and pointer.</param>
    /// <param name="search">The search to check.</param>
    /// <param name="alongOnly">Whether only the distance along the X values counts.</param>
    /// <returns>Whether they agree.</returns>
    private static bool Finds(LoggerView view, Func<DataLogger, LoggerView, PixelRect, DataPoint> search, bool alongOnly)
    {
        using var plot = new Plot();
        var logger = plot.Add.DataLogger();
        logger.Axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
        logger.Rotated = view.Rotated;
        logger.Data.XOffset = view.Offset;
        logger.Data.YOffset = -view.Offset;
        logger.Data.YScale = view.Scale;
        logger.Add(view.Points);
        var (first, last) = view.Reversed ? (AxisLength, 0) : (0, AxisLength);
        plot.Axes.SetLimits(first, last, first, last);

        var nearest = double.PositiveInfinity;
        for (var index = 0; index < view.Points.Length; index++)
        {
            nearest = Math.Min(nearest, view.GetDistance(index, alongOnly));
        }

        var found = search(logger, view, new(0, PlotWidth, PlotHeight, 0));
        return nearest > view.Distance
            ? found == DataPoint.None
            : found.Coordinates == view.GetPoint(found.Index) && Math.Abs(view.GetDistance(found.Index, alongOnly) - nearest) < Tolerance;
    }

    /// <summary>Makes points whose X values never go backwards.</summary>
    /// <param name="start">The value before the first step.</param>
    /// <param name="steps">The gap before each point.</param>
    /// <param name="ys">The Y values.</param>
    /// <returns>The points.</returns>
    private static Coordinates[] CreatePoints(int start, int[] steps, int[] ys)
    {
        var points = new Coordinates[steps.Length];
        double x = start;
        for (var index = 0; index < points.Length; index++)
        {
            x += steps[index];
            points[index] = new(x, ys[index]);
        }

        return points;
    }

    /// <summary>A logger and the pointer over it.</summary>
    /// <param name="Points">The points, before they are scaled.</param>
    /// <param name="Pointer">The position of the pointer on the axes.</param>
    /// <param name="Offset">The offset of the X values. Y values use its opposite.</param>
    /// <param name="Scale">The scale of the Y values.</param>
    /// <param name="Distance">The furthest distance to accept, in pixels.</param>
    /// <param name="Rotated">Whether X values run up the vertical axis.</param>
    /// <param name="Reversed">Whether both axes run backwards.</param>
    private sealed record LoggerView(Coordinates[] Points, Coordinates Pointer, int Offset, int Scale, int Distance, bool Rotated, bool Reversed)
    {
        /// <summary>Gets a point with its scale and offset.</summary>
        /// <param name="index">The index of the point.</param>
        /// <returns>The point.</returns>
        internal Coordinates GetPoint(int index) => new(Points[index].X + Offset, (Points[index].Y * Scale) - Offset);

        /// <summary>Measures from the pointer to a point.</summary>
        /// <param name="index">The index of the point.</param>
        /// <param name="alongOnly">Whether only the distance along the X values counts.</param>
        /// <returns>The distance, in pixels.</returns>
        internal double GetDistance(int index, bool alongOnly)
        {
            var point = GetPoint(index);
            var (x, y) = Rotated ? (point.Y, point.X) : (point.X, point.Y);
            var across = Math.Abs(x - Pointer.X) * PlotWidth / AxisLength;
            var up = Math.Abs(y - Pointer.Y) * PlotHeight / AxisLength;
            if (!alongOnly)
            {
                return Math.Sqrt((across * across) + (up * up));
            }

            return Rotated ? up : across;
        }
    }
}
