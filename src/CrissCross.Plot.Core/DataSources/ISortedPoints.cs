// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Reads points whose X values are in ascending order.</summary>
internal interface ISortedPoints
{
    /// <summary>Gets the number of points.</summary>
    int Count { get; }

    /// <summary>Gets the X value of a point, before scaling.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    double GetX(int index);

    /// <summary>Gets the Y value of a point, before scaling.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    double GetY(int index);
}
