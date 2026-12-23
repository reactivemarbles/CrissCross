// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.AutoScalers;

/// <summary>
/// Sets axis limits to fit the plotted data, with a margin of empty space on each side.
/// Each margin is a fraction of the data span, which is the distance from the lowest to the highest value.
/// </summary>
[System.Diagnostics.DebuggerDisplay("FractionalAutoScaler: {LeftFraction}")]
public class FractionalAutoScaler : IAutoScaler
{
    /// <summary>The upper limit used when data has no valid horizontal or vertical range.</summary>
    private const double DefaultMaximum = 10;

    /// <summary>The lower limit used when data has no valid horizontal or vertical range.</summary>
    private const double DefaultMinimum = -10;

    /// <summary>The factor used to divide a total margin evenly between two sides.</summary>
    private const double FractionSplit = 0.5;

    /// <summary>The amount used to expand a range containing a single value.</summary>
    private const double SingleValuePadding = 1;

    /// <summary>Initializes a new instance of the <see cref="FractionalAutoScaler"/> class. Each total margin is split equally between its two sides.</summary>
    /// <param name="horizontal">The total of the left and right margins, as a fraction of the data span. The default is 0.1.</param>
    /// <param name="vertical">The total of the bottom and top margins, as a fraction of the data span. The default is 0.15.</param>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2309", Justification = "Optional defaults are part of the existing public API.")]
    public FractionalAutoScaler(double horizontal = .1, double vertical = .15)
    {
        LeftFraction = horizontal * FractionSplit;
        RightFraction = horizontal * FractionSplit;
        BottomFraction = vertical * FractionSplit;
        TopFraction = vertical * FractionSplit;
    }

    /// <summary>Initializes a new instance of the <see cref="FractionalAutoScaler"/> class. Each side has its own margin.</summary>
    /// <param name="left">The left margin, as a fraction of the horizontal data span.</param>
    /// <param name="right">The right margin, as a fraction of the horizontal data span.</param>
    /// <param name="bottom">The bottom margin, as a fraction of the vertical data span.</param>
    /// <param name="top">The top margin, as a fraction of the vertical data span.</param>
    public FractionalAutoScaler(double left, double right, double bottom, double top)
    {
        LeftFraction = left;
        RightFraction = right;
        BottomFraction = bottom;
        TopFraction = top;
    }

    /// <summary>Gets the fraction of the horizontal range reserved for the left margin.</summary>
    public double LeftFraction { get; private set; }

    /// <summary>Gets the fraction of the horizontal range reserved for the right margin.</summary>
    public double RightFraction { get; private set; }

    /// <summary>Gets the fraction of the vertical range reserved for the bottom margin.</summary>
    public double BottomFraction { get; private set; }

    /// <summary>Gets the fraction of the vertical range reserved for the top margin.</summary>
    public double TopFraction { get; private set; }

    /// <summary>Gets or sets a value indicating whether the horizontal axis is inverted.</summary>
    public bool InvertedX { get; set; }

    /// <summary>Gets or sets a value indicating whether the vertical axis is inverted.</summary>
    public bool InvertedY { get; set; }

    /// <summary>Sets equal left and right margins. This does not rescale any axis.</summary>
    /// <param name="horizontal">The total of the left and right margins, as a fraction of the data span. The default is 0.1.</param>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2309", Justification = "The optional default is part of the existing public API.")]
    public void SetMarginsX(double horizontal = .1)
    {
        LeftFraction = horizontal * FractionSplit;
        RightFraction = horizontal * FractionSplit;
    }

    /// <summary>Sets equal bottom and top margins. This does not rescale any axis.</summary>
    /// <param name="vertical">The total of the bottom and top margins, as a fraction of the data span. The default is 0.15.</param>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2309", Justification = "The optional default is part of the existing public API.")]
    public void SetMarginsY(double vertical = .15)
    {
        BottomFraction = vertical * FractionSplit;
        TopFraction = vertical * FractionSplit;
    }

    /// <summary>
    /// Rescales every axis that the plottables use. A plottable is an item drawn on a plot.
    /// Each axis is reset, fitted to the data of the visible plottables, and then given margins.
    /// </summary>
    /// <param name="plottables">The plottables whose visible data sets the axis ranges.</param>
    public void AutoScaleAll(IEnumerable<IPlottable> plottables)
    {
        List<IPlottable> plotItems = new(plottables);

        List<IXAxis> horizontalAxes = [];
        HashSet<IXAxis> seenHorizontalAxes = [];
        List<IYAxis> verticalAxes = [];
        HashSet<IYAxis> seenVerticalAxes = [];

        foreach (var plottable in plotItems)
        {
            var horizontalAxis = plottable.Axes.XAxis;
            if (seenHorizontalAxes.Add(horizontalAxis))
            {
                horizontalAxes.Add(horizontalAxis);
            }

            var verticalAxis = plottable.Axes.YAxis;
            if (seenVerticalAxes.Add(verticalAxis))
            {
                verticalAxes.Add(verticalAxis);
            }
        }

        ResetAxes(horizontalAxes);
        ResetAxes(verticalAxes);
        ExpandRanges(plotItems);

        foreach (var horizontalAxis in horizontalAxes)
        {
            ApplyHorizontalMargins(horizontalAxis);
        }

        foreach (var verticalAxis in verticalAxes)
        {
            ApplyVerticalMargins(verticalAxis);
        }
    }

    /// <summary>
    /// Calculates limits that fit the data on a pair of axes, with margins added. The axes are not changed.
    /// A direction with no valid data uses -10 to 10. A direction with a single value is widened so that it has a span.
    /// </summary>
    /// <param name="plot">The plot that holds the data.</param>
    /// <param name="xAxis">The horizontal axis. Only plottables on both axes are measured.</param>
    /// <param name="yAxis">The vertical axis. Only plottables on both axes are measured.</param>
    /// <returns>The limits with margins. They are reversed in each direction that is set to inverted.</returns>
    /// <exception cref="InvalidOperationException">The calculated limits are not valid or do not enclose an area.</exception>
    [SuppressMessage("RoslynCommonAnalyzers", "SST1305", Justification = "These parameter names are part of the existing public API.")]
    public AxisLimits GetAxisLimits(Plot plot, IXAxis xAxis, IYAxis yAxis)
    {
        var dataLimits = plot.Axes.GetDataLimits(xAxis, yAxis);
        var limits = CreateExpandedLimits(in dataLimits);
        AxisLimits newLimits = new(
            left: limits.Left - (limits.HorizontalSpan * LeftFraction),
            right: limits.Right + (limits.HorizontalSpan * RightFraction),
            bottom: limits.Bottom - (limits.VerticalSpan * BottomFraction),
            top: limits.Top + (limits.VerticalSpan * TopFraction));

        if (!newLimits.IsReal || !newLimits.HasArea)
        {
            throw new InvalidOperationException("limits returned by the autoscaler must always be in a good state");
        }

        if (InvertedX)
        {
            newLimits = newLimits.InvertedHorizontally();
        }

        if (InvertedY)
        {
            newLimits = newLimits.InvertedVertically();
        }

        return newLimits;
    }

    /// <summary>Makes room around a range that holds only one value.</summary>
    /// <param name="range">The range.</param>
    /// <returns>The padded range, or the same range when it already has a size.</returns>
    internal static CoordinateRange PadSingleValue(in CoordinateRange range) =>
        AreEqual(range.Min, range.Max) ? new(PadDown(range.Min), PadUp(range.Max)) : range;

    /// <summary>Creates finite limits and expands any range that contains only one value.</summary>
    /// <param name="dataLimits">The original data limits.</param>
    /// <returns>Finite limits with non-zero spans.</returns>
    private static ExpandingAxisLimits CreateExpandedLimits(in AxisLimits dataLimits)
    {
        ExpandingAxisLimits limits = new(dataLimits);

        if (!limits.IsRealX)
        {
            limits.SetX(DefaultMinimum, DefaultMaximum);
        }

        if (!limits.IsRealY)
        {
            limits.SetY(DefaultMinimum, DefaultMaximum);
        }

        if (AreEqual(limits.Left, limits.Right))
        {
            limits.SetX(PadDown(limits.Left), PadUp(limits.Right));
        }

        if (AreEqual(limits.Bottom, limits.Top))
        {
            limits.SetY(PadDown(limits.Bottom), PadUp(limits.Top));
        }

        return limits;
    }

    /// <summary>Makes a limit below a single value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The padded value, or the closest smaller number when the value is too large for the padding to change it.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double PadDown(double value) => Math.Min(value - SingleValuePadding, NumericConversion.DecrementLargeDouble(value));

    /// <summary>Makes a limit above a single value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The padded value, or the closest larger number when the value is too large for the padding to change it.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double PadUp(double value) => Math.Max(value + SingleValuePadding, NumericConversion.IncrementLargeDouble(value));

    /// <summary>Compares finite values for exact equality without applying a range tolerance.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns><see langword="true"/> when the values are equal.</returns>
    private static bool AreEqual(double left, double right) => left.CompareTo(right) is 0;

    /// <summary>Resets each axis to its default range.</summary>
    /// <typeparam name="TAxis">The axis type.</typeparam>
    /// <param name="axes">The axes to reset.</param>
    private static void ResetAxes<TAxis>(List<TAxis> axes)
        where TAxis : IAxis
    {
        foreach (var axis in axes)
        {
            axis.Range.Reset();
        }
    }

    /// <summary>Expands axis ranges to include each visible plottable.</summary>
    /// <param name="plotItems">The plottables to include.</param>
    private static void ExpandRanges(List<IPlottable> plotItems)
    {
        foreach (var plottable in plotItems)
        {
            if (!plottable.IsVisible)
            {
                continue;
            }

            var limits = plottable.GetAxisLimits();
            plottable.Axes.XAxis.Range.Expand(limits.XRange);
            plottable.Axes.YAxis.Range.Expand(limits.YRange);
        }
    }

    /// <summary>Applies horizontal margins and inversion to an axis range.</summary>
    /// <param name="horizontalAxis">The axis to update.</param>
    private void ApplyHorizontalMargins(IXAxis horizontalAxis)
    {
        var left = horizontalAxis.Range.Min - (horizontalAxis.Range.Span * LeftFraction);
        var right = horizontalAxis.Range.Max + (horizontalAxis.Range.Span * RightFraction);
        if (!NumericConversion.IsReal(left) || !NumericConversion.IsReal(right))
        {
            return;
        }

        if (AreEqual(left, right))
        {
            left = PadDown(left);
            right = PadUp(right);
        }

        if (InvertedX)
        {
            horizontalAxis.Range.Set(right, left);
        }
        else
        {
            horizontalAxis.Range.Set(left, right);
        }
    }

    /// <summary>Applies vertical margins and inversion to an axis range.</summary>
    /// <param name="verticalAxis">The axis to update.</param>
    private void ApplyVerticalMargins(IYAxis verticalAxis)
    {
        var bottom = verticalAxis.Range.Min - (verticalAxis.Range.Span * BottomFraction);
        var top = verticalAxis.Range.Max + (verticalAxis.Range.Span * TopFraction);
        if (!NumericConversion.IsReal(bottom) || !NumericConversion.IsReal(top))
        {
            return;
        }

        if (AreEqual(bottom, top))
        {
            bottom = PadDown(bottom);
            top = PadUp(top);
        }

        if (InvertedY)
        {
            verticalAxis.Range.Set(top, bottom);
        }
        else
        {
            verticalAxis.Range.Set(bottom, top);
        }
    }
}
