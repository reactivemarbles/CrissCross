// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
namespace CrissCross.Plot.DataSources;

/// <summary>Reads points from two lists of numbers, which may grow.</summary>
/// <typeparam name="TX">The type of the X values.</typeparam>
/// <typeparam name="TY">The type of the Y values.</typeparam>
/// <param name="Xs">The X values.</param>
/// <param name="Ys">The Y values.</param>
internal readonly record struct GenericListPoints<TX, TY>(IReadOnlyList<TX> Xs, IReadOnlyList<TY> Ys) : ISortedPoints
{
    /// <inheritdoc/>
    public int Count => Math.Min(Xs.Count, Ys.Count);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetX(int index) => NumericConversion.GenericToDouble(Xs, index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetY(int index) => NumericConversion.GenericToDouble(Ys, index);
}
