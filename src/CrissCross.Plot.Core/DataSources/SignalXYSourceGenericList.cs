// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Provides a signal from two lists of numbers, which may grow. The X values must be in ascending order.</summary>
/// <typeparam name="Tx">The type of the X values.</typeparam>
/// <typeparam name="Ty">The type of the Y values.</typeparam>
[System.Diagnostics.DebuggerDisplay("SignalXYSourceGenericList: {Count}")]
public class SignalXYSourceGenericList<Tx, Ty> : SignalXYSourceBase
{
    /// <summary>The X values.</summary>
    private readonly IReadOnlyList<Tx> _xs;

    /// <summary>The Y values.</summary>
    private readonly IReadOnlyList<Ty> _ys;

    /// <summary>Initializes a new instance of the <see cref="SignalXYSourceGenericList{Tx, Ty}"/> class.</summary>
    /// <param name="xs">The X values, in ascending order.</param>
    /// <param name="ys">The Y values.</param>
    /// <exception cref="ArgumentException">The lists have different lengths.</exception>
    public SignalXYSourceGenericList(IReadOnlyList<Tx> xs, IReadOnlyList<Ty> ys)
    {
        ThrowIfUnpaired(xs.Count, ys.Count);
        _xs = xs;
        _ys = ys;
    }

    /// <summary>Gets the number of complete points. One list may be longer while points are being added.</summary>
    public override int Count => Math.Min(_xs.Count, _ys.Count);

    /// <inheritdoc/>
    private protected override ISortedSignal CreateSignal(IndexRange shown, Coordinates scale, Coordinates offset) =>
        new SortedSignal<GenericListPoints<Tx, Ty>>(new(_xs, _ys), shown, scale, offset);

    /// <inheritdoc/>
    private protected override double GetXValue(int index) => NumericConversion.GenericToDouble(_xs, index);

    /// <inheritdoc/>
    private protected override double GetYValue(int index) => NumericConversion.GenericToDouble(_ys, index);
}
