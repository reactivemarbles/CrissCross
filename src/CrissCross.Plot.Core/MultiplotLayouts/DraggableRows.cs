// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.MultiplotLayouts;

/// <summary>Arranges plots in vertically stacked rows with draggable dividers.</summary>
[System.Diagnostics.DebuggerDisplay("DraggableRows: {ExpandingPlotIndex}")]
public class DraggableRows() : IMultiplotLayout
{
    /// <summary>The part of two rows that each gets when they share their space.</summary>
    private const float EqualShare = 0.5F;

    /// <summary>Guards the heights, which dragging changes while another thread draws.</summary>
    private readonly Lock _gate = new();

    /// <summary>Stores the height of each plot, except where the expanding plot overrides it.</summary>
    private readonly List<float> _plotHeights = [];

    /// <summary>Where the figure starts, in pixels from the top of the canvas.</summary>
    private float _figureTop;

    /// <summary>Gets or sets the plot resized automatically to occupy the remaining space.</summary>
    public int ExpandingPlotIndex { get; set; }

    /// <summary>Gets or sets the minimum height permitted for a plot.</summary>
    public float MinimumHeight { get; set; } = 100;

    /// <summary>Gets or sets the distance in pixels for resizing when near a divider.</summary>
    public float SnapDistance { get; set; } = 5;

    /// <summary>Sets the initial height for each plot.</summary>
    /// <param name="heights">The initial plot heights, in order.</param>
    public void SetHeights(IEnumerable<float> heights)
    {
        lock (_gate)
        {
            _plotHeights.Clear();
            _plotHeights.AddRange(heights);
        }
    }

    /// <summary>Resizes the plots to place a divider at the specified vertical pixel.</summary>
    /// <param name="index">The index of the divider to move.</param>
    /// <param name="yPixel">The requested vertical pixel position.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST1305", Justification = "The parameter name is retained for existing named-argument callers.")]
    public void SetDivider(int index, float yPixel)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(index);
        lock (_gate)
        {
            ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThanOrEqual(index, _plotHeights.Count - 1);

            var top = _figureTop;
            for (int i = 0; i < index; i++)
            {
                top += _plotHeights[i];
            }

            // Two rows that are too short for the minimum height share their space equally.
            var combinedHeight = _plotHeights[index] + _plotHeights[index + 1];
            var minimumHeight = Math.Min(MinimumHeight, combinedHeight * EqualShare);
            var heightAbove = NumericConversion.Clamp(yPixel - top, minimumHeight, combinedHeight - minimumHeight);
            _plotHeights[index] = heightAbove;
            _plotHeights[index + 1] = combinedHeight - heightAbove;
        }
    }

    /// <summary>Returns the index of a divider near the specified vertical pixel.</summary>
    /// <param name="yPixel">The vertical pixel to compare with the dividers.</param>
    /// <returns>The nearby divider index, or <see langword="null"/> when none is close.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST1305", Justification = "The parameter name is retained for existing named-argument callers.")]
    public int? GetDivider(float yPixel)
    {
        float[] dividerPositions;
        lock (_gate)
        {
            if (_plotHeights.Count < 2)
            {
                return null;
            }

            dividerPositions = GetDividerPositions();
        }

        for (int i = 0; i < dividerPositions.Length; i++)
        {
            var distance = Math.Abs(dividerPositions[i] - yPixel);
            if (distance < SnapDistance)
            {
                return i;
            }
        }

        return null;
    }

    /// <summary>Gets the subplot rectangles for the current figure size.</summary>
    /// <param name="subplots">The subplots to arrange.</param>
    /// <param name="figureRect">The available figure rectangle.</param>
    /// <returns>The rectangle for each subplot.</returns>
    public PixelRect[] GetSubplotRectangles(SubplotCollection subplots, PixelRect figureRect)
    {
        if (subplots.Count == 0)
        {
            return [];
        }

        float[] dividers;
        lock (_gate)
        {
            _figureTop = figureRect.Top;
            if (_plotHeights.Count != subplots.Count)
            {
                ResetLayout(figureRect, subplots.Count);
            }

            ResizeExpandingPlot(figureRect.Height);
            dividers = GetDividerPositions();
        }

        var rectangles = new PixelRect[subplots.Count];
        for (int i = 0; i < subplots.Count; i++)
        {
            rectangles[i] = new(
                left: figureRect.Left,
                right: figureRect.Right,
                bottom: (i == subplots.Count - 1) ? figureRect.Bottom : Math.Min(dividers[i], figureRect.Bottom),
                top: (i == 0) ? figureRect.Top : Math.Min(dividers[i - 1], figureRect.Bottom));
        }

        return rectangles;
    }

    /// <summary>Gets the pixel positions of the dividers.</summary>
    /// <returns>The divider positions in plot order.</returns>
    private float[] GetDividerPositions()
    {
        var positions = new float[_plotHeights.Count - 1];
        var position = _figureTop;
        for (int i = 0; i < positions.Length; i++)
        {
            position += _plotHeights[i];
            positions[i] = position;
        }

        return positions;
    }

    /// <summary>Resizes the expanding plot to fill the remaining vertical space.</summary>
    /// <param name="totalHeight">The total vertical space available.</param>
    private void ResizeExpandingPlot(float totalHeight)
    {
        var expandingIndex = NumericConversion.Clamp(ExpandingPlotIndex, 0, _plotHeights.Count - 1);
        _plotHeights[expandingIndex] = 0;
        float heightOfOtherPlots = 0;
        foreach (var height in _plotHeights)
        {
            heightOfOtherPlots += height;
        }

        _plotHeights[expandingIndex] = Math.Max(0, totalHeight - heightOfOtherPlots);
    }

    /// <summary>Initializes equal heights for the requested number of plots.</summary>
    /// <param name="figureRect">The figure rectangle used to determine total height.</param>
    /// <param name="plotCount">The number of plots to initialize.</param>
    private void ResetLayout(PixelRect figureRect, int plotCount)
    {
        _plotHeights.Clear();
        for (int i = 0; i < plotCount; i++)
        {
            _plotHeights.Add(figureRect.Height / plotCount);
        }
    }
}
