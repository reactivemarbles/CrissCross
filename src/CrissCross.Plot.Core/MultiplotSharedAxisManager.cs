// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Synchronizes horizontal or vertical axis limits across multiple plots.</summary>
[System.Diagnostics.DebuggerDisplay("MultiplotSharedAxisManager: {_plotsWithSharedX}")]
public class MultiplotSharedAxisManager : IMultiplotPreRenderAction
{
    // TODO: improve support for plots with non-standard axis limits
    /// <summary>The plots whose horizontal limits are synchronized. A change replaces the array, because drawing can be reading it.</summary>
    private volatile Plot[] _plotsWithSharedX = [];

    /// <summary>The plots whose vertical limits are synchronized. A change replaces the array, because drawing can be reading it.</summary>
    private volatile Plot[] _plotsWithSharedY = [];

    /// <summary>Links horizontal axis limits across the given plots.</summary>
    /// <param name="plots">The plots to synchronize horizontally.</param>
    public void ShareX(IEnumerable<Plot> plots)
    {
        Plot[] linked = [.. plots];
        _plotsWithSharedX = linked;

        // reset remembered axis limits to force realignment on the next render
        foreach (var plot in linked)
        {
            plot.RenderManager.ForgetLastRender();
        }
    }

    /// <summary>Links vertical axis limits across the given plots.</summary>
    /// <param name="plots">The plots to synchronize vertically.</param>
    public void ShareY(IEnumerable<Plot> plots)
    {
        Plot[] linked = [.. plots];
        _plotsWithSharedY = linked;

        // reset remembered axis limits to force realignment on the next render
        foreach (var plot in linked)
        {
            plot.RenderManager.ForgetLastRender();
        }
    }

    /// <summary>Updates the linked plots to match the first plot with changed limits.</summary>
    public void UpdateSharedPlotAxisLimits()
    {
        var parentPlotX = GetFirstPlotWithChangedLimitsX();
        if (parentPlotX is not null)
        {
            var parentLimits = parentPlotX.Axes.GetLimits();
            foreach (var plot in _plotsWithSharedX)
            {
                plot.Axes.SetLimitsX(parentLimits);
            }
        }

        var parentPlotY = GetFirstPlotWithChangedLimitsY();
        if (parentPlotY is null)
        {
            return;
        }

        var verticalLimits = parentPlotY.Axes.GetLimits();
        foreach (var plot in _plotsWithSharedY)
        {
            plot.Axes.SetLimitsY(verticalLimits);
        }
    }

    /// <summary>Synchronizes linked limits before rendering.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Invoke() => UpdateSharedPlotAxisLimits();

    /// <summary>Finds the first plot whose horizontal limits changed.</summary>
    /// <returns>The plot with changed limits, or <see langword="null"/> when none changed.</returns>
    private Plot? GetFirstPlotWithChangedLimitsX()
    {
        foreach (var plot in _plotsWithSharedX)
        {
            var oldRange = plot.Axes.GetLimits().HorizontalRange;
            var newRange = plot.LastRender.AxisLimits.HorizontalRange;
            if (oldRange != newRange)
            {
                return plot;
            }
        }

        return null;
    }

    /// <summary>Finds the first plot whose vertical limits changed.</summary>
    /// <returns>The plot with changed limits, or <see langword="null"/> when none changed.</returns>
    private Plot? GetFirstPlotWithChangedLimitsY()
    {
        foreach (var plot in _plotsWithSharedY)
        {
            var oldRange = plot.Axes.GetLimits().VerticalRange;
            if (oldRange != plot.LastRender.AxisLimits.VerticalRange)
            {
                return plot;
            }
        }

        return null;
    }
}
