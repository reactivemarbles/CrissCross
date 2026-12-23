// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui;
using Microsoft.Maui.Controls;
using SkiaSharp;
using SkiaSharp.Views.Maui;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks the MAUI plot control owns its plot, and passes touch gestures to it.</summary>
[NotInParallel]
public sealed class MauiPlotTests
{
    /// <summary>The width and height of the plot.</summary>
    private const int Size = 300;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 0.01;

    /// <summary>Checks touch gestures move and zoom the plot, a double tap shows all data, and they are only added once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Gestures_MoveZoomAndReset()
    {
        const int GestureCount = 3;
        const double Distance = 60;
        const double Scale = 2;
        const double Half = 0.5;
        var observed = await PlotTestApp.Run(static () =>
        {
            using var plot = CreatePlot();
            _ = ((IView)plot).Arrange(new(0, 0, Size, Size));
            plot.AddGestureRecognizers();
            plot.AddGestureRecognizers();
            var pinch = (IPinchGestureController)plot.GestureRecognizers[0];
            var pan = (IPanGestureController)plot.GestureRecognizers[1];
            var tap = (TapGestureRecognizer)plot.GestureRecognizers[^1];
            var start = plot.Plot.Axes.GetLimits();
            pan.SendPanStarted(plot, 1);
            pan.SendPan(plot, Distance, 0, 1);
            pan.SendPanCompleted(plot, 1);
            var moved = plot.Plot.Axes.GetLimits();
            pinch.SendPinchStarted(plot, new(Half, Half));
            pinch.SendPinch(plot, Scale, new(Half, Half));
            var zoomed = plot.Plot.Axes.GetLimits();
            tap.Command!.Execute(null);
            Draw(plot);
            var reset = plot.Plot.Axes.GetLimits();
            return (
                plot.GestureRecognizers.Count,
                HasMoved: moved.Left < start.Left && Math.Abs(moved.HorizontalSpan - start.HorizontalSpan) < Tolerance,
                Ratio: moved.HorizontalSpan / zoomed.HorizontalSpan,
                Difference: Math.Abs(reset.Left - start.Left) + Math.Abs(reset.Right - start.Right));
        });

        await Assert.That(observed.Count).IsEqualTo(GestureCount);
        await Assert.That(observed.HasMoved).IsTrue();
        await Assert.That(Math.Abs(observed.Ratio - Scale)).IsLessThan(Tolerance);
        await Assert.That(observed.Difference).IsLessThan(Tolerance);
    }

    /// <summary>Checks a new plot replaces and closes the old one, and the same plot is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reset_ReplacesThePlot()
    {
        var observed = await PlotTestApp.Run(static () =>
        {
            using var control = CreatePlot();
            var first = control.Plot;
            control.Reset(first);
            var isKept = ReferenceEquals(control.Plot, first) && first.PlottableList.Count == 1;
            control.Reset();
            return (isKept, IsNew: !ReferenceEquals(control.Plot, first), IsOwned: ReferenceEquals(control.Plot.PlotControl, control), control.Plot.PlottableList.Count);
        });

        await Assert.That(observed).IsEqualTo((true, true, true, 0));
    }

    /// <summary>Checks a closed control does not take a new plot, and can be closed again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClosedControl_TakesNoPlot() =>
        await Assert.That(static async () => await PlotTestApp.Run(static () =>
        {
            var control = CreatePlot();
            control.Dispose();
            control.Dispose();
            control.Reset();
            return true;
        })).Throws<ObjectDisposedException>();

    /// <summary>Checks a menu that was turned off stays off, and the cursor and graphics context do nothing here.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisabledMenu_StaysOff()
    {
        var observed = await PlotTestApp.Run(static () =>
        {
            using var control = CreatePlot();
            control.Menu = null;
            control.ShowContextMenu(new(1, 1));
            control.SetCursor(CrissCross.Plot.Cursor.Hand);
            return (HasMenu: control.Menu is not null, HasFlyout: FlyoutBase.GetContextFlyout(control) is not null, HasContext: control.GRContext is not null);
        });

        await Assert.That(observed).IsEqualTo((false, false, false));
    }

    /// <summary>Checks the plot is drawn at the scale of the view that holds it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayScale_FollowsTheParent()
    {
        const double Scale = 1.5;
        var observed = await PlotTestApp.Run(static () =>
        {
            using var control = CreatePlot();
            var alone = control.DetectDisplayScale();
            var parent = new Grid { Scale = Scale };
            parent.Children.Add(control);
            return (alone, Inside: control.DetectDisplayScale(), control.Plot.ScaleFactor);
        });

        await Assert.That(observed).IsEqualTo((1F, (float)Scale, Scale));
    }

    /// <summary>Creates a plot with a line, and draws it once.</summary>
    /// <returns>The plot.</returns>
    private static MauiPlot CreatePlot()
    {
        var plot = new MauiPlot();
        _ = plot.Plot.Add.Line(0, 0, 1, 1);
        Draw(plot);
        return plot;
    }

    /// <summary>Draws a plot as its control does.</summary>
    /// <param name="plot">The plot.</param>
    private static void Draw(MauiPlot plot)
    {
        var info = new SKImageInfo(Size, Size);
        using var surface = SKSurface.Create(info);
        ((ISKCanvasView)plot).OnPaintSurface(new(surface, info));
    }
}
