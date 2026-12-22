// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
namespace CrissCross.Plot.DataSources;

/// <summary>Reads points from two arrays of doubles.</summary>
/// <param name="Xs">The X values.</param>
/// <param name="Ys">The Y values.</param>
internal readonly record struct DoubleArrayPoints(double[] Xs, double[] Ys) : ISortedPoints
{
    /// <inheritdoc/>
    public int Count => Xs.Length;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetX(int index) => Xs[index];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetY(int index) => Ys[index];
}
