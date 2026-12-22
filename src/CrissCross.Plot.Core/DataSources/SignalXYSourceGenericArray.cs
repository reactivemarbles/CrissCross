// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Provides a signal from two arrays of numbers. The X values must be in ascending order.</summary>
/// <typeparam name="TX">The type of the X values.</typeparam>
/// <typeparam name="TY">The type of the Y values.</typeparam>
[System.Diagnostics.DebuggerDisplay("SignalXYSourceGenericArray: {Xs}")]
public class SignalXYSourceGenericArray<TX, TY> : SignalXYSourceBase
{
    /// <summary>Initializes a new instance of the <see cref="SignalXYSourceGenericArray{TX, TY}"/> class.</summary>
    /// <param name="xs">The X values, in ascending order.</param>
    /// <param name="ys">The Y values.</param>
    /// <exception cref="ArgumentException">The arrays have different lengths.</exception>
    public SignalXYSourceGenericArray(TX[] xs, TY[] ys)
    {
        ThrowIfUnpaired(xs.Length, ys.Length);
        Xs = xs;
        Ys = ys;
    }

    /// <summary>Gets or sets the X values.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST2305", Justification = "The replaceable array setter is part of the established public API.")]
    public TX[] Xs { get; set; }

    /// <summary>Gets or sets the Y values.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST2305", Justification = "The replaceable array setter is part of the established public API.")]
    public TY[] Ys { get; set; }

    /// <inheritdoc/>
    public override int Count => Xs.Length;

    /// <inheritdoc/>
    private protected override ISortedSignal CreateSignal(IndexRange shown, Coordinates scale, Coordinates offset) =>
        new SortedSignal<GenericArrayPoints<TX, TY>>(new(Xs, Ys), shown, scale, offset);

    /// <inheritdoc/>
    private protected override double GetXValue(int index) => NumericConversion.GenericToDouble(Xs, index);

    /// <inheritdoc/>
    private protected override double GetYValue(int index) => NumericConversion.GenericToDouble(Ys, index);
}
