// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures comparing the small value types that plots use everywhere.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("PrimitiveEqualityBenchmark")]
public class PrimitiveEqualityBenchmark
{
    /// <summary>A far edge that differs from the near one.</summary>
    private const int Far = 10;

    /// <summary>The first limits.</summary>
    private AxisLimits _limits;

    /// <summary>Equal limits.</summary>
    private AxisLimits _sameLimits;

    /// <summary>The first range.</summary>
    private CoordinateRange _range;

    /// <summary>An equal range.</summary>
    private CoordinateRange _sameRange;

    /// <summary>The first pixel.</summary>
    private Pixel _pixel;

    /// <summary>An equal pixel.</summary>
    private Pixel _samePixel;

    /// <summary>Creates equal pairs, so that every field is compared.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _limits = new(0, Far, 0, Far);
        _sameLimits = new(0, Far, 0, Far);
        _range = new(0, Far);
        _sameRange = new(0, Far);
        _pixel = new(0, Far);
        _samePixel = new(0, Far);
    }

    /// <summary>Compares axis limits.</summary>
    /// <returns>Whether they are equal.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Limits() => _limits.Equals(_sameLimits);

    /// <summary>Compares ranges.</summary>
    /// <returns>Whether they are equal.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Range() => _range.Equals(_sameRange);

    /// <summary>Compares pixels.</summary>
    /// <returns>Whether they are equal.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Pixels() => _pixel.Equals(_samePixel);
}
