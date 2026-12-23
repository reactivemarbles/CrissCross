// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Statistics;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Lists everything that can be added to a plot. The ways listed under one name all add the same thing.</summary>
internal static class PlottableCatalogue
{
    /// <summary>Half a unit.</summary>
    private const double Half = 0.5;

    /// <summary>The smaller radius of a flattened ring.</summary>
    private const double Narrow = 1.5;

    /// <summary>A position near the start of the points.</summary>
    private const int Near = 2;

    /// <summary>The position in the middle of the points.</summary>
    private const int Middle = 3;

    /// <summary>A position near the end of the points.</summary>
    private const int Far = 4;

    /// <summary>The position of the last point, which is also the number of points.</summary>
    private const int Last = 5;

    /// <summary>The width and height of an image.</summary>
    private const int ImageSize = 8;

    /// <summary>The angle where arcs start.</summary>
    private const int ArcStart = 10;

    /// <summary>The angle that arcs cover.</summary>
    private const int ArcSweep = 120;

    /// <summary>A gentle angle.</summary>
    private const int Slope = 30;

    /// <summary>A steep angle.</summary>
    private const int Steep = 80;

    /// <summary>The name of the first range.</summary>
    private const string FirstName = "First";

    /// <summary>The name of the second range.</summary>
    private const string SecondName = "Second";

    /// <summary>The text beside a bracket.</summary>
    private const string Caption = "Width";

    /// <summary>The X values of the sample points.</summary>
    private static readonly double[] _xs = [1, 2, 3, 4, 5];

    /// <summary>The Y values of the sample points.</summary>
    private static readonly double[] _ys = [2, 4, 1, 5, 3];

    /// <summary>The lower edge of filled areas.</summary>
    private static readonly double[] _low = [1, 1, 0, 2, 1];

    /// <summary>The same points as whole numbers.</summary>
    private static readonly int[] _wholeXs = [1, 2, 3, 4, 5];

    /// <summary>The same Y values as whole numbers.</summary>
    private static readonly int[] _wholeYs = [2, 4, 1, 5, 3];

    /// <summary>The same points as coordinates.</summary>
    private static readonly Coordinates[] _points = [new(1, 2), new(2, 4), new(3, 1), new(4, 5), new(5, 3)];

    /// <summary>Points with a height.</summary>
    private static readonly Coordinates3d[] _heights = [new(1, 1, 0), new(5, 1, 2), new(1, 5, 4), new(5, 5, 9), new(3, 2, 5), new(2, 4, 1)];

    /// <summary>A grid of numbers.</summary>
    private static readonly double[][] _grid = [[1, 2, 3], [4, 9, 6], [7, 8, 5]];

    /// <summary>Prices over four days.</summary>
    private static readonly OHLC[] _prices =
    [
        new(2, 5, 1, 4, DateTime.FromOADate(1), TimeSpan.FromDays(1)),
        new(4, 6, 3, 3.5, DateTime.FromOADate(2), TimeSpan.FromDays(1)),
        new(3.5, 4, 2, 2.5, DateTime.FromOADate(3), TimeSpan.FromDays(1)),
        new(2.5, 5, 2, 5, DateTime.FromOADate(4), TimeSpan.FromDays(1)),
    ];

    /// <summary>Gets each item with the ways to add it.</summary>
    internal static Dictionary<string, Func<Plot, IPlottable>[]> Items { get; } = new(StringComparer.Ordinal)
    {
        ["Annotation"] = [static plot => plot.Add.Annotation("Note")],
        ["AnnularEllipticalSector"] =
        [
            static plot => plot.Add.AnnularEllipticalSector(new(Middle, Middle), Near, Narrow, 1, Half, Degrees(ArcStart), Degrees(ArcSweep)),
            static plot => plot.Add.AnnularEllipticalSector(Middle, Middle, Near, Narrow, 1, Half, Degrees(ArcStart), Degrees(ArcSweep)),
        ],
        ["AnnularSector"] =
        [
            static plot => plot.Add.AnnularSector(new(Middle, Middle), Near, 1, Degrees(ArcStart), Degrees(ArcSweep)),
            static plot => plot.Add.AnnularSector(Middle, Middle, Near, 1, Degrees(ArcStart), Degrees(ArcSweep)),
            static plot => plot.Add.AnnularEllipticalSector(Middle, Middle, Near, Near, 1, 1, Degrees(ArcStart), Degrees(ArcSweep)),
        ],
        ["Arc"] =
        [
            static plot => plot.Add.Arc(new(Middle, Middle), Near, Degrees(ArcStart), Degrees(ArcSweep)),
            static plot => plot.Add.Arc(Middle, Middle, Near, Degrees(ArcStart), Degrees(ArcSweep)),
            static plot => plot.Add.EllipticalArc(new(Middle, Middle), Near, Near, Degrees(ArcStart), Degrees(ArcSweep)),
            static plot => plot.Add.EllipticalArc(Middle, Middle, Near, Near, Degrees(ArcStart), Degrees(ArcSweep)),
        ],
        ["Arrow"] =
        [
            static plot => plot.Add.Arrow(new(1, Near), new(Far, Last)),
            static plot => plot.Add.Arrow(1, Near, Far, Last),
            static plot => plot.Add.Arrow(new(1, Near, Far, Last)),
        ],
        ["BackgroundText"] = [static plot => plot.Add.BackgroundText("Draft")],
        ["Bar"] =
        [
            static plot => plot.Add.Bar(Middle, Far, Half),
            static plot => plot.Add.Bar(new Bar { Position = Middle, Value = Far, Error = Half, FillColor = plot.Add.Palette.GetColor(0) }),
        ],
        ["Bars"] =
        [
            static plot => plot.Add.Bars(_xs, _ys),
            static plot => plot.Add.Bars(_xs, _wholeYs),
        ],
        ["BarsFromObjects"] =
        [
            static plot => plot.Add.Bars(CreateBars()),
            static plot => plot.Add.Bars(new List<Bar>(CreateBars())),
        ],
        ["BarsFromValues"] =
        [
            static plot => plot.Add.Bars(_ys),
            static plot => plot.Add.Bars([0, 1, Near, Middle, Far], _ys),
        ],
        ["Benchmark"] = [static plot => plot.Add.Plottable(new Benchmark { IsVisible = true })],
        ["Boxes"] =
        [
            static plot => plot.Add.Boxes([CreateBox()]),
            static plot => plot.Add.Box(CreateBox()),
        ],
        ["Bracket"] =
        [
            static plot => plot.Add.Bracket(new(1, Near), new(Far, Near), Caption),
            static plot => plot.Add.Bracket(1, Near, Far, Near, Caption),
            static plot => plot.Add.Bracket(new(1, Near, Far, Near), Caption),
        ],
        ["Callout"] =
        [
            static plot => plot.Add.Callout("Peak", Near, Near, Far, Last),
            static plot => plot.Add.Callout("Peak", new(Near, Near), new(Far, Last)),
        ],
        ["Candlestick"] =
        [
            static plot => plot.Add.Candlestick(_prices),
            static plot => plot.Add.Candlestick(new List<OHLC>(_prices)),
        ],
        ["Circle"] =
        [
            static plot => plot.Add.Circle(new(Middle, Middle), 1),
            static plot => plot.Add.Circle(Middle, Middle, 1),
            static plot => plot.Add.Ellipse(new(Middle, Middle), 1, 1),
            static plot => plot.Add.Ellipse(Middle, Middle, 1, 1),
        ],
        ["CircleSector"] =
        [
            static plot => plot.Add.CircleSector(new(Middle, Middle), Near, Degrees(ArcStart), Degrees(ArcSweep)),
            static plot => plot.Add.CircleSector(Middle, Middle, Near, Degrees(ArcStart), Degrees(ArcSweep)),
            static plot => plot.Add.EllipticalSector(new(Middle, Middle), Near, Near, Degrees(ArcStart), Degrees(ArcSweep)),
            static plot => plot.Add.EllipticalSector(Middle, Middle, Near, Near, Degrees(ArcStart), Degrees(ArcSweep)),
        ],
        ["ContourLines"] =
        [
            static plot => plot.Add.ContourLines(_heights),
        ],
        ["ContourLinesFromGrid"] = [static plot => plot.Add.ContourLines(CreateHeightGrid())],
        ["Coxcomb"] = [static plot => plot.Add.Coxcomb(_ys)],
        ["CoxcombFromSlices"] = [static plot => plot.Add.Coxcomb(CreateSlices())],
        ["Crosshair"] = [static plot => plot.Add.Crosshair(Middle, Far)],
        ["DataLogger"] =
        [
            static plot => plot.Add.DataLogger([.. _points]),
            static plot => Fill(plot.Add.DataLogger(), static logger => logger.Add(_xs, _ys)),
            static plot => Fill(plot.Add.DataLogger(), static logger => logger.Add(_points)),
        ],
        ["DataStreamer"] =
        [
            static plot => Fill(plot.Add.DataStreamer(Last), static streamer => streamer.AddRange(_ys)),
            static plot => Fill(plot.Add.DataStreamer(Last), static streamer => streamer.Add(_ys)),
            static plot => Fill(plot.Add.DataStreamer(Last), static streamer => Array.ForEach(_ys, streamer.Add)),
        ],
        ["DataStreamerXY"] =
        [
            static plot => Fill(plot.Add.DataStreamerXY(Last), static streamer => Array.ForEach(_points, streamer.Add)),
            static plot => Fill(plot.Add.DataStreamerXY(Last), static streamer => Array.ForEach(_points, point => streamer.Add(point.X, point.Y))),
        ],
        ["EllipseTurned"] = [static plot => plot.Add.Ellipse(Middle, Middle, Near, 1, Degrees(Slope))],
        ["ErrorBar"] = [static plot => plot.Add.ErrorBar(_xs, _ys, _low)],
        ["FillY"] =
        [
            static plot => plot.Add.FillY(_xs, _low, _ys),
            static plot => plot.Add.FillY([.. Array.ConvertAll(_wholeXs, static x => (_xs[x - 1], _low[x - 1], _ys[x - 1]))]),
            static plot => plot.Add.FillY(_wholeXs, static x => (_xs[x - 1], _low[x - 1], _ys[x - 1])),
        ],
        ["FillYBetweenScatters"] = [static plot => plot.Add.FillY(new(new ScatterSourceDoubleArray(_xs, _low)), new(new ScatterSourceDoubleArray(_xs, _ys)))],
        ["FinancialTimeAxis"] = [static plot => plot.Add.Plottable(new FinancialTimeAxis(Array.ConvertAll(_prices, static price => price.DateTime)))],
        ["FloatingAxisX"] = [static plot => plot.Add.Plottable(new FloatingAxis(plot.Axes.Bottom))],
        ["FloatingAxisY"] = [static plot => plot.Add.Plottable(new FloatingAxis(plot.Axes.Left))],
        ["Function"] =
        [
            static plot => plot.Add.Function(Math.Sin),
            static plot => plot.Add.Function(new FunctionSource(Math.Sin)),
        ],
        ["Heatmap"] = [static plot => plot.Add.Heatmap(new RectangularGrid<double>(_grid))],
        ["HeatmapFromHeights"] = [static plot => plot.Add.Heatmap(CreateHeightGrid())],
        ["Histogram"] = [static plot => plot.Add.Histogram(Histogram.WithBinCount(Middle, _ys))],
        ["HorizontalLine"] = [static plot => plot.Add.HorizontalLine(Middle)],
        ["HorizontalSpan"] = [static plot => plot.Add.HorizontalSpan(Near, Far)],
        ["ImageMarker"] = [static plot => plot.Add.ImageMarker(new(Middle, Middle), new(ImageSize, ImageSize, Colors.Red))],
        ["ImageRect"] = [static plot => plot.Add.ImageRect(new(ImageSize, ImageSize, Colors.Red), new(1, Far, 1, Far))],
        ["InteractiveHorizontalLine"] = [static plot => plot.Add.InteractiveHorizontalLine(Middle)],
        ["InteractiveHorizontalLineSegment"] = [static plot => plot.Add.InteractiveHorizontalLineSegment(1, Far, Middle)],
        ["InteractiveHorizontalSpan"] = [static plot => plot.Add.InteractiveHorizontalSpan(Near, Far)],
        ["InteractiveLineSegment"] = [static plot => plot.Add.InteractiveLineSegment(new(1, Near, Far, Last))],
        ["InteractiveMarker"] = [static plot => plot.Add.InteractiveMarker(new(Middle, Middle))],
        ["InteractiveRectangle"] = [static plot => plot.Add.InteractiveRectangle(new(1, Far, 1, Far))],
        ["InteractiveTrendLine"] = [static plot => plot.Add.InteractiveTrendLine(new(1, Near, Far, Last))],
        ["InteractiveVerticalLine"] = [static plot => plot.Add.InteractiveVerticalLine(Middle)],
        ["InteractiveVerticalLineSegment"] = [static plot => plot.Add.InteractiveVerticalLineSegment(Middle, 1, Far)],
        ["InteractiveVerticalSpan"] = [static plot => plot.Add.InteractiveVerticalSpan(Near, Far)],
        ["IsoLines"] = [static plot => plot.Add.Plottable(new IsoLines())],
        ["Line"] =
        [
            static plot => plot.Add.Line(1, Near, Far, Last),
            static plot => plot.Add.Line(new(1, Near), new(Far, Last)),
            static plot => plot.Add.Line(new(1, Near, Far, Last)),
        ],
        ["Lollipop"] =
        [
            static plot => plot.Add.Lollipop(_points),
            static plot => plot.Add.Lollipop(_ys, _xs),
        ],
        ["LollipopFromValues"] = [static plot => plot.Add.Lollipop(_ys)],
        ["Marker"] =
        [
            static plot => plot.Add.Marker(Middle, Far),
            static plot => plot.Add.Marker(new(Middle, Far)),
        ],
        ["Markers"] =
        [
            static plot => plot.Add.Markers(_xs, _ys),
            static plot => plot.Add.Markers(_points),
            static plot => plot.Add.Markers(new List<Coordinates>(_points)),
            static plot => plot.Add.Markers(_wholeXs, _wholeYs),
            static plot => plot.Add.Markers(new List<int>(_wholeXs), new List<int>(_wholeYs)),
        ],
        ["OHLC"] = [static plot => plot.Add.OHLC([.. _prices])],
        ["Phasor"] =
        [
            static plot => plot.Add.Phasor([new(Near, Degrees(Slope)), new(Middle, Degrees(Steep))]),
            static plot => Fill(plot.Add.Phasor(), static phasor => phasor.Points.AddRange([new(Near, Degrees(Slope)), new(Middle, Degrees(Steep))])),
        ],
        ["Pie"] = [static plot => plot.Add.Pie(_ys)],
        ["PieFromSlices"] = [static plot => plot.Add.Pie(CreateSlices())],
        ["PolarAxis"] = [static plot => plot.Add.PolarAxis(Far)],
        ["Polygon"] =
        [
            static plot => plot.Add.Polygon(_points),
            static plot => plot.Add.Polygon(_xs, _ys),
            static plot => plot.Add.Polygon(_wholeXs, _wholeYs),
        ],
        ["Population"] = [static plot => plot.Add.Population(_ys, Middle)],
        ["Radar"] =
        [
            static plot => plot.Add.Radar(_ys),
            static plot => plot.Add.Radar([_ys]),
        ],
        ["RadarFromGrid"] = [static plot => plot.Add.Radar(new RectangularGrid<double>(_grid))],
        ["RadialGaugePlot"] = [static plot => plot.Add.RadialGaugePlot(_ys)],
        ["Ranges"] = [static plot => plot.Add.Ranges([(FirstName, new(1, Middle)), (SecondName, new(Near, Last))])],
        ["RangesHorizontal"] = [static plot => plot.Add.Ranges([(FirstName, new(1, Middle)), (SecondName, new(Near, Last))], horizontal: true)],
        ["Rectangle"] =
        [
            static plot => plot.Add.Rectangle(1, Far, 1, Last),
            static plot => plot.Add.Rectangle(new(1, Far, 1, Last)),
        ],
        ["ScaleBar"] = [static plot => plot.Add.ScaleBar(1, 1)],
        ["Scatter"] =
        [
            static plot => plot.Add.Scatter(_xs, _ys),
            static plot => plot.Add.Scatter(_points),
            static plot => plot.Add.Scatter(new List<Coordinates>(_points)),
            static plot => plot.Add.Scatter(_wholeXs, _wholeYs),
            static plot => plot.Add.Scatter(new List<int>(_wholeXs), new List<int>(_wholeYs)),
            static plot => plot.Add.Scatter(new ScatterSourceDoubleArray(_xs, _ys)),
        ],
        ["ScatterLine"] =
        [
            static plot => plot.Add.ScatterLine(_xs, _ys),
            static plot => plot.Add.ScatterLine(_points),
            static plot => plot.Add.ScatterLine(new List<Coordinates>(_points)),
            static plot => plot.Add.ScatterLine(_wholeXs, _wholeYs),
            static plot => plot.Add.ScatterLine(new List<int>(_wholeXs), new List<int>(_wholeYs)),
            static plot => plot.Add.ScatterLine(new ScatterSourceDoubleArray(_xs, _ys)),
        ],
        ["ScatterPoint"] =
        [
            static plot => plot.Add.Scatter(Middle, Far),
            static plot => plot.Add.Scatter(new Coordinates(Middle, Far)),
        ],
        ["ScatterPoints"] =
        [
            static plot => plot.Add.ScatterPoints(_xs, _ys),
            static plot => plot.Add.ScatterPoints(_points),
            static plot => plot.Add.ScatterPoints(new List<Coordinates>(_points)),
            static plot => plot.Add.ScatterPoints(_wholeXs, _wholeYs),
            static plot => plot.Add.ScatterPoints(new List<int>(_wholeXs), new List<int>(_wholeYs)),
            static plot => plot.Add.ScatterPoints(new ScatterSourceDoubleArray(_xs, _ys)),
        ],
        ["Signal"] =
        [
            static plot => plot.Add.Signal(_ys),
            static plot => plot.Add.Signal(_wholeYs),
            static plot => plot.Add.Signal((IReadOnlyList<int>)new List<int>(_wholeYs)),
            static plot => plot.Add.Signal(new SignalSourceDouble(_ys, 1)),
            static plot => plot.Add.Signal(new FastSignalSourceDouble(_ys, 1)),
        ],
        ["SignalConst"] = [static plot => plot.Add.SignalConst(_ys)],
        ["SignalXY"] =
        [
            static plot => plot.Add.SignalXY(_xs, _ys),
            static plot => plot.Add.SignalXY(_wholeXs, _wholeYs),
            static plot => plot.Add.SignalXY(new List<double>(_xs), new List<double>(_ys)),
            static plot => plot.Add.SignalXY(new SignalXYSourceDoubleArray(_xs, _ys)),
        ],
        ["SmithChartAxis"] = [static plot => plot.Add.SmithChartAxis()],
        ["StackedRanges"] = [static plot => plot.Add.StackedRanges([(FirstName, [1, Near, Far]), (SecondName, [Near, Middle, Last])])[0]],
        ["StackedRangesHorizontal"] = [static plot => plot.Add.StackedRanges([(FirstName, [1, Near, Far]), (SecondName, [Near, Middle, Last])], horizontal: true)[0]],
        ["Text"] =
        [
            static plot => plot.Add.Text("Label", Near, Middle),
            static plot => plot.Add.Text("Label", new(Near, Middle)),
        ],
        ["TickModifierLabel"] = [static plot => plot.Add.Plottable(new TickModifierLabel(plot.Axes.Left) { LabelFormatter = static exponent => $"e{exponent}" })],
        ["Tooltip"] =
        [
            static plot => plot.Add.Tooltip(Near, Near, "Here", Far, Far),
            static plot => plot.Add.Tooltip(new(Near, Near), "Here", new(Far, Far)),
        ],
        ["TriangularAxis"] = [static plot => plot.Add.TriangularAxis()],
        ["TriangularAxisReversed"] = [static plot => plot.Add.TriangularAxis(clockwise: false)],
        ["TriangulatedNetwork"] = [static plot => plot.Add.Plottable(new TINPlot(_heights))],
        ["VectorField"] = [static plot => plot.Add.VectorField([new(new(1, 1), new Vector2(1, Near)), new(new(Middle, Middle), new Vector2(-1, 1))])],
        ["VerticalLine"] = [static plot => plot.Add.VerticalLine(Middle)],
        ["VerticalSpan"] = [static plot => plot.Add.VerticalSpan(Near, Far)],
    };

    /// <summary>Gets the name of each item.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IEnumerable<string> GetNames() => Items.Keys;

    /// <summary>Creates an angle.</summary>
    /// <param name="degrees">The size in degrees.</param>
    /// <returns>The angle.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Angle Degrees(double degrees) => Angle.FromDegrees(degrees);

    /// <summary>Changes an item after it is added.</summary>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <param name="item">The item.</param>
    /// <param name="change">The change.</param>
    /// <returns>The same item.</returns>
    private static T Fill<T>(T item, Action<T> change)
    {
        change(item);
        return item;
    }

    /// <summary>Creates bars that show each kind of bar: above and below its base, sideways, labelled and with an error.</summary>
    /// <returns>The bars.</returns>
    private static Bar[] CreateBars() =>
    [
        new() { Position = 1, Value = Far, Error = 1, Label = "Up" },
        new() { Position = Near, Value = 1, ValueBase = Middle, Label = "Down" },
        new() { Position = Far, Value = Last, Orientation = Orientation.Horizontal, Label = "Across" },
    ];

    /// <summary>Creates a box with every part.</summary>
    /// <returns>The box.</returns>
    private static Box CreateBox() => new() { Position = Middle, BoxMin = Near, BoxMiddle = Middle, BoxMax = Far, WhiskerMin = 1, WhiskerMax = Last, FillColor = Colors.Green };

    /// <summary>Creates labelled slices.</summary>
    /// <returns>The slices.</returns>
    private static List<PieSlice> CreateSlices() => [new(Near, Colors.Red, "Red"), new(Middle, Colors.Green, "Green"), new(Far, Colors.Blue)];

    /// <summary>Creates a square grid of heights.</summary>
    /// <returns>The grid.</returns>
    private static RectangularGrid<Coordinates3d> CreateHeightGrid()
    {
        var heights = new Coordinates3d[_grid.Length][];
        for (var row = 0; row < heights.Length; row++)
        {
            heights[row] = new Coordinates3d[_grid[row].Length];
            for (var column = 0; column < heights[row].Length; column++)
            {
                heights[row][column] = new(column, row, _grid[row][column]);
            }
        }

        return new(heights);
    }
}
