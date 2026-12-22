// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
namespace CrissCross.Plot.DataSources;

/// <summary>Moves points that are far outside the plot to its edge, because very distant points cause drawing faults.</summary>
public static class SignalInterpolation
{
    /// <summary>The fewest pixels that include a point inside the plot.</summary>
    private const int MinimumPixelCount = 3;

    /// <summary>Moves the first point to just left of the plot, without changing the line inside it.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="pixels">The pixels, including the outside point.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <exception cref="ArgumentOutOfRangeException">The style is not known.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InterpolateBeforeX(RenderPack rp, Pixel[] pixels, ConnectStyle connectStyle) =>
        InterpolateOutside(rp.DataRect, pixels, connectStyle, rotated: false, hasBefore: true, hasAfter: false);

    /// <summary>Moves the first point to just below the plot, without changing the line inside it.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="pixels">The pixels, including the outside point.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <exception cref="ArgumentOutOfRangeException">The style is not known.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InterpolateBeforeY(RenderPack rp, Pixel[] pixels, ConnectStyle connectStyle) =>
        InterpolateOutside(rp.DataRect, pixels, connectStyle, rotated: true, hasBefore: true, hasAfter: false);

    /// <summary>Moves the last point to just right of the plot, without changing the line inside it.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="pixels">The pixels, including the outside point.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <exception cref="ArgumentOutOfRangeException">The style is not known.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InterpolateAfterX(RenderPack rp, Pixel[] pixels, ConnectStyle connectStyle) =>
        InterpolateOutside(rp.DataRect, pixels, connectStyle, rotated: false, hasBefore: false, hasAfter: true);

    /// <summary>Moves the last point to just above the plot, without changing the line inside it.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="pixels">The pixels, including the outside point.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <exception cref="ArgumentOutOfRangeException">The style is not known.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InterpolateAfterY(RenderPack rp, Pixel[] pixels, ConnectStyle connectStyle) =>
        InterpolateOutside(rp.DataRect, pixels, connectStyle, rotated: true, hasBefore: false, hasAfter: true);

    /// <summary>Moves the points outside the plot to one pixel past its edge.</summary>
    /// <param name="dataRect">The area to draw in.</param>
    /// <param name="pixels">The pixels, including any outside points.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <param name="rotated">Whether the line runs from bottom to top.</param>
    /// <param name="hasBefore">Whether the first point is outside the plot.</param>
    /// <param name="hasAfter">Whether the last point is outside the plot.</param>
    /// <exception cref="ArgumentOutOfRangeException">The style is not known.</exception>
    internal static void InterpolateOutside(PixelRect dataRect, Pixel[] pixels, ConnectStyle connectStyle, bool rotated, bool hasBefore, bool hasAfter)
    {
        if (pixels.Length < MinimumPixelCount)
        {
            return;
        }

        if (hasBefore)
        {
            pixels[0] = Cross(pixels[0], pixels[1], pixels[0], rotated ? dataRect.Bottom + 1 : dataRect.Left - 1, connectStyle, rotated);
        }

        if (!hasAfter)
        {
            return;
        }

        var inside = pixels[^(MinimumPixelCount - 1)];
        pixels[^1] = Cross(inside, pixels[^1], pixels[^1], rotated ? dataRect.Top - 1 : dataRect.Right + 1, connectStyle, rotated);
    }

    /// <summary>Finds where the line between two points crosses an edge.</summary>
    /// <param name="first">The first point.</param>
    /// <param name="second">The second point.</param>
    /// <param name="outside">Whichever of the two is outside the plot.</param>
    /// <param name="edge">The position of the edge.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <param name="rotated">Whether the edge is horizontal.</param>
    /// <returns>The crossing, or the outside point when the line runs along the edge.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The style is not known.</exception>
    private static Pixel Cross(Pixel first, Pixel second, Pixel outside, float edge, ConnectStyle connectStyle, bool rotated)
    {
        var length = rotated ? second.Y - first.Y : second.X - first.X;
        if (Math.Abs(length) <= float.Epsilon)
        {
            return outside;
        }

        // A step first moves along one direction, so it crosses a vertical edge level with one point and a horizontal edge level with the other.
        var part = connectStyle switch
        {
            ConnectStyle.Straight => (edge - (rotated ? first.Y : first.X)) / length,
            ConnectStyle.StepHorizontal => rotated ? 1 : 0,
            ConnectStyle.StepVertical => rotated ? 0 : 1,
            _ => throw new ArgumentOutOfRangeException(nameof(connectStyle), connectStyle, "Unsupported connection style."),
        };
        return rotated
            ? new(first.X + ((second.X - first.X) * part), edge)
            : new(edge, first.Y + ((second.Y - first.Y) * part));
    }
}
