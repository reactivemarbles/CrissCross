// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Provides a signal from two arrays of doubles. The X values must be in ascending order.</summary>
[System.Diagnostics.DebuggerDisplay("SignalXYSourceDoubleArray: {Count}")]
public class SignalXYSourceDoubleArray : SignalXYSourceBase
{
    /// <summary>The X values.</summary>
    private readonly double[] _xs;

    /// <summary>The Y values.</summary>
    private readonly double[] _ys;

    /// <summary>Initializes a new instance of the <see cref="SignalXYSourceDoubleArray"/> class.</summary>
    /// <param name="xs">The X values, in ascending order.</param>
    /// <param name="ys">The Y values.</param>
    /// <exception cref="ArgumentException">The arrays have different lengths.</exception>
    public SignalXYSourceDoubleArray(double[] xs, double[] ys)
    {
        ThrowIfUnpaired(xs.Length, ys.Length);
        _xs = xs;
        _ys = ys;
    }

    /// <inheritdoc/>
    public override int Count => _xs.Length;

    /// <inheritdoc/>
    private protected override ISortedSignal CreateSignal(IndexRange shown, Coordinates scale, Coordinates offset) =>
        new SortedSignal<DoubleArrayPoints>(new(_xs, _ys), shown, scale, offset);

    /// <inheritdoc/>
    private protected override double GetXValue(int index) => _xs[index];

    /// <inheritdoc/>
    private protected override double GetYValue(int index) => _ys[index];
}
