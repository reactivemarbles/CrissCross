// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.MultiplotLayouts;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a figure with several plots can change on one thread while another draws it.</summary>
public sealed class MultiplotTests
{
    /// <summary>The size of a picture in pixels.</summary>
    private const int ImageSize = 60;

    /// <summary>The share of the size that reaches the middle.</summary>
    private const float Half = 0.5F;

    /// <summary>The number of pictures drawn while the figure changes.</summary>
    private const int DrawingCount = 150;

    /// <summary>The number of plots that stay in the figure.</summary>
    private const int PlotCount = 3;

    /// <summary>Checks plots can be added, removed and found by position during drawing.</summary>
    /// <param name="layoutName">The name of the layout that arranges the plots.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(nameof(Rows))]
    [Arguments(nameof(DraggableRows))]
    [Arguments(nameof(CustomGrid))]
    public async Task Plots_CanChangeDuringDrawing(string layoutName)
    {
        CustomGrid grid = new();
        IMultiplotLayout layout = layoutName switch
        {
            nameof(DraggableRows) => new DraggableRows(),
            nameof(CustomGrid) => grid,
            _ => new Rows(),
        };
        Multiplot figure = new() { Layout = layout };
        figure.AddPlots(PlotCount);
        Pixel middle = new(ImageSize * Half, ImageSize * Half);

        await DrawWhile(figure, () =>
        {
            using Plot extra = new();
            figure.AddPlot(extra);
            grid.Set(extra, new(0, 0, 1, 1));
            figure.SharedAxes.ShareX(figure.GetPlots());
            _ = figure.GetPlotAtPixel(middle);
            figure.RemovePlot(extra);
        });

        await Assert.That(figure.Subplots.Count).IsEqualTo(PlotCount);
    }

    /// <summary>Checks a divider can be dragged during drawing, and the rows still fill the figure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Divider_CanMoveDuringDrawing()
    {
        DraggableRows layout = new() { MinimumHeight = 1 };
        Multiplot figure = new() { Layout = layout };
        figure.AddPlots(PlotCount);
        PixelRect area = new(0, ImageSize, ImageSize, 0);
        _ = layout.GetSubplotRectangles(figure.Subplots, area);
        var position = 0;

        await DrawWhile(figure, () =>
        {
            position = (position + 1) % ImageSize;
            layout.SetDivider(0, position);
            _ = layout.GetDivider(position);
        });

        var rows = layout.GetSubplotRectangles(figure.Subplots, area);
        await Assert.That(rows[0].Top).IsEqualTo(area.Top);
        await Assert.That(rows[^1].Bottom).IsEqualTo(area.Bottom);
    }

    /// <summary>Checks no plot is lost when several threads add plots together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Plots_AddedByManyThreads_AreAllKept()
    {
        const int Added = 200;
        SubplotCollection plots = new();
        _ = Parallel.For(0, Added, _ => plots.Add(new()));

        await Assert.That(plots.Count).IsEqualTo(Added);
    }

    /// <summary>Draws pictures on another thread, and repeats an edit until the last one is done.</summary>
    /// <param name="figure">The figure to draw.</param>
    /// <param name="edit">The edit to repeat.</param>
    /// <returns>A task that fails when a drawing or an edit fails.</returns>
    private static async Task DrawWhile(Multiplot figure, Action edit)
    {
        var drawing = Task.Run(() =>
        {
            for (var i = 0; i < DrawingCount; i++)
            {
                using var image = figure.Render(ImageSize, ImageSize);
            }
        });

        do
        {
            edit();
        }
        while (!drawing.IsCompleted);

        await drawing;
    }
}
