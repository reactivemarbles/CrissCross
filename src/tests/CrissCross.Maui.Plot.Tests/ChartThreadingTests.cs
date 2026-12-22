// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif
using CrissCross.Plot;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks charts can be updated from other threads, and a paused line drops its data.</summary>
[NotInParallel]
public sealed class ChartThreadingTests
{
    /// <summary>The name of a line.</summary>
    private const string LineName = "Speed";

    /// <summary>The color of a line.</summary>
    private const string LineColor = "#FF0000";

    /// <summary>The most values that the logger keeps.</summary>
    private const int Capacity = 10;

    /// <summary>Checks a refresh from another thread is handed to the main thread, and one on the main thread is not queued.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_FromAnotherThread_IsDispatched()
    {
        var (direct, dispatched) = await PlotTestApp.Run(static () =>
        {
            using MauiPlot plot = new();
            PlotTestApp.Drain();
            plot.Refresh();
            var before = PlotTestApp.PendingCount;
            Thread other = new(plot.Refresh);
            other.Start();
            other.Join();
            return (before, PlotTestApp.PendingCount);
        });

        await Assert.That(direct).IsEqualTo(0);
        await Assert.That(dispatched).IsEqualTo(1);
    }

    /// <summary>Checks an axis line moves while its plot is locked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisLine_MovesUnderTheLock()
    {
        const double Position = 4;
        var (isLocked, position) = await PlotTestApp.Run(static () =>
        {
            using var positions = new Signal<(string? Name, double? Position)>();
            using MauiPlot plot = new();
            using var line = new AxisLinesUI(plot, positions, LinePattern.Solid);
            var locked = false;
            line.ChartSettings.PropertyChanged += (_, _) => locked = Monitor.IsEntered(plot.Plot.Sync);
            positions.OnNext((LineName, Position));
            return (locked, line.AxisLine!.Position);
        });

        await Assert.That(isLocked).IsTrue();
        await Assert.That(position).IsEqualTo(Position);
    }

    /// <summary>Checks a paused data logger drops new values, and takes values again once it is resumed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PausedLogger_DropsNewValues()
    {
        var values = await PlotTestApp.Run(static () =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, int Axis, int NPoints)>();
            using MauiPlot plot = new();
            using var line = new DataLoggerUI(plot, data, LineColor);
            data.OnNext((LineName, [1], 0, Capacity));
            line.ChartSettings.IsPaused = true;
            data.OnNext((LineName, [0], 0, Capacity));
            line.ChartSettings.IsPaused = false;
            data.OnNext((LineName, [1], 0, Capacity));
            return Array.ConvertAll(line.PlotLine!.Data.Coordinates.ToArray(), static point => point.Y);
        });

        await Assert.That(values.SequenceEqual([1D, 1D])).IsTrue();
    }
}
