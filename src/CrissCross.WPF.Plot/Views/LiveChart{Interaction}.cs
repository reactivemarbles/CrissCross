// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using PlotColor = CrissCross.Plot.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>The mouse and axis handling of the live chart control.</summary>
public partial class LiveChart
{
    /// <summary>The exclusive lower bound accepted by OLE Automation date conversion.</summary>
    private const double MinimumOADate = -657_435;

    /// <summary>Checks whether an X coordinate can be shown as a date.</summary>
    /// <param name="coordinate">The X coordinate as an OLE Automation date, which is a day count stored as a number.</param>
    /// <returns><see langword="true"/> if the coordinate is in the supported date range; otherwise, <see langword="false"/>.</returns>
    private static bool IsSupportedOADate(double coordinate) =>
        coordinate > MinimumOADate && coordinate <= DateTime.MaxValue.ToOADate();

    /// <summary>Chooses a date and time X axis or a numeric X axis for the reactive sources.</summary>
    /// <param name="sources">The sources to inspect. The date and time axis is used only if all declared axis kinds are the same date kind.</param>
    private void ConfigureReactivePlotXAxis(IEnumerable<IReactivePlotSource> sources)
    {
        HashSet<PlotXAxisKind> axisKinds = [];
        foreach (var source in sources)
        {
            if (source is ReactivePlotSource { XAxisKind: { } axisKind })
            {
                _ = axisKinds.Add(axisKind);
            }
        }

        if (
            axisKinds.Count == 1
            && (axisKinds.Contains(PlotXAxisKind.OADate) || axisKinds.Contains(PlotXAxisKind.Ticks)))
        {
            ViewModel!.CreateAxisWithTimeStamp();
            return;
        }

        ViewModel!.CreateAxisWithPoints();
    }

    /// <summary>Adds a coordinate marker on Ctrl plus left button; otherwise, starts to drag an axis line under the pointer.</summary>
    /// <param name="sender">The chart grid.</param>
    /// <param name="e">The mouse state and position.</param>
    private void MainChartGrid_MouseDown(object sender, MouseEventArgs e)
    {
        if (
            e.LeftButton == MouseButtonState.Pressed
            && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            AddCoordinateMarker(e);
            return;
        }

        BeginAxisLineDrag(e);
    }

    /// <summary>Turns on automatic scaling after the plot locks, if it is off.</summary>
    private void EnsureAutoScaleAfterLock()
    {
        if (_autoScaled)
        {
            return;
        }

        _needAutoScale = true;
        ExecuteManAutoScale();
    }

    /// <summary>Adds a coordinate marker at the current mouse position.</summary>
    /// <param name="e">The mouse event arguments.</param>
    private void AddCoordinateMarker(MouseEventArgs e)
    {
        var (adjustedX, adjustedY) = GetAdjustedMousePosition(e);
        Pixel mousePixel = new(adjustedX, adjustedY);
        var mouseLocation = ViewModel!.WpfPlot1vm!.Plot.GetCoordinates(
            mousePixel,
            ViewModel!.XAxis1,
            ViewModel.YAxisList[0]);
        var horizontalCoordinate = mouseLocation.X;
        var verticalCoordinate = mouseLocation.Y;
        if (ViewModel.IsXAxisDateTime && !IsSupportedOADate(horizontalCoordinate))
        {
            return;
        }

        var text = ViewModel.IsXAxisDateTime
            ? $"X : {DateTime.FromOADate(horizontalCoordinate).ToLongTimeString()}\nY : {verticalCoordinate:F2}"
            : $"X : {horizontalCoordinate:F2}\nY : {verticalCoordinate:F2}";

        var marker = ViewModel.WpfPlot1vm.Plot.Add.Marker(mouseLocation);
        var markerText = ViewModel.WpfPlot1vm.Plot.Add.Text(text, mouseLocation);
        markerText.OffsetX = CoordinateMarkerTextOffset;
        markerText.OffsetY = -CoordinateMarkerTextOffset;
        markerText!.LabelFontColor = PlotColor.FromColor(System.Drawing.Color.FromName("White"));
        marker.Axes.XAxis = ViewModel!.WpfPlot1vm!.Plot.Axes.Bottom;
        marker.Axes.YAxis = ViewModel.YAxisList[0];
        markerText.Axes.XAxis = ViewModel!.WpfPlot1vm!.Plot.Axes.Bottom;
        markerText.Axes.YAxis = ViewModel.YAxisList[0];
        ViewModel.LabelCollection.Add((marker, markerText));
    }

    /// <summary>Begins dragging an axis line when one is under the mouse pointer.</summary>
    /// <param name="e">The mouse event arguments.</param>
    private void BeginAxisLineDrag(MouseEventArgs e)
    {
        var (adjustedX, adjustedY) = GetAdjustedMousePosition(e);
        var lineUnderMouse = ViewModel?.GetLineUnderMouse((float)adjustedX, (float)adjustedY);
        if (lineUnderMouse is null)
        {
            return;
        }

        _plottableBeingDragged = lineUnderMouse;
        ViewModel!.WpfPlot1vm!.UserInputProcessor.Disable();
    }

    /// <summary>Ends an axis line drag, restores mouse input if the plot is unlocked and redraws the plot.</summary>
    /// <param name="sender">The chart grid.</param>
    /// <param name="e">The mouse state and position.</param>
    private void MainChartGrid_MouseUp(object sender, MouseEventArgs e)
    {
        _plottableBeingDragged = null;
        if (!_locked)
        {
            ViewModel!.WpfPlot1vm!.UserInputProcessor.Enable();
        }

        ViewModel!.WpfPlot1vm!.Refresh();
    }

    /// <summary>Updates the coordinate tooltip, then moves a dragged axis line or updates the mouse cursor.</summary>
    /// <param name="sender">The chart grid.</param>
    /// <param name="e">The mouse state and position.</param>
    private void MainChartGrid_MouseMove(object sender, MouseEventArgs e)
    {
        var (adjustedX, adjustedY) = GetAdjustedMousePosition(e);
        UpdateHoverTooltip(adjustedX, adjustedY);
        var rect = ViewModel!.WpfPlot1vm!.Plot.GetCoordinateRect(
            (float)adjustedX,
            (float)adjustedY,
            radius: 5,
            ViewModel!.XAxis1,
            ViewModel.YAxisList[0]);
        if (_plottableBeingDragged is null)
        {
            UpdateMouseCursor(adjustedX, adjustedY);
            return;
        }

        if (_plottableBeingDragged is HorizontalLine horizontalLine)
        {
            horizontalLine.Y = rect.VerticalCenter;
            horizontalLine.Text = $"{horizontalLine.Y:0.00}";
        }
        else if (_plottableBeingDragged is VerticalLine verticalLine)
        {
            if (ViewModel.IsXAxisDateTime && !IsSupportedOADate(rect.HorizontalCenter))
            {
                return;
            }

            verticalLine.X = rect.HorizontalCenter;
            verticalLine.Text = ViewModel.IsXAxisDateTime
                ? DateTime.FromOADate(Convert.ToDouble(verticalLine.X)).ToLongTimeString()
                : $"{verticalLine.X:0.00}";
        }

        ViewModel!.WpfPlot1vm!.Refresh();
    }

    /// <summary>Updates the tooltip with the plot coordinates under the pointer.</summary>
    /// <param name="adjustedX">The pointer X position in plot pixels.</param>
    /// <param name="adjustedY">The pointer Y position in plot pixels.</param>
    private void UpdateHoverTooltip(double adjustedX, double adjustedY)
    {
        Pixel mousePixel = new(adjustedX, adjustedY);
        var coordinates = ViewModel!.WpfPlot1vm!.Plot.GetCoordinates(
            mousePixel,
            ViewModel.XAxis1,
            ViewModel.YAxisList[0]);
        if (ViewModel.IsXAxisDateTime && !IsSupportedOADate(coordinates.X))
        {
            ViewModel.WpfPlot1vm.SetCurrentValue(FrameworkElement.ToolTipProperty, null);
            return;
        }

        var horizontalText = ViewModel.IsXAxisDateTime
            ? DateTime.FromOADate(coordinates.X).ToString("G", CultureInfo.CurrentCulture)
            : coordinates.X.ToString("F3", CultureInfo.CurrentCulture);
        var tooltip = $"X: {horizontalText}{Environment.NewLine}Y: {coordinates.Y:F3}";
        ViewModel.WpfPlot1vm.SetCurrentValue(FrameworkElement.ToolTipProperty, tooltip);
    }

    /// <summary>Gets the DPI-adjusted mouse position.</summary>
    /// <param name="e">The mouse event arguments.</param>
    /// <returns>The adjusted position.</returns>
    private (double X, double Y) GetAdjustedMousePosition(MouseEventArgs e)
    {
        var position = e.GetPosition(MainChartGrid);
        var dpiInfo = VisualTreeHelper.GetDpi(MainChartGrid);
        return (position.X * dpiInfo.DpiScaleX, position.Y * dpiInfo.DpiScaleY);
    }

    /// <summary>Updates the mouse cursor for the line under the pointer.</summary>
    /// <param name="adjustedX">The adjusted X coordinate.</param>
    /// <param name="adjustedY">The adjusted Y coordinate.</param>
    private void UpdateMouseCursor(double adjustedX, double adjustedY)
    {
        var lineUnderMouse = ViewModel!.GetLineUnderMouse((float)adjustedX, (float)adjustedY);
        if (lineUnderMouse is null)
        {
            Mouse.OverrideCursor = Cursors.Arrow;
            return;
        }

        if (lineUnderMouse.IsDraggable && lineUnderMouse is VerticalLine)
        {
            Mouse.OverrideCursor = Cursors.SizeWE;
            return;
        }

        if (!lineUnderMouse.IsDraggable || lineUnderMouse is not HorizontalLine)
        {
            return;
        }

        Mouse.OverrideCursor = Cursors.SizeNS;
    }
}
