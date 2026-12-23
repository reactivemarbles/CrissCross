// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AxisRules;

/// <summary>Changes the length of an axis range without moving its middle or turning it around.</summary>
internal static class AxisRangeResizer
{
    /// <summary>Divides a length into the parts either side of the middle.</summary>
    private const double Half = 0.5;

    /// <summary>Sets the length of a range.</summary>
    /// <param name="range">The range.</param>
    /// <param name="length">The new length, which is never negative.</param>
    internal static void SetLength(CoordinateRangeMutable range, double length)
    {
        var center = range.Center;
        var half = range.Min > range.Max ? -length * Half : length * Half;
        range.Set(center - half, center + half);
    }
}
