// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>Provides shared coordinate and render-range behavior for signal sources.</summary>
[System.Diagnostics.DebuggerDisplay("SignalSourceBase: {Period}")]
public abstract class SignalSourceBase
{
    /// <summary>Gets or sets the horizontal coordinate distance between samples.</summary>
    public double Period { get; set; }

    /// <summary>Gets the number of signal samples.</summary>
    public abstract int Length { get; }

    /// <summary>Gets or sets the first sample index available for rendering.</summary>
    public int MinimumIndex { get; set; }

    /// <summary>Gets or sets the last sample index available for rendering.</summary>
    public int MaximumIndex { get; set; } = int.MaxValue;

    /// <summary>Gets the minimum visible sample index.</summary>
    public int MinRenderIndex => Math.Max(0, MinimumIndex);

    /// <summary>Gets the maximum visible sample index.</summary>
    public int MaxRenderIndex => Math.Min(Length - 1, MaximumIndex);

    /// <summary>Gets a value indicating whether pixel-overlap handling is enabled for signal rendering;/>.</summary>
    public bool UsePixelOverlap { get; }

    /// <summary>Gets or sets the horizontal coordinate offset.</summary>
    public double XOffset { get; set; }

    /// <summary>Gets or sets the vertical coordinate offset.</summary>
    public double YOffset { get; set; }

    /// <summary>Gets or sets the vertical coordinate scale.</summary>
    public double YScale { get; set; } = 1;

    /// <summary>Gets the sample index for a horizontal coordinate.</summary>
    /// <param name="x">The horizontal coordinate.</param>
    /// <param name="visibleDataOnly">Whether to clamp the result to the visible sample range.</param>
    /// <returns>The corresponding sample index.</returns>
    public int GetIndex(double x, bool visibleDataOnly)
    {
        var i = (int)((x - XOffset) / Period);

        if (visibleDataOnly)
        {
            i = Math.Max(i, MinRenderIndex);
            i = Math.Min(i, MaxRenderIndex);
        }

        return i;
    }

    /// <summary>Determines whether a horizontal coordinate range overlaps available signal samples.</summary>
    /// <param name="xMin">The minimum horizontal coordinate.</param>
    /// <param name="xMax">The maximum horizontal coordinate.</param>
    /// <returns><see langword="true"/> when the range overlaps visible signal data.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST1305",
        Justification = "The parameter names are retained for existing named-argument callers.")]
    public bool RangeContainsSignal(double xMin, double xMax)
    {
        var minimumIndex = GetIndex(xMin, false);
        var maximumIndex = GetIndex(xMax, false);
        return maximumIndex >= MinRenderIndex && minimumIndex <= MaxRenderIndex;
    }

    /// <summary>Gets the horizontal coordinate at the specified index.</summary>
    /// <param name="index">The signal index.</param>
    /// <returns>The horizontal coordinate.</returns>
    public double GetX(int index) => (index * Period) + XOffset;

    /// <summary>Gets the horizontal coordinate limits of the signal.</summary>
    /// <returns>The horizontal coordinate range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsX() => GetLimits().Rect.XRange;

    /// <summary>Gets the vertical coordinate limits of the signal.</summary>
    /// <returns>The vertical coordinate range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsY() => GetLimits().Rect.YRange;

    /// <summary>Gets the vertical signal limits within an index range.</summary>
    /// <param name="firstIndex">The first index, inclusive.</param>
    /// <param name="lastIndex">The last index, inclusive.</param>
    /// <returns>The minimum and maximum signal values in the range.</returns>
    public abstract SignalRangeY GetLimitsY(int firstIndex, int lastIndex);

    /// <summary>Gets the combined coordinate limits of the signal.</summary>
    /// <returns>The coordinate limits accounting for offsets and scaling.</returns>
    public AxisLimits GetLimits()
    {
        var rangeY = GetLimitsY(MinRenderIndex, MaxRenderIndex);

        return new(
            left: XOffset + (MinRenderIndex * Period),
            right: XOffset + (MaxRenderIndex * Period),
            bottom: (rangeY.Min * YScale) + YOffset,
            top: (rangeY.Max * YScale) + YOffset);
    }

    /// <summary>Gets the part of a signal inside a column of pixels, including the value that leads into it.</summary>
    /// <typeparam name="TSource">The kind of source.</typeparam>
    /// <param name="source">The source.</param>
    /// <param name="axes">The axes, which may be reversed.</param>
    /// <param name="pixelIndex">The number of pixels from the left of the data area.</param>
    /// <returns>The column, without data when the signal is somewhere else.</returns>
    internal static PixelColumn CreatePixelColumn<TSource>(TSource source, IAxes axes, int pixelIndex)
        where TSource : SignalSourceBase, ISignalSource
    {
        var pixelX = axes.DataRect.Left + pixelIndex;
        var left = axes.GetCoordinateX(pixelX);
        var right = axes.GetCoordinateX(pixelX + 1);
        var (low, high) = left <= right ? (left, right) : (right, left);
        SignalSourceBase values = source;
        if (!values.RangeContainsSignal(low, high))
        {
            return PixelColumn.WithoutData(pixelX);
        }

        var first = values.GetIndex(low, true);
        var last = values.GetIndex(high, true);
        var (entry, exit) = left <= right ? (first, last) : (last, first);
        var range = values.GetLimitsY(first, last);
        return new(
            pixelX,
            GetPixelY(source.GetY(entry)),
            GetPixelY(source.GetY(exit)),
            GetPixelY(range.Min),
            GetPixelY(range.Max));

        float GetPixelY(double value) => axes.GetPixelY((value * values.YScale) + values.YOffset);
    }
}
