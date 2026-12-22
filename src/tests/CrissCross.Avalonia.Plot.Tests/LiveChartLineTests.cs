// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.Plot;
#else
using CrissCross.Avalonia.Plot;
#endif
using CrissCross.Plot;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Checks how the lines of a live chart take new data, and how a chart is cleared.</summary>
[NotInParallel]
public sealed class LiveChartLineTests
{
    /// <summary>The name of a line.</summary>
    private const string LineName = "Speed";

    /// <summary>The color of a line.</summary>
    private const string LineColor = "#FF0000";

    /// <summary>The number of points kept by a line with a limit.</summary>
    private const int Limit = 2;

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [10, 20, 30];

    /// <summary>Checks a signal puts late points in order, and keeps the first of two points at one position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Signal_SortsPointsAndSkipsRepeats()
    {
        var points = await PlotTestApp.Run(static () =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>();
            using var pointer = new Signal<Coordinates>();
            using var line = new SignalUI(new(), data, pointer, LineColor, new SignalUIOptions { Ticks = false });
            data.OnNext((LineName, [Ys[^1], Ys[0], Ys[1]], [Xs[^1], Xs[0], Xs[0]], 0));
            data.OnNext((LineName, [Ys[1]], [Xs[^1]], 0));
            return line.PlotLine!.Data.Coordinates.ToArray();
        });

        await Assert.That(points.SequenceEqual([new Coordinates(Xs[0], Ys[0]), new Coordinates(Xs[^1], Ys[^1])])).IsTrue();
    }

    /// <summary>Checks a signal with a limit keeps its newest points, and an emptied signal takes old positions again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Signal_KeepsTheNewestPoints()
    {
        var (kept, afterClear) = await PlotTestApp.Run(static () =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>();
            using var pointer = new Signal<Coordinates>();
            var options = new SignalUIOptions { Ticks = false, FixedPoints = Observable.Return(true), NumberPointsPlotted = Observable.Return(Limit) };
            using var line = new SignalUI(new(), data, pointer, LineColor, options);
            data.OnNext((LineName, Ys, Xs, 0));
            var first = line.PlotLine!.Data.Coordinates.ToArray();
            line.ClearData();
            data.OnNext((LineName, Ys, Xs, 0));
            return (first, line.PlotLine.Data.Coordinates.Count);
        });

        await Assert.That(kept.SequenceEqual([new Coordinates(Xs[1], Ys[1]), new Coordinates(Xs[^1], Ys[^1])])).IsTrue();
        await Assert.That(afterClear).IsEqualTo(Limit);
    }

    /// <summary>Checks the pointer marks the nearest point, and does nothing while there are no points.</summary>
    /// <param name="pointerX">The horizontal position of the pointer.</param>
    /// <param name="nearest">The index of the nearest point.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-5, 0)]
    [Arguments(2.2, 1)]
    [Arguments(99, 2)]
    public async Task Pointer_MarksTheNearestPoint(double pointerX, int nearest)
    {
        var observed = await PlotTestApp.Run(() =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>();
            using var pointer = new Signal<Coordinates>();
            using var line = new SignalUI(new(), data, pointer, LineColor, new SignalUIOptions { Ticks = false });
            pointer.OnNext(new(pointerX, 0));
            var before = line.ChartSettings.Marker!.Position;
            data.OnNext((LineName, Ys, Xs, 0));
            pointer.OnNext(new(pointerX, 0));
            return (before, line.ChartSettings.Marker.Position, Cross: line.ChartSettings.Crosshair!.Position, Text: line.ChartSettings.MarkerText!.LabelText);
        });

        Coordinates expected = new(Xs[nearest], Ys[nearest]);
        await Assert.That(observed.before).IsNotEqualTo(expected);
        await Assert.That(observed.Position).IsEqualTo(expected);
        await Assert.That(observed.Cross).IsEqualTo(expected);
        await Assert.That(observed.Text).IsEqualTo($"{Ys[nearest]:0.##}\n{Xs[nearest]:0.##}");
    }

    /// <summary>Checks a data logger takes only its name from data that has positions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Logger_TakesOnlyTheNameFromDataWithPositions()
    {
        var (count, name) = await PlotTestApp.Run(static () =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>();
            using var line = new DataLoggerUI(new(), data, LineColor);
            data.OnNext((LineName, Xs, Ys, 0));
            return (line.PlotLine!.Data.Coordinates.Count, line.ChartSettings.ItemName);
        });

        await Assert.That(name).IsEqualTo(LineName);
        await Assert.That(count).IsEqualTo(0);
    }

    /// <summary>Checks a paused data logger drops new values, and takes values again once it is resumed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PausedLogger_DropsNewValues()
    {
        var (paused, resumed) = await PlotTestApp.Run(static () =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, int Axis, int NPoints)>();
            using var line = new DataLoggerUI(new(), data, LineColor);
            data.OnNext((LineName, [Ys[0]], 0, Ys.Length));
            line.ChartSettings.IsPaused = true;
            data.OnNext((LineName, [Ys[1]], 0, Ys.Length));
            var before = Array.ConvertAll(line.PlotLine!.Data.Coordinates.ToArray(), static point => point.Y);
            line.ChartSettings.IsPaused = false;
            data.OnNext((LineName, [Ys[^1]], 0, Ys.Length));
            return (before, Array.ConvertAll(line.PlotLine.Data.Coordinates.ToArray(), static point => point.Y));
        });

        await Assert.That(paused.SequenceEqual([Ys[0]])).IsTrue();
        await Assert.That(resumed.SequenceEqual([Ys[0], Ys[^1]])).IsTrue();
    }

    /// <summary>Checks a paused scatter line keeps its points and axis limits, and takes points again once it is resumed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PausedScatter_KeepsItsPointsAndLimits()
    {
        var observed = await PlotTestApp.Run(static () =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>();
            using var line = new ScatterUI(new(), data, LineColor);
            data.OnNext((LineName, [Xs[0]], [Ys[0]], 0));
            var limits = line.Plot.Plot.Axes.GetLimits();
            line.ChartSettings.IsPaused = true;
            data.OnNext((LineName, Xs, Ys, 0));
            var paused = line.PlotLine!.Data.GetScatterPoints().Count;
            var isSameView = line.Plot.Plot.Axes.GetLimits().Equals(limits);
            line.ChartSettings.IsPaused = false;
            data.OnNext((LineName, Xs, Ys, 0));
            return (paused, isSameView, Resumed: line.PlotLine.Data.GetScatterPoints().Count);
        });

        await Assert.That(observed.paused).IsEqualTo(1);
        await Assert.That(observed.isSameView).IsTrue();
        await Assert.That(observed.Resumed).IsEqualTo(Xs.Length);
    }

    /// <summary>Checks a data logger keeps its newest values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Logger_KeepsTheNewestValues()
    {
        var values = await PlotTestApp.Run(static () =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, int Axis, int NPoints)>();
            using var line = new DataLoggerUI(new(), data, LineColor);
            data.OnNext((LineName, Ys, 0, Limit));
            data.OnNext((LineName, [Ys[0]], 0, Limit));
            data.OnNext((LineName, Ys, 0, 0));
            return Array.ConvertAll(line.PlotLine!.Data.Coordinates.ToArray(), static point => point.Y);
        });

        await Assert.That(values.SequenceEqual([Ys[^1], Ys[0]])).IsTrue();
    }

    /// <summary>Checks axis lines are drawn once on the chart's axes, and clearing removes them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisLines_AreDrawnOnceAndCleared()
    {
        var (drawn, isOnAxes, cleared, left) = await PlotTestApp.Run(static () =>
        {
            var chart = new LiveChart();
            using var model = chart.ViewModel!;
            var plot = model.AvaPlot1vm!;
            var item = new AxisLinesUI(plot, 1, LinePattern.Dashed);
            var line = item.AxisLine!;
            model.AxisLinesUI.Add(item);
            model.InitializeAxisLines();
            var count = plot.Plot.PlottableList.FindAll(plottable => ReferenceEquals(plottable, line)).Count;
            var usesAxes = ReferenceEquals(line.Axes.XAxis, model.XAxis1) && ReferenceEquals(line.Axes.YAxis, model.YAxisList[0]);
            model.ClearAxisLines();
            return (count, usesAxes, !plot.Plot.PlottableList.Contains(line), model.AxisLinesUI.Count);
        });

        await Assert.That(drawn).IsEqualTo(1);
        await Assert.That(isOnAxes).IsTrue();
        await Assert.That(cleared).IsTrue();
        await Assert.That(left).IsEqualTo(0);
    }

    /// <summary>Checks clearing a chart removes its lines, menu and labels, and a manual range is shown on every vertical axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clear_EmptiesTheChart()
    {
        const double ManualMaximum = 100;
        var observed = await PlotTestApp.Run(static () =>
        {
            var chart = new LiveChart();
            using var model = chart.ViewModel!;
            var plot = model.AvaPlot1vm!.Plot;
            chart.ScatterWithPoints = (LineName, Xs, Ys, 0);
            model.LabelCollection.Add((plot.Add.Marker(1, 1), plot.Add.Text("Note", 1, 1)));
            model.ManualScaleY();
            var isManual = model.YAxisList.TrueForAll(static axis => axis.Min <= 0 && axis.Max >= ManualMaximum);
            model.ClearContent();
            return (isManual, plot.PlottableList.Count, Lines: model.PlotLinesCollectionUI.Count, Menu: model.ControlMenu.Count, Labels: model.LabelCollection.Count);
        });

        await Assert.That(observed.isManual).IsTrue();
        await Assert.That(observed.Count + observed.Lines + observed.Menu + observed.Labels).IsEqualTo(0);
    }
}
