// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>
/// Logic that manages a collection of subplots with logic that can perform
/// custom actions when subplots are added or removed.
/// </summary>
/// <remarks>Plots can be added and removed while another thread draws. A drawing keeps the plots it started with.</remarks>
[System.Diagnostics.DebuggerDisplay("SubplotCollection: {Count}")]
public class SubplotCollection
{
    /// <summary>Makes sure two edits at the same time are both kept.</summary>
    private readonly Lock _gate = new();

    /// <summary>The plots managed by this collection. An edit replaces the list, so readers need no lock.</summary>
    private volatile List<Plot> _plots;

    /// <summary>Initializes a new instance of the <see cref="SubplotCollection"/> class with no plots.</summary>
    public SubplotCollection()
        : this([])
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SubplotCollection"/> class.</summary>
    /// <param name="plots">The plots to hold. The list must not change afterwards.</param>
    private SubplotCollection(List<Plot> plots) => _plots = plots;

    /// <summary>Gets or sets the action invoked after a plot is added.</summary>
    public Action<List<Plot>> PlotAddedAction { get; set; } = CopyStyleOntoLastPlot;

    /// <summary>Gets the number of plots in the collection.</summary>
    public int Count => _plots.Count;

    /// <summary>Copies the figure and data background colors from the first plot onto the last plot.</summary>
    /// <param name="plots">The plots whose styles are copied.</param>
    public static void CopyStyleOntoLastPlot(List<Plot> plots)
    {
        plots[plots.Count - 1].FigureBackground.Color = plots[0].FigureBackground.Color;
        plots[plots.Count - 1].DataBackground.Color = plots[0].DataBackground.Color;
    }

    /// <summary>Adds a plot to the collection and invokes the configured callback.</summary>
    /// <param name="plot">The plot to add.</param>
    public void Add(Plot plot)
    {
        List<Plot> plots;
        lock (_gate)
        {
            plots = [.. _plots, plot];
            plot.PlotControl = plots[0].PlotControl;
            _plots = plots;
        }

        PlotAddedAction.Invoke(plots);
    }

    /// <summary>Removes the specified plot from the collection.</summary>
    /// <param name="plot">The plot to remove.</param>
    public void Remove(Plot plot)
    {
        lock (_gate)
        {
            List<Plot> plots = [.. _plots];
            if (plots.Remove(plot))
            {
                _plots = plots;
            }
        }
    }

    /// <summary>Removes the plot at the specified index.</summary>
    /// <param name="index">The zero-based index of the plot to remove.</param>
    public void RemoveAt(int index)
    {
        lock (_gate)
        {
            List<Plot> plots = [.. _plots];
            plots.RemoveAt(index);
            _plots = plots;
        }
    }

    /// <summary>Gets the plot at the specified index.</summary>
    /// <param name="index">The zero-based index of the plot to retrieve.</param>
    /// <returns>The plot at the specified index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Plot GetPlot(int index) => _plots[index];

    /// <summary>Gets a copy of the plots in the collection.</summary>
    /// <returns>An array containing the plots.</returns>
    public Plot[] GetPlots() => [.. _plots];

    /// <summary>Gets a collection that keeps the current plots when this one changes, so one drawing sees one set of plots.</summary>
    /// <returns>The current plots.</returns>
    internal SubplotCollection Freeze() => new(_plots);
}
