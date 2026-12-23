// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Searches and draws points whose X values are in ascending order, however they are stored.</summary>
internal interface ISortedSignal
{
    /// <summary>Gets the pixels that draw the signal, with one point beyond each side of the plot when there is one.</summary>
    /// <param name="dataRect">The area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <returns>The pixels.</returns>
    Pixel[] GetPixels(PixelRect dataRect, IAxes axes, ConnectStyle connectStyle, bool rotated);

    /// <summary>Adds the pixels that show the points behind one column, or one row when rotated.</summary>
    /// <param name="pixels">Receives up to four pixels: enter, the two extremes and exit.</param>
    /// <param name="line">The column counted from the left, or the row counted from the bottom.</param>
    /// <param name="visible">The indexes to look at.</param>
    /// <param name="dataRect">The area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <returns>The number of pixels added.</returns>
    int AddLine(Span<Pixel> pixels, int line, IndexRange visible, PixelRect dataRect, IAxes axes, bool rotated);

    /// <summary>Gets the lowest and highest Y values between two points.</summary>
    /// <param name="first">The index of one end.</param>
    /// <param name="last">The index of the other end. Both ends are included.</param>
    /// <returns>The range, scaled and offset.</returns>
    CoordinateRange GetRangeY(int first, int last);

    /// <summary>Gets the area the shown points cover.</summary>
    /// <returns>The limits, or no limits when there are no points.</returns>
    AxisLimits GetLimits();

    /// <summary>Finds the point at an X value, or the next one, without going past the last index.</summary>
    /// <param name="x">The X value.</param>
    /// <param name="indexes">The indexes to search.</param>
    /// <returns>The index.</returns>
    int FindIndex(double x, IndexRange indexes);
}
