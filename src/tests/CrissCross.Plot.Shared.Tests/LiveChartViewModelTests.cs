// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the state behind a live chart: its pointer values, axes, labels and menu.</summary>
[NotInParallel]
public sealed class LiveChartViewModelTests
{
    /// <summary>The width and height of a drawn chart.</summary>
    private const int Size = 300;

    /// <summary>The middle of a drawn chart.</summary>
    private const int Middle = 150;

    /// <summary>The top of the first vertical axis. The hidden left axis keeps its own range.</summary>
    private const double Top = 5_000;

    /// <summary>The name of a line.</summary>
    private const string LineName = "Speed";

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [10, 20, 30];

    /// <summary>Checks a crosshair is labeled with the position on the chart's own axes, with or without dates.</summary>
    /// <param name="isDateTime">Whether the horizontal axis shows dates.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Crosshair_ShowsThePositionOnTheChartsAxes(bool isDateTime)
    {
        var (label, height) = await PlotTestApp.Run(() =>
        {
            using var host = new ChartHost();
            var model = host.Model;
            var plot = model.Control.Plot;
            model.IsXAxisDateTime = isDateTime;
            model.AddCrosshair();
            plot.Axes.ContinuouslyAutoscale = false;
            plot.Axes.SetLimitsY(0, Top, model.YAxisList[0]);
            _ = plot.GetImage(Size, Size);
            Pixel pointer = new(Middle, Middle);
            model.SendPointerPosition(pointer);
            var text = model.CrosshairCollection[0].ChartSettings.MarkerText!.LabelText;
            return (text, plot.GetCoordinates(pointer, model.XAxis1, model.YAxisList[0]).Y);
        });

        await Assert.That(label.Split('\n')[0]).IsEqualTo($"{height:0.##}");
    }

    /// <summary>Checks one listener that fails does not stop the pointer values, and neither does a chart without vertical axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerValues_SurviveAFailingListener()
    {
        var received = await PlotTestApp.Run(static () =>
        {
            using var host = new ChartHost();
            var model = host.Model;
            var count = 0;
            using var listener = model.MouseCoordinatesObservable.Subscribe(_ =>
            {
                count++;
                throw new InvalidOperationException(LineName);
            });
            _ = model.Control.Plot.GetImage(Size, Size);
            model.SendPointerPosition(new(Middle, Middle));
            var first = count;
            using var next = model.MouseCoordinatesObservable.Subscribe(_ => count++);
            model.YAxesSetup(([], []));
            model.SendPointerPosition(new(Middle, Middle));
            return (first, HasMore: count > first);
        });

        await Assert.That(received).IsEqualTo((1, true));
    }

    /// <summary>Checks new vertical axes replace the old ones, and a name without a color is left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VerticalAxes_AreReplaced()
    {
        const string Color = "#010203";
        var observed = await PlotTestApp.Run(static () =>
        {
            using var host = new ChartHost();
            var model = host.Model;
            var axes = model.Control.Plot.Axes;
            var old = model.YAxisList[0];
            model.YAxesSetup(([LineName, "Extra"], [Color]));
            var axis = model.YAxisList[0];
            IAxis[] shown = [.. axes.GetAxes()];
            return (model.YAxisList.Count, axis.Label.Text, axis.Label.ForeColor, IsShown: Array.IndexOf(shown, axis) >= 0, IsOldShown: Array.IndexOf(shown, old) >= 0);
        });

        await Assert.That(observed.Count).IsEqualTo(1);
        await Assert.That(observed.Text).IsEqualTo(LineName);
        await Assert.That(observed.ForeColor).IsEqualTo(CrissCross.Plot.Color.FromHex(Color));
        await Assert.That((observed.IsShown, observed.IsOldShown)).IsEqualTo((true, false));
    }

    /// <summary>Checks scatter points from a feed are drawn, and a new menu replaces and closes the old one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScatterFeedAndMenu_AreShown()
    {
        var observed = await PlotTestApp.Run(static () =>
        {
            using var host = new ChartHost();
            var model = host.Model;
            model.InitializeLinesForScatterObservablesPoints([Observable.Return(((string?)LineName, (IList<double>?)Xs, (IList<double>)Ys, 1))]);
            var line = model.PlotLinesCollectionUI[0];
            var top = ((ScatterUI)line).PlotLine!.GetAxisLimits().Top;
            var isOnAxis = ReferenceEquals(((ScatterUI)line).PlotLine!.Axes.YAxis, model.YAxisList[1]);
            using var first = new ChartObjects(itemName: LineName, color: "Red");
            using var second = new ChartObjects(itemName: LineName, color: "Blue");
            model.InitializeControlMenu([first]);
            model.InitializeControlMenu([second]);
            model.InitializeControlMenu(null);
            return (top, isOnAxis, IsReplaced: model.ControlMenu.Count == 1 && ReferenceEquals(model.ControlMenu[0], second), first.IsDisposed);
        });

        await Assert.That(observed.top).IsEqualTo(Ys[^1]);
        await Assert.That(observed.isOnAxis).IsTrue();
        await Assert.That((observed.IsReplaced, observed.IsDisposed)).IsEqualTo((true, true));
    }

    /// <summary>Checks changes to the number of points reach every line, and the line panel's command hides the panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointSettings_ReachEveryLine()
    {
        var observed = await PlotTestApp.Run(static () =>
        {
            using var host = new ChartHost();
            var (chart, model) = (host.Chart, host.Model);
            chart.SignalsWithPoints = [(LineName, Ys, Xs, 0), (LineName, Ys, Xs, 1)];
            model.NumberPointsPlotted = Size;
            model.UseFixedNumberOfPoints = !model.UseFixedNumberOfPoints;
            var isShared = true;
            foreach (var line in model.PlotLinesCollectionUI)
            {
                isShared &= line.NumberPointsPlotted == Size && line.UseFixedNumberOfPoints == model.UseFixedNumberOfPoints;
            }

            model.RightPropertyVisibility = true;
            using var run = model.LinePropCommand.Execute().Subscribe();
            return (isShared, model.RightPropertyVisibility);
        });

        await Assert.That(observed).IsEqualTo((true, false));
    }
}
