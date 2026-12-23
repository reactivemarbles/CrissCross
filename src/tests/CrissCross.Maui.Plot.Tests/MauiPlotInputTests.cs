// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using Microsoft.Maui.Controls;
using SkiaSharp;
using SkiaSharp.Views.Maui;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks how a plot takes touch, mouse and gesture input, and what its menu does.</summary>
[NotInParallel]
public sealed class MauiPlotInputTests
{
    /// <summary>The width and height of the plot.</summary>
    private const int Size = 300;

    /// <summary>The middle of the plot.</summary>
    private const int Middle = 150;

    /// <summary>How far a drag moves.</summary>
    private const int Distance = 60;

    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>The name of a saved picture.</summary>
    private const string PictureName = "chart.png";

    /// <summary>Checks a mouse drag moves the plot by the same distance as the pointer, and later events are asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseDrag_MovesThePlot()
    {
        var (moved, areHandled) = await PlotTestApp.Run(static () =>
        {
            using var plot = CreatePlot();
            var before = plot.Plot.GetPixel(Coordinates.Origin);
            bool[] handled =
            [
                Send(plot, SKTouchAction.Pressed, SKMouseButton.Left, Middle),
                Send(plot, SKTouchAction.Moved, SKMouseButton.Left, Middle + Distance),
                Send(plot, SKTouchAction.Released, SKMouseButton.Left, Middle + Distance),
            ];
            _ = Send(plot, SKTouchAction.Moved, SKMouseButton.Unknown, Middle);
            Draw(plot);
            return (plot.Plot.GetPixel(Coordinates.Origin).X - before.X, Array.TrueForAll(handled, static isHandled => isHandled));
        });

        await Assert.That(Math.Abs(moved - Distance)).IsLessThan(Tolerance);
        await Assert.That(areHandled).IsTrue();
    }

    /// <summary>Checks a cancelled drag lets go of the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CancelledDrag_LetsGo()
    {
        var isStill = await PlotTestApp.Run(static () =>
        {
            using var plot = CreatePlot();
            _ = Send(plot, SKTouchAction.Pressed, SKMouseButton.Left, Middle);
            _ = Send(plot, SKTouchAction.Cancelled, SKMouseButton.Unknown, Middle);
            var before = plot.Plot.Axes.GetLimits();
            _ = Send(plot, SKTouchAction.Moved, SKMouseButton.Unknown, Middle + Distance);
            return plot.Plot.Axes.GetLimits() == before;
        });

        await Assert.That(isStill).IsTrue();
    }

    /// <summary>Checks the other buttons and the wheel zoom the plot or put it back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherButtons_ZoomAndReset()
    {
        var spans = await PlotTestApp.Run(static () =>
        {
            using var plot = CreatePlot();
            var start = plot.Plot.Axes.GetLimits().HorizontalSpan;
            SendWheel(plot, 1);
            var zoomedIn = plot.Plot.Axes.GetLimits().HorizontalSpan;
            SendWheel(plot, -1);
            SendWheel(plot, -1);
            var zoomedOut = plot.Plot.Axes.GetLimits().HorizontalSpan;
            _ = Send(plot, SKTouchAction.Pressed, SKMouseButton.Right, Middle);
            _ = Send(plot, SKTouchAction.Moved, SKMouseButton.Right, Middle + Distance);
            _ = Send(plot, SKTouchAction.Released, SKMouseButton.Right, Middle + Distance);
            var dragged = plot.Plot.Axes.GetLimits().HorizontalSpan;
            _ = Send(plot, SKTouchAction.Pressed, SKMouseButton.Middle, Middle);
            _ = Send(plot, SKTouchAction.Released, SKMouseButton.Middle, Middle);
            _ = Send(plot, SKTouchAction.Pressed, SKMouseButton.Unknown, Middle);
            _ = Send(plot, SKTouchAction.Released, SKMouseButton.Unknown, Middle);
            _ = Send(plot, SKTouchAction.Entered, SKMouseButton.Unknown, Middle);
            return (start, zoomedIn, zoomedOut, dragged, Reset: plot.Plot.Axes.GetLimits().HorizontalSpan);
        });

        await Assert.That(spans.zoomedIn).IsLessThan(spans.start);
        await Assert.That(spans.zoomedOut).IsGreaterThan(spans.start);
        await Assert.That(spans.dragged).IsLessThan(spans.zoomedOut);
        await Assert.That(Math.Abs(spans.Reset - spans.start)).IsLessThan(Tolerance);
    }

    /// <summary>Checks a pan gesture moves the plot by its own distance, and one that ends at once does not move it.</summary>
    /// <param name="hasMoved">Whether the gesture moves.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task PanGesture_MovesByItsDistance(bool hasMoved)
    {
        var moved = await PlotTestApp.Run(() =>
        {
            using var plot = CreatePlot();
            Pan(plot, GestureStatus.Started, 0);
            Pan(plot, GestureStatus.Running, Distance);
            Pan(plot, GestureStatus.Completed, 0);
            Draw(plot);
            var before = plot.Plot.GetPixel(Coordinates.Origin);
            Pan(plot, GestureStatus.Started, 0);
            if (hasMoved)
            {
                Pan(plot, GestureStatus.Running, Distance);
            }

            Pan(plot, GestureStatus.Canceled, 0);
            Pan(plot, (GestureStatus)(-1), 0);
            Draw(plot);
            var after = plot.Plot.GetPixel(Coordinates.Origin);
            return (X: after.X - before.X, Y: after.Y - before.Y);
        });

        await Assert.That(Math.Abs(moved.X - (hasMoved ? Distance : 0))).IsLessThan(Tolerance);
        await Assert.That(Math.Abs(moved.Y)).IsLessThan(Tolerance);
    }

    /// <summary>Checks a pinch zooms around its own center, and only while input is on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PinchGesture_ZoomsAroundItsCenter()
    {
        const double Half = 0.5;
        const double Scale = 2;
        var observed = await PlotTestApp.Run(static () =>
        {
            using var plot = CreatePlot();
            Pixel center = new(Middle, Middle);
            var pinch = new PinchGestureUpdatedEventArgs(GestureStatus.Running, Scale, new(Half, Half));
            var before = plot.Plot.GetCoordinates(center);
            var span = plot.Plot.Axes.GetLimits().HorizontalSpan;
            plot.UserInputProcessor.ProcessPinchUpdated(plot, new(GestureStatus.Started), Size, Size);
            plot.UserInputProcessor.Disable();
            plot.UserInputProcessor.ProcessPinchUpdated(plot, pinch, Size, Size);
            var isStill = Math.Abs(plot.Plot.Axes.GetLimits().HorizontalSpan - span) < Tolerance;
            plot.UserInputProcessor.Enable();
            plot.UserInputProcessor.ProcessPinchUpdated(plot, pinch, Size, Size);
            Draw(plot);
            var after = plot.Plot.GetCoordinates(center);
            return (isStill, Moved: Math.Abs(after.X - before.X) + Math.Abs(after.Y - before.Y), Ratio: span / plot.Plot.Axes.GetLimits().HorizontalSpan);
        });

        await Assert.That(observed.isStill).IsTrue();
        await Assert.That(observed.Moved).IsLessThan(Tolerance);
        await Assert.That(Math.Abs(observed.Ratio - Scale)).IsLessThan(Tolerance);
    }

    /// <summary>Checks the menu can be changed, and each item runs its action with the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Menu_RunsTheChosenAction()
    {
        var observed = await PlotTestApp.Run(static () =>
        {
            using var plot = CreatePlot();
            var menu = (MauiPlotMenu)plot.Menu!;
            var defaults = menu.ContextMenuItems.Count;
            List<object?> received = [];
            menu.Clear();
            plot.ShowContextMenu(new(Middle, Middle));
            var isEmptyMenuShown = FlyoutBase.GetContextFlyout(plot) is not null;
            menu.AddSeparator();
            menu.Add("Export", received.Add);
            plot.ShowContextMenu(new(Middle, Middle));
            var flyout = (MenuFlyout)FlyoutBase.GetContextFlyout(plot);
            ((IMenuItemController)flyout[1]).Activate();
            menu.Reset();
            return (
                defaults,
                isEmptyMenuShown,
                HasSeparator: flyout[0] is MenuFlyoutSeparator,
                flyout[1].Text,
                GotPlot: ReferenceEquals(received[0], plot.Plot),
                AfterReset: menu.ContextMenuItems.Count);
        });

        await Assert.That(observed.isEmptyMenuShown).IsFalse();
        await Assert.That(observed.HasSeparator).IsTrue();
        await Assert.That(observed.Text).IsEqualTo("Export");
        await Assert.That(observed.GotPlot).IsTrue();
        await Assert.That(observed.AfterReset).IsEqualTo(observed.defaults);
    }

    /// <summary>Checks the zoom items change the view, autoscale puts it back, and saving needs a window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultItems_ChangeTheView()
    {
        var spans = await PlotTestApp.Run(static () =>
        {
            using var plot = CreatePlot();
            var menu = (MauiPlotMenu)plot.Menu!;
            double Run(Action<CrissCross.Plot.Plot> action)
            {
                action(plot.Plot);
                return plot.Plot.Axes.GetLimits().HorizontalSpan;
            }

            return (Start: Run(menu.SaveImageDialog), In: Run(menu.ZoomIn), Out: Run(menu.ZoomOut), Reset: Run(menu.Autoscale));
        });

        await Assert.That(spans.In).IsLessThan(spans.Start);
        await Assert.That(spans.Out).IsGreaterThan(spans.In);
        await Assert.That(Math.Abs(spans.Reset - spans.Start)).IsLessThan(Tolerance);
    }

    /// <summary>Checks a typed name keeps its dots, and gets the chosen extension once.</summary>
    /// <param name="typed">The name the user typed.</param>
    /// <param name="expected">The file name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, "Default.png")]
    [Arguments(" ", "Default.png")]
    [Arguments("folder/", "Default.png")]
    [Arguments("folder/chart", PictureName)]
    [Arguments("chart.PNG", PictureName)]
    [Arguments("chart.jpg", PictureName)]
    [Arguments("Results 1.5", "Results 1.5.png")]
    public async Task FileName_KeepsWhatWasTyped(string? typed, string expected) =>
        await Assert.That(MauiPlotMenu.GetFileName(typed, "Default", ".png")).IsEqualTo(expected);

    /// <summary>Checks a picture is saved at the size of the plot, and a failure gives a message.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveImage_ReportsWhatHappened()
    {
        var root = Directory.CreateTempSubdirectory("maui-plot-");
        try
        {
            var folder = Path.Combine(root.FullName, "Pictures");
            var (saved, failed, unknown) = await PlotTestApp.Run(() =>
            {
                using var plot = CreatePlot();
                var first = MauiPlotMenu.SaveImage(plot.Plot, folder, PictureName);
                var second = MauiPlotMenu.SaveImage(plot.Plot, Path.Combine(folder, PictureName), PictureName);
                return (first, second, MauiPlotMenu.SaveImage(plot.Plot, folder, "chart.unknown"));
            });

            var path = Path.Combine(folder, PictureName);
            using var picture = SKBitmap.Decode(path);
            await Assert.That(saved).IsEqualTo(("Success", $"Image saved to {path}"));
            await Assert.That((picture.Width, picture.Height)).IsEqualTo((Size, Size));
            await Assert.That(failed.Title).IsEqualTo("Error");
            await Assert.That(unknown.Title).IsEqualTo("Error");
        }
        finally
        {
            root.Delete(true);
        }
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

    /// <summary>Sends a pan gesture.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="status">The state of the gesture.</param>
    /// <param name="total">The distance since it started.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Pan(MauiPlot plot, GestureStatus status, double total) =>
        plot.UserInputProcessor.ProcessPanUpdated(plot, new(status, 0, total, 0));

    /// <summary>Sends a touch or mouse event.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="action">What happened.</param>
    /// <param name="button">The mouse button.</param>
    /// <param name="x">The horizontal position.</param>
    /// <returns>Whether the plot asks for the events that follow.</returns>
    private static bool Send(MauiPlot plot, SKTouchAction action, SKMouseButton button, float x)
    {
        var e = new SKTouchEventArgs(0, action, button, SKTouchDeviceType.Mouse, new(x, Middle), action is not SKTouchAction.Released);
        plot.UserInputProcessor.ProcessTouch(e);
        return e.Handled;
    }

    /// <summary>Turns the mouse wheel.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="delta">The direction.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SendWheel(MauiPlot plot, int delta) =>
        plot.UserInputProcessor.ProcessTouch(new(0, SKTouchAction.WheelChanged, SKMouseButton.Unknown, SKTouchDeviceType.Mouse, new(Middle, Middle), false, delta));
}
