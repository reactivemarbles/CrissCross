// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using SkiaSharp;
using PlotFigure = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures drawing each type of chart. The empty chart shows the cost that every other chart also pays.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ChartTypeRenderBenchmark: {Chart}")]
public class ChartTypeRenderBenchmark : IDisposable
{
    /// <summary>The width of the drawing.</summary>
    private const int Width = 800;

    /// <summary>The height of the drawing.</summary>
    private const int Height = 600;

    /// <summary>The number of points in charts that draw a series.</summary>
    private const int PointCount = 100;

    /// <summary>The number of rows and columns in charts that draw a grid.</summary>
    private const int GridSize = 20;

    /// <summary>The number of slices, gauges and spokes in round charts.</summary>
    private const int SliceCount = 6;

    /// <summary>Half of the height between the edges of a filled band.</summary>
    private const double BandSize = 0.5;

    /// <summary>The horizontal positions of a series.</summary>
    private static readonly double[] Xs = Generate.Consecutive(PointCount);

    /// <summary>The vertical positions of a series.</summary>
    private static readonly double[] Ys = Generate.Sin(PointCount);

    /// <summary>The upper edge of a band around the series.</summary>
    private static readonly double[] Upper = Generate.Sin(PointCount, offset: BandSize);

    /// <summary>The lower edge of a band around the series.</summary>
    private static readonly double[] Lower = Generate.Sin(PointCount, offset: -BandSize);

    /// <summary>The size of each error bar.</summary>
    private static readonly double[] Errors = Generate.Repeating(PointCount, BandSize);

    /// <summary>The size of each slice, gauge and spoke.</summary>
    private static readonly double[] Slices = Generate.Consecutive(SliceCount, first: 1);

    /// <summary>Adds each type of chart to a plot.</summary>
    private static readonly Dictionary<string, Action<PlotFigure>> Builders = new(StringComparer.Ordinal)
    {
        ["Empty"] = static _ => { },
        ["Annotation"] = static plot => _ = plot.Add.Annotation("Note"),
        ["Bars"] = static plot => _ = plot.Add.Bars(Ys),
        ["Box"] = static plot => _ = plot.Add.Boxes(CreateBoxes()),
        ["Candlestick"] = static plot => _ = plot.Add.Candlestick(CreatePrices()),
        ["ContourLines"] = static plot => _ = plot.Add.ContourLines(CreateSurface()),
        ["Coxcomb"] = static plot => _ = plot.Add.Coxcomb(Slices),
        ["Crosshair"] = static plot => _ = plot.Add.Crosshair(0, 0),
        ["DataStreamer"] = static plot => plot.Add.DataStreamer(PointCount).AddRange(Ys),
        ["Ellipse"] = static plot => _ = plot.Add.Ellipse(0, 0, 1, 1),
        ["ErrorBar"] = static plot => _ = plot.Add.ErrorBar(Xs, Ys, Errors),
        ["FillY"] = static plot => _ = plot.Add.FillY(Xs, Lower, Upper),
        ["Function"] = static plot => _ = plot.Add.Function(Math.Sin),
        ["Heatmap"] = static plot => _ = plot.Add.Heatmap(Generate.Sin2D(GridSize, GridSize)),
        ["Lollipop"] = static plot => _ = plot.Add.Lollipop(Ys),
        ["Markers"] = static plot => _ = plot.Add.Markers(Xs, Ys),
        ["Ohlc"] = static plot => _ = plot.Add.OHLC(CreatePrices()),
        ["Pie"] = static plot => _ = plot.Add.Pie(Slices),
        ["PolarAxis"] = static plot => _ = plot.Add.PolarAxis(),
        ["Polygon"] = static plot => _ = plot.Add.Polygon(Xs, Ys),
        ["Population"] = static plot => _ = plot.Add.Population(Ys),
        ["Radar"] = static plot => _ = plot.Add.Radar(Slices),
        ["RadialGauge"] = static plot => _ = plot.Add.RadialGaugePlot(Slices),
        ["ScatterLine"] = static plot => _ = plot.Add.ScatterLine(Xs, Ys),
        ["Text"] = static plot => _ = plot.Add.Text("Label", 0, 0),
        ["VectorField"] = static plot => _ = plot.Add.VectorField(Generate.SampleVectors(GridSize, GridSize)),
        ["VerticalSpan"] = static plot => _ = plot.Add.VerticalSpan(0, 1),
    };

    /// <summary>The drawing surface.</summary>
    private SKSurface _surface = null!;

    /// <summary>The plot to draw.</summary>
    private PlotFigure _plot = null!;

    /// <summary>Gets the names of the chart types.</summary>
    public static IEnumerable<string> Charts => Builders.Keys;

    /// <summary>Gets or sets the type of chart to draw.</summary>
    [ParamsSource(nameof(Charts))]
    public string Chart { get; set; } = "Empty";

    /// <summary>Creates the plot, and draws it once so that the measurement leaves out work that is only done the first time.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _surface = SKSurface.Create(new SKImageInfo(Width, Height));
        _plot = new();
        Builders[Chart](_plot);
        Render();
    }

    /// <summary>Draws the plot.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Render() => _plot.Render(_surface.Canvas, Width, Height);

    /// <summary>Releases the plot and the surface.</summary>
    [GlobalCleanup]
    public void Cleanup()
    {
        _plot.Dispose();
        _surface.Dispose();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases the plot and the surface.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        Cleanup();
    }

    /// <summary>Creates one box for each slice.</summary>
    /// <returns>The boxes.</returns>
    private static List<Box> CreateBoxes()
    {
        List<Box> boxes = [];
        foreach (var size in Slices)
        {
            boxes.Add(new() { Position = size, BoxMin = 0, BoxMax = size, WhiskerMin = -size, WhiskerMax = size + size });
        }

        return boxes;
    }

    /// <summary>Creates one day of prices for each point.</summary>
    /// <returns>The prices.</returns>
    private static List<OHLC> CreatePrices()
    {
        var start = new DateTime(2_026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        List<OHLC> prices = [];
        for (var index = 0; index < PointCount; index++)
        {
            prices.Add(new(Ys[index], Upper[index], Lower[index], int.IsEvenInteger(index) ? Upper[index] : Lower[index], start.AddDays(index), TimeSpan.FromDays(1)));
        }

        return prices;
    }

    /// <summary>Creates a smooth surface.</summary>
    /// <returns>The points of the surface.</returns>
    private static Coordinates3d[] CreateSurface()
    {
        var points = new Coordinates3d[GridSize * GridSize];
        for (var index = 0; index < points.Length; index++)
        {
            var row = index / GridSize;
            var column = index % GridSize;
            points[index] = new(column, row, Math.Sin(row * BandSize) + Math.Cos(column * BandSize));
        }

        return points;
    }
}
