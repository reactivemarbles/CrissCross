// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the ways to create the lines of a live chart, and the pointer values of a finished signal.</summary>
[NotInParallel]
public sealed class LiveChartLineOptionsTests
{
    /// <summary>The name of a line.</summary>
    private const string LineName = "Speed";

    /// <summary>The color of a line.</summary>
    private const string LineColor = "#FF0000";

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [10, 20, 30];

    /// <summary>Checks a signal scales by itself unless told not to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Signal_UsesItsScaleSettings()
    {
        var scales = await PlotTestApp.Run(static () =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>();
            using var pointer = new Signal<Coordinates>();
            SignalUI[] lines =
            [
                new(new(), data, pointer, LineColor),
                new(new(), data, pointer, LineColor, false),
                new(new(), data, pointer, LineColor, false, true),
                new(new(), data, pointer, LineColor, true, true, Observable.Return(true)),
            ];
            var settings = Array.ConvertAll(lines, static line => (line.AutoScale, line.ManualScale));
            Array.ForEach(lines, static line => line.Dispose());
            return settings;
        });

        await Assert.That(scales.SequenceEqual([(true, false), (false, false), (false, true), (true, true)])).IsTrue();
    }

    /// <summary>Checks a finished signal scales by itself unless told not to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FinishedSignal_UsesItsScaleSettings()
    {
        var scales = await PlotTestApp.Run(static () =>
        {
            (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data = (LineName, Ys, Xs, 0);
            SignalXY_UI[] lines = [new(new(), data, LineColor), new(new(), data, LineColor, false), new(new(), data, LineColor, false, true)];
            var settings = Array.ConvertAll(lines, static line => (line.AutoScale, line.ManualScale));
            Array.ForEach(lines, static line => line.Dispose());
            return settings;
        });

        await Assert.That(scales.SequenceEqual([(true, false), (false, false), (false, true)])).IsTrue();
    }

    /// <summary>Checks a crosshair without a pointer keeps its scale settings and starts at the origin.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Crosshair_UsesItsScaleSettings()
    {
        var crosshairs = await PlotTestApp.Run(static () =>
        {
            (string? Name, int Axis) data = (LineName, 0);
            Crosshair_UI[] lines =
            [
                new(new(), data, LineColor),
                new(new(), data, LineColor, true),
                new(new(), data, LineColor, false, false),
                new(new(), data, LineColor, false, false, true),
            ];
            var settings = Array.ConvertAll(lines, static line => (line.AutoScale, line.ManualScale, line.PlotLine!.X));
            Array.ForEach(lines, static line => line.Dispose());
            return settings;
        });

        await Assert.That(crosshairs.SequenceEqual([(true, false, 0), (true, false, 0), (false, false, 0), (false, true, 0)])).IsTrue();
    }

    /// <summary>Checks a streaming line takes its name and newest values, and drops values while it is paused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Streamer_KeepsTheNewestValues()
    {
        var observed = await PlotTestApp.Run(static () =>
        {
            using var data = new Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>();
            using var still = new StreamerUI(new(), data, 1, 1, Ys.Length, LineColor, false);
            using var line = new StreamerUI(new(), data, 1, 1, 1, LineColor);
            data.OnNext((LineName, Ys, Xs, 0));
            var newest = line.PlotLine!.Data.NewestPoint;
            line.ChartSettings.IsPaused = true;
            data.OnNext((LineName, Xs, Ys, 0));
            return (newest, Paused: line.PlotLine.Data.NewestPoint, line.ChartSettings.ItemName, line.AutoScale, still.AutoScale, Other: still.PlotLine!.Data.NewestPoint);
        });

        await Assert.That((observed.newest, observed.Paused, observed.Other)).IsEqualTo((Ys[^1], Ys[^1], Xs[^1]));
        await Assert.That(observed.ItemName).IsEqualTo(LineName);
        await Assert.That((observed.Item4, observed.Item5)).IsEqualTo((true, false));
    }

    /// <summary>Checks the pointer marks the nearest point of a finished signal, and does nothing when it has no points.</summary>
    /// <param name="pointerX">The horizontal position of the pointer.</param>
    /// <param name="nearest">The index of the nearest point.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-5, 0)]
    [Arguments(2.2, 1)]
    [Arguments(99, 2)]
    public async Task Pointer_MarksTheNearestPoint(double pointerX, int nearest)
    {
        const int Size = 300;
        var observed = await PlotTestApp.Run(() =>
        {
            using var pointer = new Signal<Coordinates>();
            using var empty = new SignalXY_UI(new(), (LineName, [], [], 0), LineColor, pointer);
            using var line = new SignalXY_UI(new(), (LineName, Ys, Xs, 0), LineColor, pointer);
            _ = line.Plot.Plot.GetImage(Size, Size);
            pointer.OnNext(new(pointerX, 0));
            var settings = line.ChartSettings!;
            return (settings.Marker!.Position, Cross: settings.Crosshair!.Position, Text: settings.MarkerText!.LabelText, Empty: empty.ChartSettings!.Marker!.Position);
        });

        Coordinates expected = new(Xs[nearest], Ys[nearest]);
        await Assert.That(observed.Position).IsEqualTo(expected);
        await Assert.That(observed.Cross).IsEqualTo(expected);
        await Assert.That(observed.Text).IsEqualTo($"{Ys[nearest]:0.##}\n{Xs[nearest]:0.##}");
        await Assert.That(observed.Empty).IsEqualTo(Coordinates.Origin);
    }
}
