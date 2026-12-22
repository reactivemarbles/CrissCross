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

/// <summary>Checks the live chart draws the data from each kind of source.</summary>
[NotInParallel]
public sealed class LiveChartDataSourceTests
{
    /// <summary>The number of points kept by a streaming chart.</summary>
    private const int StreamedPoints = 8;

    /// <summary>The name of the line.</summary>
    private const string LineName = "Speed";

    /// <summary>The highest value in the data.</summary>
    private const double Highest = 7;

    /// <summary>The day before the first point of a chart with times.</summary>
    private static readonly DateTime FirstDay = new(2_026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [4, Highest, 5];

    /// <summary>Checks a chart shows one named line, on the axis that the data asks for, whichever way the data is given.</summary>
    /// <param name="type">The kind of source.</param>
    /// <param name="useProperty">Whether to set the chart's property, instead of calling its method.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Source_IsDrawn(
        [Matrix(
            UserPlotType.SignalEnumObsTicks,
            UserPlotType.DataLoggerEnumObsPoints,
            UserPlotType.SignalXYTimestamp,
            UserPlotType.SignalXYPoints,
            UserPlotType.SignalXYEnumPoints,
            UserPlotType.StreamerEnumObsPoints,
            UserPlotType.ScatterEnumObsPoints,
            UserPlotType.ScatterPoints)] UserPlotType type,
        [Matrix(true, false)] bool useProperty)
    {
        var observed = await PlotTestApp.Run(() =>
        {
            var chart = new LiveChart { NumberPointsPlotted = StreamedPoints, NSamples = 1, Frequency = 1 };
            using var model = chart.ViewModel!;
            model.NumberPointsPlotted = StreamedPoints;
            Assign(chart, type, useProperty);
            var line = model.PlotLinesCollectionUI[0];
            var plottable = GetPlottable(line);
            return (
                Lines: model.PlotLinesCollectionUI.Count,
                line.ChartSettings.ItemName,
                IsInPlot: model.AvaPlot1vm!.Plot.PlottableList.Contains(plottable),
                OnFirstAxis: ReferenceEquals(plottable.Axes.YAxis, model.YAxisList[0]),
                model.YAxisList[0].IsVisible,
                Limits: plottable.GetAxisLimits());
        });

        await Assert.That(observed.Lines).IsEqualTo(1);
        await Assert.That(observed.ItemName).IsEqualTo(LineName);
        await Assert.That(observed.IsInPlot).IsTrue();
        await Assert.That(observed.OnFirstAxis).IsTrue();
        await Assert.That(observed.IsVisible).IsTrue();
        await Assert.That(observed.Limits.Top).IsEqualTo(Highest);
    }

    /// <summary>Checks a time that cannot be shown loses only its own point.</summary>
    /// <param name="badTime">The time, in clock ticks.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(-1)]
    [Arguments(double.NaN)]
    [Arguments(double.MaxValue)]
    public async Task BadTime_LosesOnlyItsPoint(double badTime)
    {
        var points = await PlotTestApp.Run(() =>
        {
            var chart = new LiveChart();
            using var model = chart.ViewModel!;
            double[] times = [FirstDay.Ticks, badTime, FirstDay.AddDays(1).Ticks];
            chart.SignalObservablesWithTimeStamp = [Observable.Return(((string?)LineName, (IList<double>?)Ys, (IList<double>)times, 0))];
            return ((SignalUI)model.PlotLinesCollectionUI[0]).PlotLine!.Data.Coordinates.ToArray();
        });

        await Assert.That(Array.ConvertAll(points, static point => point.Y).SequenceEqual([Ys[0], Ys[^1]])).IsTrue();
    }

    /// <summary>Checks data of the wrong kind leaves the chart alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MismatchedSource_IsIgnored()
    {
        var lines = await PlotTestApp.Run(static () =>
        {
            var chart = new LiveChart();
            using var model = chart.ViewModel!;
            chart.AssignLiveChartData(LineName, UserPlotType.ScatterPoints);
            return model.PlotLinesCollectionUI.Count;
        });

        await Assert.That(lines).IsEqualTo(0);
    }

    /// <summary>Checks an axis number that the chart does not have is an error.</summary>
    /// <param name="axis">The axis number.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1)]
    [Arguments(int.MaxValue)]
    public async Task UnknownAxis_IsAnError(int axis) =>
        await Assert.That(async () => await PlotTestApp.Run(() =>
        {
            var chart = new LiveChart();
            using var model = chart.ViewModel!;
            model.InitializeLinesForSignalPoints((LineName, Ys, Xs, axis));
            return true;
        })).Throws<ArgumentOutOfRangeException>();

    /// <summary>Checks a chart stops adding lines at its limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtraLines_AreLeftOut()
    {
        const int Limit = 16;
        var lines = await PlotTestApp.Run(static () =>
        {
            var chart = new LiveChart();
            using var model = chart.ViewModel!;
            var data = new (string? Name, IList<double>? Y, IList<double> X, int Axis)[Limit + 1];
            Array.Fill(data, (LineName, Ys, Xs, 0));
            chart.SignalsWithPoints = data;
            return model.PlotLinesCollectionUI.Count;
        });

        await Assert.That(lines).IsEqualTo(Limit);
    }

    /// <summary>Checks an axis line is drawn with its own position, pattern and text, and follows a source of positions.</summary>
    /// <param name="orientation">The direction of the line.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Horizontal")]
    [Arguments("Vertical")]
    public async Task AxisLine_UsesItsSettings(string orientation)
    {
        var observed = await PlotTestApp.Run(() =>
        {
            var plot = new AvaPlot();
            using var positions = new Signal<(string? Name, double? Position)>();
            using var still = new AxisLinesUI(plot, Highest, LinePattern.Dashed, orientation, 0, "Red", "Limit");
            using var moving = new AxisLinesUI(plot, positions, LinePattern.Dotted, orientation);
            positions.OnNext(("Alarm", Highest));
            positions.OnNext((null, 0));
            positions.OnNext(("Ignored", null));
            return (
                still.AxisLine!.Position,
                still.AxisLine.LabelText,
                Pattern: still.AxisLine.LinePattern.Name,
                Moved: moving.AxisLine!.Position,
                MovingPattern: moving.AxisLine.LinePattern.Name,
                moving.ChartSettings.ItemName);
        });

        await Assert.That(observed.Position).IsEqualTo(Highest);
        await Assert.That(observed.LabelText).IsEqualTo("Limit");
        await Assert.That(observed.Pattern).IsEqualTo(LinePattern.Dashed.Name);
        await Assert.That(observed.Moved).IsEqualTo(Highest);
        await Assert.That(observed.MovingPattern).IsEqualTo(LinePattern.Dotted.Name);
        await Assert.That(observed.ItemName).IsEqualTo("Alarm");
    }

    /// <summary>Gives a chart its data.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="type">The kind of source.</param>
    /// <param name="useProperty">Whether to set the chart's property, instead of calling its method.</param>
    private static void Assign(LiveChart chart, UserPlotType type, bool useProperty)
    {
        (string? Name, IList<double>? Y, IList<double> X, int Axis) signal = (LineName, Ys, Xs, 0);
        (string? Name, IList<double> X, IList<double> Y, int Axis) points = (LineName, Xs, Ys, 0);
        IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>[] signals = [Observable.Return(signal)];

        // This chart takes its times as clock ticks.
        var days = Array.ConvertAll(Xs, static day => (double)FirstDay.AddDays(day).Ticks);
        IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>[] timed = [Observable.Return(signal with { X = days })];
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>[] scatters = [Observable.Return(((string?)LineName, (IList<double>?)Xs, (IList<double>)Ys, 0))];
        IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>[] loggers = [Observable.Return(((string?)LineName, (IList<double>?)Ys, 0, StreamedPoints))];
        (object Source, Action SetProperty) choice = type switch
        {
            UserPlotType.SignalEnumObsTicks => (new LiveChart.SignalEnumObsTicks(timed), () => chart.SignalObservablesWithTimeStamp = timed),
            UserPlotType.DataLoggerEnumObsPoints => (new LiveChart.DataLoggerEnumObsPoints(loggers), () => chart.DataLoggerObservablesWithPoints = loggers),
            UserPlotType.SignalXYTimestamp => (new LiveChart.SignalXYTimestamp(signal), () => chart.DataWithTimeStamp = signal),
            UserPlotType.SignalXYPoints => (new LiveChart.SignalXYPoints(signal), () => chart.SignalWithPoints = signal),
            UserPlotType.SignalXYEnumPoints => (new LiveChart.SignalXYEnumPoints([signal]), () => chart.SignalsWithPoints = [signal]),
            UserPlotType.StreamerEnumObsPoints => (new LiveChart.StreamerEnumObsPoints(signals), () => chart.SignalObservablesWithPoints = signals),
            UserPlotType.ScatterEnumObsPoints => (new LiveChart.ScatterEnumObsPoints(scatters), () => chart.ScatterObservablesWithTimeStamp = scatters),
            _ => (new LiveChart.ScatterPoints(points), (Action)(() => chart.ScatterWithPoints = points)),
        };
        if (useProperty)
        {
            choice.SetProperty();
            return;
        }

        chart.AssignLiveChartData(choice.Source, type);
    }

    /// <summary>Gets what a line draws.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The plotted item.</returns>
    private static IPlottable GetPlottable(IPlottableUI line) =>
        line switch
        {
            SignalUI signal => signal.PlotLine!,
            ScatterUI scatter => scatter.PlotLine!,
            DataLoggerUI logger => logger.PlotLine!,
            SignalXY_UI signal => signal.PlotLine!,
            _ => ((StreamerUI)line).PlotLine!,
        };
}
