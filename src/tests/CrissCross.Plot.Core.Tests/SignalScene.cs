// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A signal, and the view it is drawn in.</summary>
/// <param name="Xs">The X values: different whole numbers in ascending order.</param>
/// <param name="Ys">The Y values.</param>
/// <param name="Scale">The scale of both values.</param>
/// <param name="Offset">The offset of the X values. Y values use its opposite, so that mixing them up shows.</param>
/// <param name="First">The first index to show.</param>
/// <param name="Last">The last index to show.</param>
/// <param name="Style">How the points are joined.</param>
/// <param name="Rotated">Whether X values run up the vertical axis.</param>
/// <param name="Start">The value at the start of both axes.</param>
/// <param name="End">The value at the end of both axes, which is smaller than the start on a reversed axis.</param>
internal sealed record SignalScene(double[] Xs, double[] Ys, double Scale, double Offset, int First, int Last, ConnectStyle Style, bool Rotated, double Start, double End)
{
    /// <summary>The most points in a signal, which is more than one per pixel.</summary>
    private const int MaximumLength = 150;

    /// <summary>The largest value.</summary>
    private const int MaximumValue = 100;

    /// <summary>The largest scale.</summary>
    private const int MaximumScale = 3;

    /// <summary>The size of the drawing. Small, so that several points share a pixel column.</summary>
    private const int Size = 90;

    /// <summary>The space around the data area, twice over at the top. It leaves sizes that often put a point exactly between two rows or columns.</summary>
    private const int Margin = 10;

    /// <summary>Makes scenes with part of a signal in view, all of it or none of it.</summary>
    /// <returns>The generator.</returns>
    internal static Gen<SignalScene> Create() =>
        from steps in Gen.Int[1, MaximumScale].Array[0, MaximumLength]
        from origin in Gen.Int[-MaximumValue, MaximumValue]
        from ys in Gen.Int[-MaximumValue, MaximumValue].Array[steps.Length]
        from scale in Gen.OneOf(1, MaximumScale)
        from offset in Gen.Int[-MaximumScale, MaximumScale]
        from first in Gen.Int[0, Math.Max(0, steps.Length - 1)]
        from last in Gen.Int[first, Math.Max(first, steps.Length - 1)]
        from hides in Gen.Bool
        from style in Gen.Enum<ConnectStyle>()
        from rotated in Gen.Bool
        from start in Gen.Int[-MaximumValue, MaximumValue]
        from length in Gen.Int[1, MaximumValue + MaximumValue]
        from reversed in Gen.Bool
        select new SignalScene(
            Accumulate(origin, steps),
            Array.ConvertAll(ys, static value => (double)value),
            scale,
            offset,
            hides ? first : 0,
            hides && steps.Length > 0 ? last : steps.Length - 1,
            style,
            rotated,
            reversed ? start + length : start,
            reversed ? start : start + length);

    /// <summary>Gives a source the same view of the values as this scene.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The same source.</returns>
    internal SignalXYSourceBase Configure(SignalXYSourceBase source)
    {
        source.XScale = Scale;
        source.YScale = Scale;
        source.XOffset = Offset;
        source.YOffset = -Offset;
        source.MinimumIndex = First;
        source.MaximumIndex = Last;
        source.Rotated = Rotated;
        return source;
    }

    /// <summary>Runs a check with everything that a drawing needs.</summary>
    /// <param name="check">The check.</param>
    /// <returns>The result of the check.</returns>
    internal bool Draw(Func<RenderPack, IAxes, bool> check)
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(Start, End, Start, End);

        // Without a fixed area the size depends on the fonts of the machine.
        plot.Layout.Fixed(new PixelRect(Margin, Size - Margin, Size - Margin, Margin + Margin));
        using var bitmap = new SKBitmap(1, 1);
        using var canvas = new SKCanvas(bitmap);
        using var pack = new RenderPack(plot, new(0, Size, Size, 0), canvas);
        pack.CalculateLayout();
        return check(pack, new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = pack.DataRect });
    }

    /// <summary>Adds up steps from an origin.</summary>
    /// <param name="origin">The value before the first step.</param>
    /// <param name="steps">The steps.</param>
    /// <returns>The value after each step.</returns>
    private static double[] Accumulate(int origin, int[] steps)
    {
        double position = origin;
        return Array.ConvertAll(steps, step => position += step);
    }
}
