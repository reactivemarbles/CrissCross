// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how each kind of chart series takes data, settings and styles from its source.</summary>
[NotInParallel]
public sealed class ReactivePlotSeriesTests
{
    /// <summary>The name of the series.</summary>
    private const string SeriesName = "Speed";

    /// <summary>The number of points that a limited series keeps.</summary>
    private const int Limit = 2;

    /// <summary>The number of points that the chart shows.</summary>
    private const int ChartLimit = 5;

    /// <summary>The line width of a styled series.</summary>
    private const float LineWidth = 4;

    /// <summary>The marker size of a styled series.</summary>
    private const float MarkerSize = 9;

    /// <summary>The color of a styled series.</summary>
    private const string StyleColor = "#00FF00";

    /// <summary>The first date.</summary>
    private static readonly DateTime Start = new(2026, 3, 4, 5, 6, 7, DateTimeKind.Local);

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [10, 20, 30];

    /// <summary>Checks every series with horizontal positions puts clock ticks at their dates.</summary>
    /// <param name="type">The kind of series.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PlotType.Signal)]
    [Arguments(PlotType.SignalXY)]
    [Arguments(PlotType.Scatter)]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.StepLine)]
    [Arguments(PlotType.Area)]
    [Arguments(PlotType.Bar)]
    [Arguments(PlotType.Stem)]
    [Arguments(PlotType.Points)]
    public async Task Ticks_AreDrawnAtTheirDates(PlotType type)
    {
        var range = await PlotTestApp.Run(() =>
        {
            using var host = new ChartHost();
            using var updates = new Signal<ReactivePlotUpdate>();
            using var connection = Bind(host.Model, updates, type);
            double[] ticks = [Start.Ticks, Start.AddDays(1).Ticks];
            updates.OnNext(CreateUpdate(type, ReactivePlotUpdateKind.Replace, ticks, Ys[..Limit]) with { XAxisKind = PlotXAxisKind.Ticks });
            return GetSeries(host.Model).GetAxisLimits().HorizontalRange;
        });

        // A bar is wider than its position, so half a day is allowed on each side.
        const double HalfDay = 0.5;
        var first = Start.ToOADate();
        await Assert.That(range.Min).IsBetween(first - HalfDay, first + HalfDay);
        await Assert.That(range.Max).IsBetween(first + HalfDay, first + 1 + HalfDay);
    }

    /// <summary>Checks a streamer keeps the values of an update that also sets or keeps its own point limit.</summary>
    /// <param name="kind">How the second update changes the data.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ReactivePlotUpdateKind.Append)]
    [Arguments(ReactivePlotUpdateKind.Replace)]
    public async Task Streamer_WithALimit_KeepsNewValues(ReactivePlotUpdateKind kind)
    {
        var (first, second) = await PlotTestApp.Run(() =>
        {
            using var host = new ChartHost();
            host.Model.NumberPointsPlotted = ChartLimit;
            using var updates = new Signal<ReactivePlotUpdate>();
            using var connection = Bind(host.Model, updates, PlotType.Streamer);
            updates.OnNext(CreateUpdate(PlotType.Streamer, ReactivePlotUpdateKind.Replace, Xs, Ys) with { MaxPoints = Limit });
            var streamer = (DataStreamer)GetSeries(host.Model);
            double[] before = [.. streamer.Data.Data];
            updates.OnNext(CreateUpdate(PlotType.Streamer, kind, Xs[..Limit], Ys[..Limit]) with { MaxPoints = Limit });
            double[] after = [.. streamer.Data.Data];
            return (before, after);
        });

        await Assert.That(first).IsEquivalentTo(Ys[1..]);
        await Assert.That(second).IsEquivalentTo(Ys[..Limit]);
    }

    /// <summary>Checks a streamer that is not full yet adds each value once, and keeps its sample period when its size changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Streamer_PartlyFull_AddsEachValueOnce()
    {
        const double Period = 0.25;
        var (values, period) = await PlotTestApp.Run(static () =>
        {
            using var host = new ChartHost();
            using var updates = new Signal<ReactivePlotUpdate>();
            using var connection = Bind(host.Model, updates, PlotType.Streamer);
            for (var i = 0; i < Xs.Length; i++)
            {
                updates.OnNext(CreateUpdate(PlotType.Streamer, ReactivePlotUpdateKind.Append, [Xs[i]], [Ys[i]]) with { MaxPoints = ChartLimit });
            }

            var streamer = (DataStreamer)GetSeries(host.Model);
            double[] received = [.. streamer.Data.Data];
            var settings = host.Model.SeriesSettings[0];
            settings.SamplePeriod = Period;
            settings.MaxPoints = Limit;
            return (received, streamer.Period);
        });

        await Assert.That(values).IsEquivalentTo([0, 0, .. Ys]);
        await Assert.That(period).IsEqualTo(Period);
    }

    /// <summary>Checks a style sets the color, line and markers of each kind of series, and can hide it.</summary>
    /// <param name="type">The kind of series.</param>
    /// <param name="mode">The parts that are drawn.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Style_ChangesTheSeries(
        [Matrix(PlotType.Signal, PlotType.SignalXY, PlotType.Scatter, PlotType.DataLogger, PlotType.Streamer, PlotType.Line, PlotType.Area, PlotType.Stem, PlotType.Points)] PlotType type,
        [Matrix(PlotLineMode.LineOnly, PlotLineMode.MarkersOnly, PlotLineMode.Hidden)] PlotLineMode mode)
    {
        var observed = await PlotTestApp.Run(() =>
        {
            using var host = new ChartHost();
            using var updates = new Signal<ReactivePlotUpdate>();
            using var connection = Bind(host.Model, updates, type);
            ReactivePlotSeriesStyle style = new() { Color = StyleColor, LineWidth = LineWidth, MarkerSize = MarkerSize, LineMode = mode };
            updates.OnNext(CreateUpdate(type, ReactivePlotUpdateKind.Replace, Xs, Ys) with { Style = style });
            var series = GetSeries(host.Model);
            return (series.IsVisible, ((IHasLine)series).LineWidth, ((IHasLine)series).LineColor, ((IHasMarker)series).MarkerSize);
        });

        await Assert.That(observed.IsVisible).IsEqualTo(mode != PlotLineMode.Hidden);
        await Assert.That(observed.LineWidth).IsEqualTo(mode == PlotLineMode.MarkersOnly ? 0 : LineWidth);
        await Assert.That(observed.MarkerSize).IsEqualTo(mode == PlotLineMode.LineOnly ? 0 : MarkerSize);
        await Assert.That(observed.LineColor).IsEqualTo(Color.FromHex(StyleColor));
    }

    /// <summary>Checks a bar series takes its color and visibility from its settings, which can change without new data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bars_FollowTheirSettings()
    {
        var (colors, isVisible) = await PlotTestApp.Run(static () =>
        {
            using var host = new ChartHost();
            using var updates = new Signal<ReactivePlotUpdate>();
            using var connection = Bind(host.Model, updates, PlotType.Bar);
            updates.OnNext(CreateUpdate(PlotType.Bar, ReactivePlotUpdateKind.Replace, Xs, Ys));
            var settings = host.Model.SeriesSettings[0];
            settings.Color = StyleColor;
            settings.IsVisible = false;
            var bars = (BarPlot)GetSeries(host.Model);
            return (bars.Bars.ConvertAll(static bar => bar.FillColor), bars.IsVisible);
        });

        await Assert.That(colors.Count).IsEqualTo(Xs.Length);
        await Assert.That(colors.TrueForAll(static color => color == Color.FromHex(StyleColor))).IsTrue();
        await Assert.That(isVisible).IsFalse();
    }

    /// <summary>Checks the point limits of the series and the chart both apply at once, and the chart's can be lifted again.</summary>
    /// <param name="type">The kind of series.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.Scatter)]
    [Arguments(PlotType.SignalXY)]
    public async Task PointLimits_ApplyWithoutNewData(PlotType type)
    {
        var counts = await PlotTestApp.Run(() =>
        {
            using var host = new ChartHost();
            using var updates = new Signal<ReactivePlotUpdate>();
            using var connection = Bind(host.Model, updates, type);
            host.Model.UseFixedNumberOfPoints = false;
            updates.OnNext(CreateUpdate(type, ReactivePlotUpdateKind.Replace, Xs, Ys));
            var all = CountPoints(GetSeries(host.Model));
            host.Model.NumberPointsPlotted = 1;
            host.Model.UseFixedNumberOfPoints = true;
            var limited = CountPoints(GetSeries(host.Model));
            host.Model.UseFixedNumberOfPoints = false;
            var lifted = CountPoints(GetSeries(host.Model));
            host.Model.SeriesSettings[0].MaxPoints = Limit;
            return (all, limited, lifted, Own: CountPoints(GetSeries(host.Model)));
        });

        await Assert.That(counts).IsEqualTo((Xs.Length, 1, Xs.Length, Limit));
    }

    /// <summary>Checks a series on its own control saves what the user changes there, and leaves nothing behind when it ends.</summary>
    /// <param name="type">The kind of series.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PlotType.Signal)]
    [Arguments(PlotType.SignalXY)]
    [Arguments(PlotType.Scatter)]
    [Arguments(PlotType.DataLogger)]
    [Arguments(PlotType.Streamer)]
    public async Task ControlChanges_AreSavedAndCleanedUp(PlotType type)
    {
        var observed = await PlotTestApp.Run(() =>
        {
            using var host = new ChartHost();
            var before = host.Model.Control.Plot.PlottableList.Count;
            using var updates = new Signal<ReactivePlotUpdate>();
            var connection = Bind(host.Model, updates, type);
            updates.OnNext(CreateUpdate(type, ReactivePlotUpdateKind.Replace, Xs, Ys));
            var control = host.Model.PlotLinesCollectionUI[0].ChartSettings;
            var settings = host.Model.SeriesSettings[0];
            control.IsCrossHairVisible = true;
            control.IsChecked = false;
            var saved = (settings.IsCrossHairVisible, settings.IsVisible);
            connection.Dispose();
            settings.LineWidth = LineWidth;
            var left = host.Model.Control.Plot.PlottableList.Count - before;
            return (saved, left, Lines: host.Model.PlotLinesCollectionUI.Count, Settings: host.Model.SeriesSettings.Count);
        });

        await Assert.That(observed.saved).IsEqualTo((true, false));
        await Assert.That((observed.left, observed.Lines, observed.Settings)).IsEqualTo((0, 0, 0));
    }

    /// <summary>Checks a signal keeps one line when its positions change from numbers to dates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Signal_ChangingToDates_KeepsOneLine()
    {
        var (lines, range) = await PlotTestApp.Run(static () =>
        {
            using var host = new ChartHost();
            using var updates = new Signal<ReactivePlotUpdate>();
            using var connection = Bind(host.Model, updates, PlotType.Signal);
            updates.OnNext(CreateUpdate(PlotType.Signal, ReactivePlotUpdateKind.Replace, Xs, Ys));
            updates.OnNext(CreateUpdate(PlotType.Signal, ReactivePlotUpdateKind.Replace, [Start.Ticks], [Ys[0]]) with { XAxisKind = PlotXAxisKind.Ticks });
            return (host.Model.PlotLinesCollectionUI.Count, GetSeries(host.Model).GetAxisLimits().HorizontalRange);
        });

        const double Second = 1D / 86_400;
        await Assert.That(lines).IsEqualTo(1);
        await Assert.That(range.Min).IsBetween(Start.ToOADate() - Second, Start.ToOADate() + Second);
    }

    /// <summary>Checks a series of a kind that does not exist is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownKind_IsRefused() =>
        await Assert.That(static async () => await PlotTestApp.Run(static () =>
        {
            using var host = new ChartHost();
            using var updates = new Signal<ReactivePlotUpdate>();
            using var connection = Bind(host.Model, updates, (PlotType)(-1));
            updates.OnNext(CreateUpdate((PlotType)(-1), ReactivePlotUpdateKind.Replace, Xs, Ys));
            return true;
        })).Throws<ArgumentOutOfRangeException>();

    /// <summary>Connects a series to a chart, and applies its updates at once.</summary>
    /// <param name="model">The chart.</param>
    /// <param name="updates">The updates.</param>
    /// <param name="type">The kind of series.</param>
    /// <returns>The connection.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IReactivePlotConnection Bind(LiveChartViewModel model, Signal<ReactivePlotUpdate> updates, PlotType type) =>
        new ReactivePlotBinder().Bind(model, [ReactivePlotSource.FromUpdates(new(SeriesName, 0), type, updates)], new() { UiScheduler = ImmediateScheduler.Instance });

    /// <summary>Creates an update with numbers as positions.</summary>
    /// <param name="type">The kind of series.</param>
    /// <param name="kind">How the update changes the data.</param>
    /// <param name="x">The horizontal positions.</param>
    /// <param name="y">The vertical positions.</param>
    /// <returns>The update.</returns>
    private static ReactivePlotUpdate CreateUpdate(PlotType type, ReactivePlotUpdateKind kind, double[] x, double[] y) =>
        new(new(SeriesName, 0), type, kind, x, y, PlotXAxisKind.Numeric, 0);

    /// <summary>Gets the item that draws the series.</summary>
    /// <param name="model">The chart.</param>
    /// <returns>The item.</returns>
    /// <exception cref="InvalidOperationException">The chart does not draw a series.</exception>
    private static IPlottable GetSeries(LiveChartViewModel model)
    {
        foreach (var item in model.Control.Plot.PlottableList)
        {
            if (item is Scatter or SignalXY or DataLogger or DataStreamer or BarPlot or LollipopPlot)
            {
                return item;
            }
        }

        throw new InvalidOperationException("The chart does not draw a series.");
    }

    /// <summary>Counts the points that a series draws.</summary>
    /// <param name="series">The series.</param>
    /// <returns>The number of points.</returns>
    private static int CountPoints(IPlottable series) =>
        series is SignalXY signal ? signal.Data.Count : ((Scatter)series).Data.GetScatterPoints().Count;
}
