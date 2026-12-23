// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using Microsoft.Maui.Controls;
using SkiaSharp;
using SkiaSharp.Views.Maui;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks the toolbar of a chart, and how its lines and labels follow the pointer.</summary>
[NotInParallel]
public sealed class LiveChartInteractionTests
{
    /// <summary>The width and height of the chart.</summary>
    private const int Size = 400;

    /// <summary>The highest value in view.</summary>
    private const double Top = 4;

    /// <summary>Where a line is dragged to.</summary>
    private const double Target = 3;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 0.001;

    /// <summary>Checks a line follows the pointer on the axes that it is drawn on, until the pointer lets go.</summary>
    /// <param name="isVertical">Whether the vertical line is dragged.</param>
    /// <param name="end">How the drag ends.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, SKTouchAction.Released)]
    [Arguments(true, SKTouchAction.Cancelled)]
    [Arguments(false, SKTouchAction.Released)]
    [Arguments(false, SKTouchAction.Cancelled)]
    public async Task Line_FollowsThePointerUntilItLetsGo(bool isVertical, SKTouchAction end)
    {
        var observed = await PlotTestApp.Run(() =>
        {
            using var chart = CreateChart();
            Press(chart, "Lock");
            var model = chart.ViewModel;
            var line = model.CrosshairCollection[0].PlotLine!;
            var start = isVertical ? new Coordinates(1, Target) : new(Target, 1);
            var target = new Coordinates(isVertical ? Target : start.X, isVertical ? start.Y : Target);
            Touch(chart, SKTouchAction.Pressed, start);
            var isOffDuringDrag = !model.MauiPlot1vm!.UserInputProcessor.IsEnabled;
            Touch(chart, SKTouchAction.Moved, target);
            Touch(chart, end, target);
            var dragged = isVertical ? line.VerticalLine.Position : line.HorizontalLine.Position;
            var label = isVertical ? line.VerticalLine.Text : line.HorizontalLine.Text;
            Touch(chart, SKTouchAction.Moved, start);
            var left = isVertical ? line.VerticalLine.Position : line.HorizontalLine.Position;
            return (dragged, left, label, isOffDuringDrag, IsOnAfter: model.MauiPlot1vm.UserInputProcessor.IsEnabled);
        });

        await Assert.That(Math.Abs(observed.dragged - Target)).IsLessThan(Tolerance);
        await Assert.That(observed.left).IsEqualTo(observed.dragged);
        await Assert.That(observed.label).IsEqualTo($"{Target:F2}");
        await Assert.That(observed.isOffDuringDrag).IsTrue();
        await Assert.That(observed.IsOnAfter).IsTrue();
    }

    /// <summary>Checks a label shows the position under the pointer, and can be cleared.</summary>
    /// <param name="hasDates">Whether the chart shows dates.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Label_ShowsThePosition(bool hasDates)
    {
        var (label, count) = await PlotTestApp.Run(() =>
        {
            using var chart = CreateChart();
            chart.ViewModel.IsXAxisDateTime = hasDates;
            chart.AddCoordinateMarker(GetPixel(chart, new(Target, Target)));
            var text = chart.ViewModel.LabelCollection[0].Text!.LabelText;
            Press(chart, "Clear labels");
            return (text, chart.ViewModel.LabelCollection.Count);
        });

        // The third day starts at midnight, and the pixel can round to either side of it.
        var midnight = DateTime.FromOADate(Target);
        string[] positions = hasDates ? [$"{midnight:T}", $"{midnight.AddSeconds(-1):T}"] : [$"{Target:F2}"];
        var position = label[..label.IndexOf('\n', StringComparison.Ordinal)];
        await Assert.That(positions).Contains(position["X: ".Length..]);
        await Assert.That(label.EndsWith($"\nY: {Target:F2}", StringComparison.Ordinal)).IsTrue();
        await Assert.That(count).IsEqualTo(0);
    }

    /// <summary>Checks the other toolbar buttons change the chart, and change it back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Toolbar_ChangesTheChart()
    {
        var observed = await PlotTestApp.Run(static () =>
        {
            using var chart = CreateChart();
            var model = chart.ViewModel;
            var plot = model.MauiPlot1vm!.Plot;
            Press(chart, "Lock");
            var isFree = !plot.Axes.ContinuouslyAutoscale;
            Press(chart, "Lock");
            var isLocked = plot.Axes.ContinuouslyAutoscale;
            plot.Axes.SetLimitsY(1, Top, model.YAxisList[0]);
            Press(chart, "Auto scale");
            var manual = model.YAxisList[0].Min;
            Press(chart, "Pointer");
            var hasPointer = model.CrossHairEnabled;
            Press(chart, "Pointer");
            Press(chart, "Label");
            Press(chart, "Crosshair");
            var added = model.CrosshairCollection.Count - 1;
            Press(chart, "Clear crosshairs");
            return (isFree, isLocked, manual, hasPointer, PointerAfter: model.CrossHairEnabled, added, LinesAfter: model.CrosshairCollection.Count);
        });

        await Assert.That((observed.isFree, observed.isLocked)).IsEqualTo((true, true));
        await Assert.That(observed.manual).IsEqualTo(0);
        await Assert.That((observed.hasPointer, observed.PointerAfter)).IsEqualTo((true, false));
        await Assert.That((observed.added, observed.LinesAfter)).IsEqualTo((1, 0));
    }

    /// <summary>Creates a chart with a crosshair at 1, whose first vertical axis is not the plot's own left axis.</summary>
    /// <returns>The chart.</returns>
    private static LiveChart CreateChart()
    {
        var chart = new LiveChart();
        var model = chart.ViewModel;
        var plot = model.MauiPlot1vm!.Plot;
        model.YAxisList[0] = plot.Axes.AddRightAxis();
        model.AddCrosshair();
        var crosshair = model.CrosshairCollection[0].PlotLine!;
        crosshair.X = 1;
        crosshair.Y = 1;
        crosshair.VerticalLine.IsDraggable = true;
        crosshair.HorizontalLine.IsDraggable = true;
        plot.Axes.ContinuouslyAutoscale = false;
        plot.Axes.SetLimitsX(0, Top, model.XAxis1);
        plot.Axes.SetLimitsY(0, Top, model.YAxisList[0]);
        plot.Axes.SetLimitsY(-Top, 0, plot.Axes.Left);
        var info = new SKImageInfo(Size, Size);
        using var surface = SKSurface.Create(info);
        ((ISKCanvasView)model.MauiPlot1vm).OnPaintSurface(new(surface, info));
        return chart;
    }

    /// <summary>Gets the pixel of a position on the axes of the crosshair.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="position">The position.</param>
    /// <returns>The pixel.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Pixel GetPixel(LiveChart chart, Coordinates position) =>
        chart.ViewModel.MauiPlot1vm!.Plot.GetPixel(position, chart.ViewModel.XAxis1, chart.ViewModel.YAxisList[0]);

    /// <summary>Touches the chart.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="action">What happened.</param>
    /// <param name="position">The position.</param>
    private static void Touch(LiveChart chart, SKTouchAction action, Coordinates position)
    {
        var pixel = GetPixel(chart, position);
        ((ISKCanvasView)chart.ViewModel.MauiPlot1vm!).OnTouch(new(0, action, SKMouseButton.Left, SKTouchDeviceType.Touch, new(pixel.X, pixel.Y), true));
    }

    /// <summary>Presses a button of the toolbar.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="text">The text of the button.</param>
    /// <exception cref="InvalidOperationException">The chart has no such button.</exception>
    private static void Press(LiveChart chart, string text)
    {
        foreach (var element in chart.GetVisualTreeDescendants())
        {
            if (element is not Button button || button.Text != text)
            {
                continue;
            }

            button.SendClicked();
            return;
        }

        throw new InvalidOperationException($"The chart has no button named {text}.");
    }
}
