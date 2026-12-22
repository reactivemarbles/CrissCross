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

/// <summary>Measures drawing sorted signals, where each pixel column shows the range of the points behind it.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("SignalRenderBenchmark: {PointCount}")]
public class SignalRenderBenchmark : IDisposable
{
    /// <summary>The width of the drawing.</summary>
    private const int Width = 800;

    /// <summary>The height of the drawing.</summary>
    private const int Height = 600;

    /// <summary>How quickly the signal changes.</summary>
    private const double AngularScale = 0.01;

    /// <summary>The drawing surface.</summary>
    private SKSurface _surface = null!;

    /// <summary>A plot with nothing in it, whose cost is part of every other result.</summary>
    private PlotFigure _empty = null!;

    /// <summary>A signal held in arrays of doubles.</summary>
    private PlotFigure _doubles = null!;

    /// <summary>A signal held in arrays of other numbers.</summary>
    private PlotFigure _numbers = null!;

    /// <summary>A signal held in lists.</summary>
    private PlotFigure _lists = null!;

    /// <summary>A signal that grows.</summary>
    private PlotFigure _logger = null!;

    /// <summary>Gets or sets the number of points.</summary>
    [Params(1_000, 100_000)]
    public int PointCount { get; set; }

    /// <summary>Creates the plots.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var xs = new double[PointCount];
        var ys = new double[PointCount];
        for (var index = 0; index < PointCount; index++)
        {
            xs[index] = index;
            ys[index] = Math.Sin(index * AngularScale);
        }

        var singles = Array.ConvertAll(ys, static value => (float)value);
        _surface = SKSurface.Create(new SKImageInfo(Width, Height));
        _empty = new();
        _doubles = new();
        _ = _doubles.Add.SignalXY(xs, ys);
        _numbers = new();
        _ = _numbers.Add.SignalXY(Array.ConvertAll(xs, static value => (float)value), singles);
        _lists = new();
        _ = _lists.Add.SignalXY(new List<double>(xs), new List<float>(singles));
        _logger = new();
        _logger.Add.DataLogger().Add(xs, ys);
    }

    /// <summary>Draws the empty plot.</summary>
    [Benchmark(Baseline = true)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Empty() => _empty.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws the signal in arrays of doubles.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void DoubleArrays() => _doubles.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws the signal in arrays of other numbers.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NumberArrays() => _numbers.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws the signal in lists.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Lists() => _lists.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws the growing signal.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Logger() => _logger.Render(_surface.Canvas, Width, Height);

    /// <summary>Releases the plots.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases the plots.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _empty.Dispose();
        _doubles.Dispose();
        _numbers.Dispose();
        _lists.Dispose();
        _logger.Dispose();
        _surface.Dispose();
    }
}
