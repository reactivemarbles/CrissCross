// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.MultiplotLayouts;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks figures with several plots share out their space, and keep track of their plots.</summary>
public sealed class MultiplotPropertyTests
{
    /// <summary>The largest number of plots in a layout.</summary>
    private const int MaximumPlots = 100;

    /// <summary>The number of plots in a small figure.</summary>
    private const int Pair = 2;

    /// <summary>The most rows or columns in a grid.</summary>
    private const int MaximumCells = 12;

    /// <summary>The largest position of a figure on its canvas.</summary>
    private const int MaximumOffset = 200;

    /// <summary>The smallest side of a figure.</summary>
    private const int MinimumSide = 50;

    /// <summary>The largest side of a figure.</summary>
    private const int MaximumSide = 1_000;

    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>Makes figures, some of which do not start at the corner of their canvas.</summary>
    private static readonly Gen<PixelRect> _figures =
        from left in Gen.Int[0, MaximumOffset]
        from top in Gen.Int[0, MaximumOffset]
        from width in Gen.Int[MinimumSide, MaximumSide]
        from height in Gen.Int[MinimumSide, MaximumSide]
        select new PixelRect(left, left + width, top + height, top);

    /// <summary>Checks rows and columns fill the figure from its start to its end, for any number of plots.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RowsAndColumns_FillTheFigure()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, MaximumPlots], _figures), static input =>
        {
            var (count, figure) = input;
            var plots = CreatePlots(count);
            var rows = new Rows().GetSubplotRectangles(plots, figure);
            var columns = new Columns().GetSubplotRectangles(plots, figure);
            return IsStacked(rows, figure) && IsSideBySide(columns, figure);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every cell of a grid is where its row and column say.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grids_PlaceCellsByRowAndColumn()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, MaximumCells], Gen.Int[1, MaximumCells], _figures), static input =>
        {
            var (rows, columns, figure) = input;
            var plots = CreatePlots((rows * columns) + 1);
            plots.RemoveAt(0);
            var custom = new CustomGrid();
            for (var i = 0; i < plots.Count; i++)
            {
                custom.Set(plots.GetPlot(i), new(i / columns, i % columns, rows, columns));
            }

            var cells = new Grid(rows, columns).GetSubplotRectangles(plots, figure);
            var customCells = custom.GetSubplotRectangles(plots, figure);
            var isPlaced = true;
            for (var i = 0; i < cells.Length; i++)
            {
                var (row, column) = Math.DivRem(i, columns);
                var expected = new PixelRect(
                    figure.Left + (figure.Width * column / columns),
                    figure.Left + (figure.Width * (column + 1) / columns),
                    figure.Top + (figure.Height * (row + 1) / rows),
                    figure.Top + (figure.Height * row / rows));
                isPlaced &= IsClose(cells[i], expected) && IsClose(customCells[i], expected);
            }

            return isPlaced && IsClose(new GridCell(0, 0, rows, columns, rows, columns).GetRect(figure), figure);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(new CustomGrid().GetSubplotRectangles(CreatePlots(1), new(0, 1, 1, 0))[0].HasArea).IsFalse();
    }

    /// <summary>Checks dragging a divider moves it, keeps both rows a usable height, and leaves the rest of the figure alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DraggingADivider_MovesOnlyItsRows()
    {
        const int MaximumRows = 6;
        var inputs = Gen.Select(Gen.Int[2, MaximumRows], _figures, Gen.Int[0, MaximumRows], Gen.Int[0, MaximumRows], Gen.Int[-MaximumSide, MaximumSide + MaximumOffset]);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (count, figure, dividerSeed, expandingSeed, target) = input;
            var plots = CreatePlots(count);
            var layout = new DraggableRows { ExpandingPlotIndex = expandingSeed % count };
            var before = layout.GetSubplotRectangles(plots, figure);
            var divider = dividerSeed % (count - 1);
            var found = layout.GetDivider(before[divider].Bottom);
            layout.SetDivider(divider, target);
            var after = layout.GetSubplotRectangles(plots, figure);
            var smallest = Math.Min(layout.MinimumHeight, before[divider].Height) - Tolerance;
            var isKept = true;
            for (var i = 0; i < count; i++)
            {
                isKept &= i == divider || i == divider + 1 ? after[i].Height >= smallest : IsClose(before[i], after[i]);
            }

            var (low, high) = (after[divider].Top + layout.MinimumHeight, after[divider + 1].Bottom - layout.MinimumHeight);
            var isReached = target < low || target > high || Math.Abs(after[divider].Bottom - target) < Tolerance;
            return found == divider && isKept && isReached && IsStacked(after, figure);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks rows still fit after the figure changes size or loses the plot that takes the spare space.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DraggableRows_FitAChangedFigure()
    {
        const int Last = 3;
        var checks = PropertyCheck.Holds(Gen.Select(_figures, _figures), static input =>
        {
            var (first, second) = input;
            var plots = CreatePlots(Last + 1);
            var layout = new DraggableRows { ExpandingPlotIndex = Last };
            _ = layout.GetSubplotRectangles(plots, first);
            var resized = layout.GetSubplotRectangles(plots, second);
            plots.RemoveAt(Last);
            var fewer = layout.GetSubplotRectangles(plots, second);
            return IsStacked(resized, second) && IsStacked(fewer, second);
        });
        var rows = new DraggableRows();

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(rows.GetSubplotRectangles(new(), new(0, 1, 1, 0))).IsEmpty();
        await Assert.That(rows.GetDivider(0)).IsNull();
        rows.SetHeights([MinimumSide, MinimumSide]);
        await Assert.That(rows.GetDivider(0)).IsNull();
        await Assert.That(rows.GetDivider(MinimumSide)).IsEqualTo(0);
        await Assert.That(() => rows.SetDivider(1, 0)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks the plot under the cursor is the one drawn there, and that a removed plot is not found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPlotAtPixel_FindsTheDrawnPlot()
    {
        const int Side = 100;
        const int Quarter = Side / 4;
        const int Bottom = Side - Quarter;
        const float Middle = Side / 2F;
        var multiplot = new Multiplot();
        multiplot.AddPlots(Pair);
        var (upper, lower) = (multiplot.GetPlot(0), multiplot.GetPlot(1));
        lower.FigureBackground.Color = Colors.Red;
        using (var image = multiplot.Render(Side, Side))
        {
            await Assert.That(image.GetArrayRGB()[Side - 1, 0]).IsEqualTo(Colors.Red);
        }

        await Assert.That(multiplot.GetPlotAtPixel(new(Quarter, Quarter))).IsSameReferenceAs(upper);
        await Assert.That(multiplot.GetPlotAtPixel(new(Quarter, Bottom))).IsSameReferenceAs(lower);
        await Assert.That(multiplot.LastRender.GetLastRenderRectangle(lower)?.Top).IsEqualTo(Middle);
        await Assert.That(multiplot.GetPlotAtPixel(new(MaximumOffset, 0))).IsNull();

        multiplot.RemovePlot(lower);
        await Assert.That(multiplot.GetPlotAtPixel(new(Quarter, Bottom))).IsNull();
        multiplot.Subplots.Remove(upper);
        var replacement = multiplot.AddPlot();
        using var again = multiplot.Render(Side, Side);
        await Assert.That(multiplot.GetPlotAtPixel(new(Quarter, Quarter))).IsSameReferenceAs(replacement);
        await Assert.That(multiplot.LastRender.GetLastRenderRectangle(upper)).IsNull();

        multiplot.Reset(upper);
        await Assert.That(multiplot.GetPlots()).IsEquivalentTo([upper]);
        multiplot.AddPlots(Pair);
        multiplot.Reset();
        await Assert.That(multiplot.Count()).IsEqualTo(1);
    }

    /// <summary>Checks plots with shared axes follow the one that changed, along the shared direction only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SharedAxes_FollowTheChangedPlot()
    {
        const int MaximumValue = 50;
        var limits = Gen.Select(Gen.Int[-MaximumValue, MaximumValue], Gen.Int[1, MaximumValue], static (start, length) => new CoordinateRange(start, start + length));
        var checks = PropertyCheck.Holds(Gen.Select(limits, limits, Gen.Bool, Gen.Bool), static input =>
        {
            var (x, y, sharesX, changesSecond) = input;
            var multiplot = new Multiplot();
            multiplot.AddPlots(Pair);
            var plots = multiplot.GetPlots();
            foreach (var plot in plots)
            {
                plot.Axes.SetLimits(0, 1, 0, 1);
            }

            if (sharesX)
            {
                multiplot.SharedAxes.ShareX(plots);
            }
            else
            {
                multiplot.SharedAxes.ShareY(plots);
            }

            using var canvas = new SKNoDrawCanvas(MaximumOffset, MaximumOffset);
            var area = new PixelRect(0, MaximumOffset, MaximumOffset, 0);
            multiplot.Render(canvas, area);
            var (changed, other) = changesSecond ? (plots[1], plots[0]) : (plots[0], plots[1]);
            changed.Axes.SetLimits(new AxisLimits(x, y));
            multiplot.Render(canvas, area);
            var unchanged = new CoordinateRange(0, 1);
            return changed.Axes.GetLimits() == new AxisLimits(x, y) && other.Axes.GetLimits() == new AxisLimits(sharesX ? x : unchanged, sharesX ? unchanged : y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks collapsing hides only the axes between plots.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CollapseVertically_KeepsTheOuterAxes()
    {
        const int Count = 3;
        var multiplot = new Multiplot();
        multiplot.AddPlots(Count);
        multiplot.CollapseVertically();

        for (var i = 0; i < Count; i++)
        {
            var axes = multiplot.GetPlot(i).Axes;
            await Assert.That(axes.Top.MaximumSize > 0).IsEqualTo(i == 0);
            await Assert.That(axes.Bottom.MaximumSize > 0).IsEqualTo(i == Count - 1);
        }
    }

    /// <summary>Creates plots.</summary>
    /// <param name="count">The number of plots.</param>
    /// <returns>The plots.</returns>
    private static SubplotCollection CreatePlots(int count)
    {
        var plots = new SubplotCollection();
        for (var i = 0; i < count; i++)
        {
            plots.Add(new());
        }

        return plots;
    }

    /// <summary>Checks rows fill a figure from top to bottom.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="figure">The figure.</param>
    /// <returns>Whether they do.</returns>
    private static bool IsStacked(PixelRect[] rows, PixelRect figure)
    {
        var next = figure.Top;
        var isStacked = true;
        foreach (var row in rows)
        {
            isStacked &= IsClose(row, new(figure.Left, figure.Right, row.Bottom, next)) && row.Bottom >= row.Top;
            next = row.Bottom;
        }

        return isStacked && Math.Abs(next - figure.Bottom) < Tolerance;
    }

    /// <summary>Checks columns fill a figure from left to right.</summary>
    /// <param name="columns">The columns.</param>
    /// <param name="figure">The figure.</param>
    /// <returns>Whether they do.</returns>
    private static bool IsSideBySide(PixelRect[] columns, PixelRect figure)
    {
        var next = figure.Left;
        var isFilled = true;
        foreach (var column in columns)
        {
            isFilled &= IsClose(column, new(next, column.Right, figure.Bottom, figure.Top)) && column.Right > column.Left;
            next = column.Right;
        }

        return isFilled && Math.Abs(next - figure.Right) < Tolerance;
    }

    /// <summary>Compares two rectangles, allowing for rounding.</summary>
    /// <param name="actual">The rectangle found.</param>
    /// <param name="expected">The rectangle wanted.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsClose(PixelRect actual, PixelRect expected) =>
        Math.Abs(actual.Left - expected.Left) < Tolerance
        && Math.Abs(actual.Right - expected.Right) < Tolerance
        && Math.Abs(actual.Bottom - expected.Bottom) < Tolerance
        && Math.Abs(actual.Top - expected.Top) < Tolerance;
}
