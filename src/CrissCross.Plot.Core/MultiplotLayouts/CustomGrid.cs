// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.MultiplotLayouts;

/// <summary>Arranges plots in explicitly assigned grid cells.</summary>
[System.Diagnostics.DebuggerDisplay("CustomGrid: {_plotCells}")]
public class CustomGrid : IMultiplotLayout
{
    /// <summary>Guards the cells, which can be assigned while another thread draws.</summary>
    private readonly Lock _gate = new();

    /// <summary>The grid cell assigned to each plot.</summary>
    private readonly Dictionary<Plot, GridCell> _plotCells = [];

    /// <summary>Gets the subplot rectangles using their assigned grid cells.</summary>
    /// <param name="subplots">The subplots to arrange.</param>
    /// <param name="figureRect">The rectangle available to the multiplot.</param>
    /// <returns>The subplot rectangles.</returns>
    public PixelRect[] GetSubplotRectangles(SubplotCollection subplots, PixelRect figureRect)
    {
        var plots = subplots.GetPlots();
        var rectangles = new PixelRect[plots.Length];
        lock (_gate)
        {
            for (int i = 0; i < plots.Length; i++)
            {
                rectangles[i] = _plotCells.TryGetValue(plots[i], out GridCell? cell) ? cell.GetRect(figureRect) : PixelRect.NaN;
            }
        }

        return rectangles;
    }

    /// <summary>Assigns a plot to a grid cell.</summary>
    /// <param name="plot">The plot to arrange.</param>
    /// <param name="gridCell">The cell assigned to the plot.</param>
    public void Set(Plot plot, GridCell gridCell)
    {
        lock (_gate)
        {
            _plotCells[plot] = gridCell;
        }
    }
}
