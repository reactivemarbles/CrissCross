// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity;

/// <summary>
/// This class stores logic for changing axis limits according to mouse inputs in pixel units.
/// Methods here are similar to those in <see cref="Plot.Axes"/> except their inputs are all mouse events.
/// </summary>
public static class MouseAxisManipulation
{
    /// <summary>Zooms the axes around the mouse position in response to a wheel action.</summary>
    /// <param name="plot">The plot whose axes should be zoomed.</param>
    /// <param name="fracX">The horizontal zoom fraction.</param>
    /// <param name="fracY">The vertical zoom fraction.</param>
    /// <param name="pixel">The mouse position in pixels.</param>
    /// <param name="changeOpposingAxesTogether">Whether parallel axes should be zoomed together.</param>
    public static void MouseWheelZoom(Plot plot, double fracX, double fracY, Pixel pixel, bool changeOpposingAxesTogether)
    {
        pixel = pixel.Divide(plot.ScaleFactorF);
        var dataRect = plot.RenderManager.LastRender.DataRect;
        ChangeAxes(
            plot,
            plot.GetAxis(pixel),
            changeOpposingAxesTogether,
            axis => axis.Range.ZoomFrac(fracX, axis.GetCoordinate(pixel.X, dataRect)),
            axis => axis.Range.ZoomFrac(fracY, axis.GetCoordinate(pixel.Y, dataRect)));
    }

    /// <summary>Pans the axes by the drag distance.</summary>
    /// <param name="plot">The plot whose axes should be panned.</param>
    /// <param name="mouseDown">The initial mouse position.</param>
    /// <param name="mouseNow">The current mouse position.</param>
    /// <param name="changeOpposingAxesTogether">Whether parallel axes should be panned together.</param>
    public static void DragPan(Plot plot, Pixel mouseDown, Pixel mouseNow, bool changeOpposingAxesTogether)
    {
        mouseDown = mouseDown.Divide(plot.ScaleFactorF);
        mouseNow = mouseNow.Divide(plot.ScaleFactorF);
        var dataRect = plot.RenderManager.LastRender.DataRect;
        ChangeAxes(
            plot,
            plot.GetAxis(mouseDown),
            changeOpposingAxesTogether,
            axis => axis.Range.PanMouse(mouseDown.X - mouseNow.X, dataRect.Width),
            axis => axis.Range.PanMouse(mouseNow.Y - mouseDown.Y, dataRect.Height));
    }

    /// <summary>Zooms the axes by the drag distance.</summary>
    /// <param name="plot">The plot whose axes should be zoomed.</param>
    /// <param name="mouseDown">The initial mouse position.</param>
    /// <param name="mouseNow">The current mouse position.</param>
    /// <param name="changeOpposingAxesTogether">Whether parallel axes should be zoomed together.</param>
    public static void DragZoom(Plot plot, Pixel mouseDown, Pixel mouseNow, bool changeOpposingAxesTogether)
    {
        mouseDown = mouseDown.Divide(plot.ScaleFactorF);
        mouseNow = mouseNow.Divide(plot.ScaleFactorF);
        var dataRect = plot.RenderManager.LastRender.DataRect;
        ChangeAxes(
            plot,
            plot.GetAxis(mouseDown),
            changeOpposingAxesTogether,
            axis => axis.Range.ZoomMouseDelta(mouseNow.X - mouseDown.X, dataRect.Width),
            axis => axis.Range.ZoomMouseDelta(mouseDown.Y - mouseNow.Y, dataRect.Height));
    }

    /// <summary>Updates the zoom rectangle based on the mouse drag. Hides it when the drag starts on an axis that nothing uses.</summary>
    /// <param name="plot">The plot whose zoom rectangle should be updated.</param>
    /// <param name="mouseDown">The initial mouse position.</param>
    /// <param name="mouseNow">The current mouse position.</param>
    public static void PlaceZoomRectangle(Plot plot, Pixel mouseDown, Pixel mouseNow)
    {
        mouseDown = mouseDown.Divide(plot.ScaleFactorF);
        mouseNow = mouseNow.Divide(plot.ScaleFactorF);

        if (plot.GetAxis(mouseDown) is { } axisUnderMouse)
        {
            if (!plot.PlottableList.Exists(plottable => ReferenceEquals(axisUnderMouse, plottable.Axes.XAxis) || ReferenceEquals(axisUnderMouse, plottable.Axes.YAxis)))
            {
                plot.ZoomRectangle.IsVisible = false;
                return;
            }

            // NOTE: this function only changes shape of the rectangle.
            // It doesn't modify axis limits, so no action is required on the opposite axis.
            plot.ZoomRectangle.VerticalSpan = axisUnderMouse.IsHorizontal();
            plot.ZoomRectangle.HorizontalSpan = axisUnderMouse.IsVertical();
        }

        plot.ZoomRectangle.MouseDown = mouseDown;
        plot.ZoomRectangle.MouseUp = mouseNow;
    }

    /// <summary>Auto-scales the relevant axes based on the mouse position.</summary>
    /// <param name="plot">The plot whose axes should be auto-scaled.</param>
    /// <param name="pixel">The mouse position in pixels.</param>
    /// <param name="allParallelAxes">Whether all parallel axes should be auto-scaled.</param>
    public static void AutoScale(Plot plot, Pixel pixel, bool allParallelAxes)
    {
        var axisUnderMouse = plot.GetAxis(pixel.Divide(plot.ScaleFactorF));
        if (axisUnderMouse is null)
        {
            plot.Axes.AutoScale();
            return;
        }

        ChangeAxes(plot, axisUnderMouse, allParallelAxes, plot.Axes.AutoScaleX, plot.Axes.AutoScaleY);
    }

    /// <summary>Changes the axis under the mouse, or every axis when the mouse is not over one.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="axisUnderMouse">The axis under the mouse.</param>
    /// <param name="includeParallelAxes">Whether to change the axes parallel to it too.</param>
    /// <param name="changeHorizontal">Changes a horizontal axis.</param>
    /// <param name="changeVertical">Changes a vertical axis.</param>
    private static void ChangeAxes(Plot plot, IAxis? axisUnderMouse, bool includeParallelAxes, Action<IXAxis> changeHorizontal, Action<IYAxis> changeVertical)
    {
        foreach (var axis in plot.Axes.XAxes)
        {
            if (IsAffected(axis, axisUnderMouse, includeParallelAxes))
            {
                changeHorizontal(axis);
            }
        }

        foreach (var axis in plot.Axes.YAxes)
        {
            if (IsAffected(axis, axisUnderMouse, includeParallelAxes))
            {
                changeVertical(axis);
            }
        }
    }

    /// <summary>Checks whether the mouse acts on an axis.</summary>
    /// <typeparam name="TAxis">The direction of the axis.</typeparam>
    /// <param name="axis">The axis.</param>
    /// <param name="axisUnderMouse">The axis under the mouse. The mouse acts on every axis when there is none.</param>
    /// <param name="includeParallelAxes">Whether the mouse acts on the axes parallel to the one under it.</param>
    /// <returns>Whether to change the axis.</returns>
    private static bool IsAffected<TAxis>(TAxis axis, IAxis? axisUnderMouse, bool includeParallelAxes)
        where TAxis : class, IAxis => axisUnderMouse is null || ReferenceEquals(axis, axisUnderMouse) || (includeParallelAxes && axisUnderMouse is TAxis);
}
