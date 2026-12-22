// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
namespace CrissCross.Plot.DataSources;

/// <summary>Reads points from a list of coordinates.</summary>
/// <param name="Items">The coordinates.</param>
internal readonly record struct CoordinateListPoints(List<Coordinates> Items) : ISortedPoints
{
    /// <inheritdoc/>
    public int Count => Items.Count;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetX(int index) => Items[index].X;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetY(int index) => Items[index].Y;
}
