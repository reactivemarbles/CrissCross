// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using Signal = CrissCross.Plot.Plottables.Signal;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks evenly spaced signals against their values, for every kind of source.</summary>
public sealed class SignalPropertyTests
{
    /// <summary>The largest value, and the largest value at the start of an axis.</summary>
    private const int MaximumValue = 100;

    /// <summary>The most values in a signal, which is more than one per pixel.</summary>
    private const int MaximumCount = 300;

    /// <summary>The largest scale and offset.</summary>
    private const int MaximumScale = 5;

    /// <summary>The largest search distance, in pixels.</summary>
    private const int MaximumDistance = 40;

    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const double Tolerance = 0.01;

    /// <summary>Makes a source of each kind.</summary>
    private static readonly Func<int[], double, ISignalSource>[] _sources =
    [
        static (ys, period) => new SignalSourceDouble(ToDoubles(ys), period),
        static (ys, period) => new FastSignalSourceDouble(ToDoubles(ys), period, MaximumScale),
        static (ys, period) => new SignalSourceGenericArray<int>(ys, period),
        static (ys, period) => new SignalSourceGenericList<int>(ys, period),
        static (ys, period) => new SignalConstSource<int>(ys, period),
    ];

    /// <summary>Makes signals with part of their values hidden, on normal and reversed axes.</summary>
    private static readonly Gen<Scene> _scenes =
        from ys in Gen.Int[-MaximumValue, MaximumValue].Array[1, MaximumCount]
        from period in Gen.OneOf(1, 0.25, MaximumScale)
        from offset in Gen.Int[-MaximumScale, MaximumScale]
        from scale in Gen.Int[1, MaximumScale]
        from first in Gen.Int[0, ys.Length - 1]
        from last in Gen.Int[first, ys.Length - 1]
        from hides in Gen.Bool
        from start in Gen.Int[-MaximumValue, MaximumValue]
        from length in Gen.Int[1, MaximumValue]
        from reversed in Gen.Bool
        from kind in Gen.Int[0, _sources.Length - 1]
        select new Scene(kind, ys, period, offset, scale, hides ? first : 0, hides ? last : ys.Length - 1, reversed ? start + length : start, reversed ? start : start + length);

    /// <summary>Checks a source gives back its values, and limits that just hold the visible ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Sources_DescribeTheirValues()
    {
        var checks = PropertyCheck.Holds(_scenes, static scene =>
        {
            var source = scene.CreateSource();
            var limits = source.GetLimits();
            var visible = scene.Ys.AsSpan(scene.First, scene.Last - scene.First + 1).ToArray();
            var (bottom, top) = (double.PositiveInfinity, double.NegativeInfinity);
            foreach (var value in visible)
            {
                bottom = Math.Min(bottom, (value * scene.Scale) - scene.Offset);
                top = Math.Max(top, (value * scene.Scale) - scene.Offset);
            }

            return ((double[])[.. source.GetYs()]).AsSpan().SequenceEqual(ToDoubles(scene.Ys))
                && ((double[])[.. source.GetYs(0, int.MaxValue)]).AsSpan().SequenceEqual(ToDoubles(visible))
                && limits == new AxisLimits(source.GetX(scene.First), source.GetX(scene.Last), bottom, top)
                && source.GetLimitsX() == limits.HorizontalRange
                && source.GetLimitsY() == limits.VerticalRange;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the pixel columns of a drawing cover every visible value, and reach no further than their own values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Columns_CoverTheVisibleValues()
    {
        var checks = PropertyCheck.Holds(_scenes, static scene => scene.Draw((axes, _) =>
        {
            var source = scene.CreateSource();
            var columns = new PixelColumn[(int)axes.DataRect.Width];
            for (var index = 0; index < columns.Length; index++)
            {
                columns[index] = source.GetPixelColumn(axes, index);
                if (columns[index].HasData && !scene.Reaches(source, axes, columns[index]))
                {
                    return false;
                }
            }

            for (var index = scene.First; index <= scene.Last; index++)
            {
                var point = scene.GetPixel(source, axes, index);
                if (point.X > axes.DataRect.Left && point.X < axes.DataRect.Right && !Array.Exists(columns, column => Covers(column, point)))
                {
                    return false;
                }
            }

            return true;
        }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a signal finds the value nearest the pointer, in both directions or along X only.</summary>
    /// <param name="alongOnly">Whether only the distance along X counts.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Signal_FindsTheNearestValue(bool alongOnly)
    {
        var pointers = Gen.Select(Gen.Double[0, 1], Gen.Double[0, 1], Gen.Int[1, MaximumDistance]);
        var checks = PropertyCheck.Holds(Gen.Select(_scenes, pointers), input =>
        {
            var (scene, (across, up, distance)) = input;
            return scene.Draw((axes, details) =>
            {
                var area = axes.DataRect;
                var pointer = new Pixel(area.Left + (across * area.Width), area.Top + (up * area.Height));
                var location = new Coordinates(axes.GetCoordinateX(pointer.X), axes.GetCoordinateY(pointer.Y));
                var source = scene.CreateSource();
                var signal = new Signal(source) { Axes = axes };
                var found = alongOnly ? signal.GetNearestX(location, details, distance) : signal.GetNearest(location, details, distance);
                var nearest = double.PositiveInfinity;
                for (var index = scene.First; index <= scene.Last; index++)
                {
                    nearest = Math.Min(nearest, GetDistance(scene.GetPixel(source, axes, index), pointer, alongOnly));
                }

                return Math.Abs(nearest - distance) < Tolerance
                    || (nearest > distance
                        ? found == DataPoint.None
                        : found != DataPoint.None && GetDistance(scene.GetPixel(source, axes, found.Index), pointer, alongOnly) - nearest < Tolerance);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a source with its own search is used, and one with none is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherSources_NeedTheirOwnSearch()
    {
        var signal = new Signal(DispatchProxy.Create<ISearchableSource, SourceStandIn>());

        await Assert.That(signal.GetNearest(default, default).Index).IsEqualTo(nameof(IGetNearest.GetNearest).Length);
        await Assert.That(signal.GetNearestX(default, default).Index).IsEqualTo(nameof(IGetNearest.GetNearestX).Length);

        signal.Data = DispatchProxy.Create<ISignalSource, SourceStandIn>();
        await Assert.That(() => signal.GetNearest(default, default)).Throws<NotSupportedException>();
        await Assert.That(() => signal.GetNearestX(default, default)).Throws<NotSupportedException>();
    }

    /// <summary>Converts whole numbers.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The same numbers.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double[] ToDoubles(int[] values) => Array.ConvertAll(values, static value => (double)value);

    /// <summary>Checks a column is next to a point, and as tall.</summary>
    /// <param name="column">The column.</param>
    /// <param name="point">The point.</param>
    /// <returns>Whether the column covers it.</returns>
    private static bool Covers(PixelColumn column, Pixel point) =>
        column.HasData
        && Math.Abs(column.X - point.X) <= 1 + Tolerance
        && point.Y >= column.Top - Tolerance
        && point.Y <= column.Bottom + Tolerance;

    /// <summary>Measures between two pixels.</summary>
    /// <param name="point">The first pixel.</param>
    /// <param name="pointer">The second pixel.</param>
    /// <param name="alongOnly">Whether only the distance along X counts.</param>
    /// <returns>The distance.</returns>
    private static double GetDistance(Pixel point, Pixel pointer, bool alongOnly)
    {
        double across = Math.Abs(point.X - pointer.X);
        double up = alongOnly ? 0 : point.Y - pointer.Y;
        return Math.Sqrt((across * across) + (up * up));
    }

    /// <summary>A signal, and the view it is drawn in.</summary>
    /// <param name="Kind">The kind of source.</param>
    /// <param name="Ys">The values.</param>
    /// <param name="Period">The distance between values.</param>
    /// <param name="Offset">The offset of the X values. Y values use its opposite, so that mixing them up shows.</param>
    /// <param name="Scale">The scale of the Y values.</param>
    /// <param name="First">The first index to show.</param>
    /// <param name="Last">The last index to show.</param>
    /// <param name="Start">The value at the start of the horizontal axis.</param>
    /// <param name="End">The value at the end of the horizontal axis.</param>
    private sealed record Scene(int Kind, int[] Ys, double Period, double Offset, double Scale, int First, int Last, double Start, double End)
    {
        /// <summary>The width and height of the drawing.</summary>
        private const int Size = 100;

        /// <summary>The space around the data area, twice over at the top so that width and height differ.</summary>
        private const int Margin = 10;

        /// <summary>Creates the source.</summary>
        /// <returns>The source.</returns>
        internal ISignalSource CreateSource()
        {
            var source = _sources[Kind](Ys, Period);
            source.XOffset = Offset;
            source.YOffset = -Offset;
            source.YScale = Scale;
            source.MinimumIndex = First;
            source.MaximumIndex = Last;
            return source;
        }

        /// <summary>Finds where a value belongs in the drawing.</summary>
        /// <param name="source">The source, for its positions along X.</param>
        /// <param name="axes">The axes.</param>
        /// <param name="index">The index of the value.</param>
        /// <returns>The pixel.</returns>
        internal Pixel GetPixel(ISignalSource source, IAxes axes, int index) => new(axes.GetPixelX(source.GetX(index)), axes.GetPixelY((Ys[index] * Scale) - Offset));

        /// <summary>Checks a column only reaches values inside it, or the one that leads into it.</summary>
        /// <param name="source">The source.</param>
        /// <param name="axes">The axes.</param>
        /// <param name="column">The column.</param>
        /// <returns>Whether each end of the column is at one of those values.</returns>
        internal bool Reaches(ISignalSource source, IAxes axes, PixelColumn column)
        {
            var reach = 1 + (Period * axes.DataRect.Width / Math.Abs(End - Start)) + Tolerance;
            var (hasTop, hasBottom) = (false, false);
            for (var index = First; index <= Last; index++)
            {
                var point = GetPixel(source, axes, index);
                var isInReach = Math.Abs(point.X - column.X) <= reach;
                hasTop |= isInReach && Math.Abs(point.Y - column.Top) < Tolerance;
                hasBottom |= isInReach && Math.Abs(point.Y - column.Bottom) < Tolerance;
            }

            return hasTop && hasBottom && column.Enter >= column.Top && column.Enter <= column.Bottom && column.Exit >= column.Top && column.Exit <= column.Bottom;
        }

        /// <summary>Runs a check with everything that a drawing needs.</summary>
        /// <param name="check">The check.</param>
        /// <returns>The result of the check.</returns>
        internal bool Draw(Func<IAxes, RenderDetails, bool> check)
        {
            using var plot = new Plot();
            plot.Axes.SetLimits(Start, End, -MaximumValue, MaximumValue);
            plot.Layout.Fixed(new PixelRect(Margin, Size - Margin, Size - Margin, Margin + Margin));
            plot.DrawLayout(Size, Size);
            return check(new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = plot.LastRender.DataRect }, plot.LastRender);
        }
    }
}
