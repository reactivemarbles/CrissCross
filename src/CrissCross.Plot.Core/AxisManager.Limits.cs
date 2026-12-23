// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Sets, scales, pans and zooms the limits of the axes. Each change waits for a drawing in progress, so the drawing cannot undo it.</summary>
public partial class AxisManager
{
    /// <summary>Sets horizontal limits for an axis. A left value above the right value reverses the axis and sets the autoscaler to keep it reversed.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    /// <param name="xAxis">The horizontal axis whose limits will be changed.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis is an established public parameter name and is retained for named-argument compatibility.")]
    public void SetLimitsX(double left, double right, IXAxis xAxis)
    {
        lock (_plotSync)
        {
            xAxis.Min = left;
            xAxis.Max = right;
            if (!xAxis.Range.HasBeenSet)
            {
                return;
            }

            AutoScaler.InvertedX = left > right;
        }
    }

    /// <summary>Sets horizontal limits for the default bottom axis.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(double left, double right) => SetLimitsX(left, right, Bottom);

    /// <summary>Sets horizontal limits from a rectangular coordinate range.</summary>
    /// <param name="limits">The coordinate limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(CoordinateRect limits) => SetLimitsX(limits.Left, limits.Right, Bottom);

    /// <summary>Sets horizontal limits from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(AxisLimits limits) => SetLimitsX(limits.Left, limits.Right);

    /// <summary>Sets horizontal limits for the specified axis from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    /// <param name="xAxis">The horizontal axis whose limits will be changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis is an established public parameter name and is retained for named-argument compatibility.")]
    public void SetLimitsX(AxisLimits limits, IXAxis xAxis) => SetLimitsX(limits.Left, limits.Right, xAxis);

    /// <summary>Sets vertical limits for an axis. A bottom value above the top value reverses the axis and sets the autoscaler to keep it reversed.</summary>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    /// <param name="yAxis">The vertical axis whose limits will be changed.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "yAxis is an established public parameter name and is retained for named-argument compatibility.")]
    public void SetLimitsY(double bottom, double top, IYAxis yAxis)
    {
        lock (_plotSync)
        {
            yAxis.Min = bottom;
            yAxis.Max = top;

            if (!yAxis.Range.HasBeenSet)
            {
                return;
            }

            AutoScaler.InvertedY = bottom > top;
        }
    }

    /// <summary>Sets vertical limits for the default left axis.</summary>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(double bottom, double top) => SetLimitsY(bottom, top, Left);

    /// <summary>Sets vertical limits from a rectangular coordinate range.</summary>
    /// <param name="limits">The coordinate limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(CoordinateRect limits) => SetLimitsY(limits.Bottom, limits.Top, Left);

    /// <summary>Sets vertical limits from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(AxisLimits limits) => SetLimitsY(limits.Bottom, limits.Top);

    /// <summary>Sets vertical limits for the specified axis from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    /// <param name="yAxis">The vertical axis whose limits will be changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "yAxis is an established public parameter name and is retained for named-argument compatibility.")]
    public void SetLimitsY(AxisLimits limits, IYAxis yAxis) => SetLimitsY(limits.Bottom, limits.Top, yAxis);

    /// <summary>Sets all default axis limits.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "Left, right, bottom, and top are established public parameter names retained for compatibility.")]
    public void SetLimits(double left, double right, double bottom, double top)
    {
        lock (_plotSync)
        {
            SetLimitsX(left, right, Bottom);
            SetLimitsY(bottom, top, Left);
        }
    }

    /// <summary>Sets limits for the specified horizontal and vertical axes.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    /// <param name="xAxis">The horizontal axis whose limits will be changed.</param>
    /// <param name="yAxis">The vertical axis whose limits will be changed.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public parameter names retained for named-argument compatibility.")]
    public void SetLimits(double left, double right, double bottom, double top, IXAxis xAxis, IYAxis yAxis)
    {
        lock (_plotSync)
        {
            SetLimitsX(left, right, xAxis);
            SetLimitsY(bottom, top, yAxis);
        }
    }

    /// <summary>Sets limits on the bottom and left axes. Each limit that you leave out keeps its current value.</summary>
    /// <param name="left">The minimum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="right">The maximum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="bottom">The minimum vertical limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="top">The maximum vertical limit, or <see langword="null"/> to keep the current value.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional nullable limits are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "Left, right, bottom, and top are established public named-argument identifiers.")]
    public void SetLimits(double? left = null, double? right = null, double? bottom = null, double? top = null)
    {
        lock (_plotSync)
        {
            SetLimitsX(left ?? Bottom.Min, right ?? Bottom.Max);
            SetLimitsY(bottom ?? Left.Min, top ?? Left.Max);
        }
    }

    /// <summary>Sets all default axis limits from a rectangular coordinate range.</summary>
    /// <param name="rect">The rectangular coordinate range.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimits(CoordinateRect rect) => SetLimits(rect.Left, rect.Right, rect.Bottom, rect.Top);

    /// <summary>Sets the default axis limits.</summary>
    /// <param name="limits">The limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimits(AxisLimits limits) => SetLimits(limits, Bottom, Left);

    /// <summary>Sets limits for the specified horizontal and vertical axes.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    /// <param name="xAxis">The horizontal axis whose limits will be changed.</param>
    /// <param name="yAxis">The vertical axis whose limits will be changed.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public parameter names retained for named-argument compatibility.")]
    public void SetLimits(AxisLimits limits, IXAxis xAxis, IYAxis yAxis)
    {
        lock (_plotSync)
        {
            SetLimitsX(limits.Left, limits.Right, xAxis);
            SetLimitsY(limits.Bottom, limits.Top, yAxis);
        }
    }

    /// <summary>Sets default axis limits from horizontal and vertical coordinate ranges.</summary>
    /// <param name="xRange">The horizontal coordinate range.</param>
    /// <param name="yRange">The vertical coordinate range.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xRange and yRange are established public parameter names retained for named-argument compatibility.")]
    public void SetLimits(CoordinateRange xRange, CoordinateRange yRange)
    {
        lock (_plotSync)
        {
            AxisLimits limits = new(xRange.Min, xRange.Max, yRange.Min, yRange.Max);
            SetLimits(limits);
        }
    }

    /// <summary>Sets the bottom axis so that values go down from left to right. It autoscales first if the limits have not been set.</summary>
    public void InvertX()
    {
        lock (_plotSync)
        {
            if (!LimitsHaveBeenSet)
            {
                AutoScale();
            }

            var limits = GetLimits();
            var horizontalMin = Math.Min(limits.Left, limits.Right);
            var horizontalMax = Math.Max(limits.Left, limits.Right);
            SetLimitsX(horizontalMax, horizontalMin);
        }
    }

    /// <summary>Sets the bottom axis so that values go up from left to right. It autoscales first if the limits have not been set.</summary>
    public void RectifyX()
    {
        lock (_plotSync)
        {
            if (!LimitsHaveBeenSet)
            {
                AutoScale();
            }

            var limits = GetLimits();
            var horizontalMin = Math.Min(limits.Left, limits.Right);
            var horizontalMax = Math.Max(limits.Left, limits.Right);
            SetLimitsX(horizontalMin, horizontalMax);
        }
    }

    /// <summary>Sets the left axis so that values go down from bottom to top. It autoscales first if the limits have not been set.</summary>
    public void InvertY()
    {
        lock (_plotSync)
        {
            if (!LimitsHaveBeenSet)
            {
                AutoScale();
            }

            var limits = GetLimits();
            var verticalMin = Math.Min(limits.Bottom, limits.Top);
            var verticalMax = Math.Max(limits.Bottom, limits.Top);
            SetLimitsY(verticalMax, verticalMin);
        }
    }

    /// <summary>Sets the left axis so that values go up from bottom to top. It autoscales first if the limits have not been set.</summary>
    public void RectifyY()
    {
        lock (_plotSync)
        {
            if (!LimitsHaveBeenSet)
            {
                AutoScale();
            }

            var limits = GetLimits();
            var verticalMin = Math.Min(limits.Bottom, limits.Top);
            var verticalMax = Math.Max(limits.Bottom, limits.Top);
            SetLimitsY(verticalMin, verticalMax);
        }
    }

    /// <summary>Gets the current limits of the bottom and left axes.</summary>
    /// <returns>The current limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => GetLimits(Bottom, Left);

    /// <summary>Returns the 2D axis limits for the given horizontal and vertical axes.</summary>
    /// <param name="xAxis">The horizontal axis.</param>
    /// <param name="yAxis">The vertical axis.</param>
    /// <returns>The axis limits for the given axes.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public named-argument identifiers.")]
    public AxisLimits GetLimits(IXAxis xAxis, IYAxis yAxis) => new(xAxis.Min, xAxis.Max, yAxis.Min, yAxis.Max);

    /// <summary>Gets the current limits of a pair of horizontal and vertical axes.</summary>
    /// <param name="axes">The object that holds the two axes.</param>
    /// <returns>The current limits of the two axes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits(IAxes axes) => GetLimits(axes.XAxis, axes.YAxis);

    /// <summary>Gets the limits of the data of all plottables that use both the bottom and left axes. No margins are added.</summary>
    /// <returns>The combined data limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetDataLimits() => GetDataLimits(_plot.Axes.Bottom, _plot.Axes.Left);

    /// <summary>Returns data limits for plottables using the given horizontal and vertical axes.</summary>
    /// <param name="xAxis">The horizontal axis.</param>
    /// <param name="yAxis">The vertical axis.</param>
    /// <returns>The combined data limits for matching plottables.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public named-argument identifiers.")]
    public AxisLimits GetDataLimits(IXAxis xAxis, IYAxis yAxis)
    {
        lock (_plotSync)
        {
            ExpandingAxisLimits expandingLimits = new();

            foreach (var plottable in _plot.PlottableList)
            {
                if (plottable.Axes.XAxis != xAxis || plottable.Axes.YAxis != yAxis)
                {
                    continue;
                }

                expandingLimits.Expand(plottable.GetAxisLimits());
            }

            return expandingLimits.AxisLimits;
        }
    }

    /// <summary>Automatically scales all axes to fit the data in all plottables.</summary>
    /// <param name="invertX">Whether horizontal autoscaling should be inverted, or null to retain the current setting.</param>
    /// <param name="invertY">Whether vertical autoscaling should be inverted, or null to retain the current setting.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional inversion arguments are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "InvertX and invertY are established public named-argument identifiers.")]
    public void AutoScale(bool? invertX = null, bool? invertY = null)
    {
        lock (_plotSync)
        {
            ReplaceNullAxesWithDefaults();
            AutoScaler.InvertedX = invertX ?? AutoScaler.InvertedX;
            AutoScaler.InvertedY = invertY ?? AutoScaler.InvertedY;
            AutoScaler.AutoScaleAll(_plot.PlottableList);
        }
    }

    /// <summary>Autoscales the specified axes to accommodate their plottable data.</summary>
    /// <param name="xAxis">The horizontal axis to scale.</param>
    /// <param name="yAxis">The vertical axis to scale.</param>
    /// <param name="horizontal">Whether to scale the horizontal axis.</param>
    /// <param name="vertical">Whether to scale the vertical axis.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional horizontal and vertical switches are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "Horizontal and vertical are established public named-argument identifiers.")]
    public void AutoScale(IXAxis xAxis, IYAxis yAxis, bool horizontal = true, bool vertical = true)
    {
        lock (_plotSync)
        {
            ReplaceNullAxesWithDefaults();

            var limits = AutoScaler.GetAxisLimits(_plot, xAxis, yAxis);

            if (horizontal)
            {
                SetLimitsX(limits.Left, limits.Right, xAxis);
            }

            if (!vertical)
            {
                return;
            }

            SetLimitsY(limits.Bottom, limits.Top, yAxis);
        }
    }

    /// <summary>Sets the bottom and left axis limits to fit tightly around the data of some plottables. No margins are added.</summary>
    /// <param name="plottables">The plottables to fit. Those not on this plot are ignored. If the sequence is empty, nothing changes.</param>
    public void AutoScale(IEnumerable<IPlottable> plottables)
    {
        lock (_plotSync)
        {
            if (HasNoPlottables(plottables))
            {
                return;
            }

            ReplaceNullAxesWithDefaults();

            AxisLimits limits = new(GetPlottablesInPlot(plottables));
            SetLimits(limits);
        }
    }

    /// <summary>Widens the bottom and left axis limits where needed to fit the data. The limits never shrink.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleExpand() => AutoScaleExpand(Bottom, Left);

    /// <summary>Widens a pair of axes where needed to fit the data of the plottables that use both. The limits never shrink.</summary>
    /// <param name="xAxis">The horizontal axis whose data is measured.</param>
    /// <param name="yAxis">The vertical axis whose data is measured.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public named-argument identifiers.")]
    public void AutoScaleExpand(IXAxis xAxis, IYAxis yAxis)
    {
        lock (_plotSync)
        {
            ReplaceNullAxesWithDefaults();
            var suggestedLimits = AutoScaler.GetAxisLimits(_plot, xAxis, yAxis);
            ExpandRange(xAxis.Range, suggestedLimits.XRange);
            ExpandRange(yAxis.Range, suggestedLimits.YRange);
        }
    }

    /// <summary>Widens a horizontal axis where needed to fit the data of the plottables that use it together with the left axis.</summary>
    /// <param name="xAxis">The horizontal axis whose data is measured.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis is an established public named-argument identifier.")]
    public void AutoScaleExpandX(IXAxis xAxis)
    {
        lock (_plotSync)
        {
            ReplaceNullAxesWithDefaults();
            var suggestedLimits = AutoScaler.GetAxisLimits(_plot, xAxis, Left);
            ExpandRange(xAxis.Range, suggestedLimits.XRange);
        }
    }

    /// <summary>Widens the bottom axis limits where needed to fit the data.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleExpandX() => AutoScaleExpandX(Bottom);

    /// <summary>Widens a vertical axis where needed to fit the data of the plottables that use it together with the bottom axis.</summary>
    /// <param name="yAxis">The vertical axis whose data is measured.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "yAxis is an established public named-argument identifier.")]
    public void AutoScaleExpandY(IYAxis yAxis)
    {
        lock (_plotSync)
        {
            ReplaceNullAxesWithDefaults();
            var suggestedLimits = AutoScaler.GetAxisLimits(_plot, Bottom, yAxis);
            ExpandRange(yAxis.Range, suggestedLimits.YRange);
        }
    }

    /// <summary>Widens the left axis limits where needed to fit the data.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleExpandY() => AutoScaleExpandY(Left);

    /// <summary>Autoscales the bottom axis to fit the data of the plottables that use the bottom and left axes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleX() => AutoScaleX(Bottom);

    /// <summary>Autoscales a horizontal axis to fit the data of the plottables that use it together with the left axis.</summary>
    /// <param name="xAxis">The horizontal axis to scale.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis is an established public named-argument identifier.")]
    public void AutoScaleX(IXAxis xAxis)
    {
        lock (_plotSync)
        {
            ReplaceNullAxesWithDefaults();
            var limits = AutoScaler.GetAxisLimits(_plot, xAxis, Left);
            SetLimitsX(limits.Left, limits.Right, xAxis);
        }
    }

    /// <summary>Sets the bottom axis limits to fit tightly around the data of some plottables. No margins are added.</summary>
    /// <param name="plottables">The plottables to fit. Those not on this plot are ignored. If the sequence is empty, nothing changes.</param>
    public void AutoScaleX(IEnumerable<IPlottable> plottables)
    {
        lock (_plotSync)
        {
            if (HasNoPlottables(plottables))
            {
                return;
            }

            ReplaceNullAxesWithDefaults();

            AxisLimits limits = new(GetPlottablesInPlot(plottables));
            SetLimitsX(limits);
        }
    }

    /// <summary>Autoscales the left axis to fit the data of the plottables that use the bottom and left axes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleY() => AutoScaleY(Left);

    /// <summary>Autoscales a vertical axis to fit the data of the plottables that use it together with the bottom axis.</summary>
    /// <param name="yAxis">The vertical axis to scale.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "yAxis is an established public named-argument identifier.")]
    public void AutoScaleY(IYAxis yAxis)
    {
        lock (_plotSync)
        {
            ReplaceNullAxesWithDefaults();
            var limits = AutoScaler.GetAxisLimits(_plot, Bottom, yAxis);
            SetLimitsY(limits.Bottom, limits.Top, yAxis);
        }
    }

    /// <summary>Sets the left axis limits to fit tightly around the data of some plottables. No margins are added.</summary>
    /// <param name="plottables">The plottables to fit. Those not on this plot are ignored. If the sequence is empty, nothing changes.</param>
    public void AutoScaleY(IEnumerable<IPlottable> plottables)
    {
        lock (_plotSync)
        {
            if (HasNoPlottables(plottables))
            {
                return;
            }

            ReplaceNullAxesWithDefaults();

            AxisLimits limits = new(GetPlottablesInPlot(plottables));
            SetLimitsY(limits);
        }
    }

    /// <summary>Pans (moves) all axis limits to follow a mouse drag between two pixel positions. Does nothing before the first render.</summary>
    /// <param name="mouseDown">The starting pixel position.</param>
    /// <param name="mouseUp">The ending pixel position.</param>
    public void Pan(Pixel mouseDown, Pixel mouseUp)
    {
        lock (_plotSync)
        {
            // at least one render is required before pixel panning is possible
            if (_plot.RenderManager.LastRender.Count == 0)
            {
                return;
            }

            // note that the plot axis limits move in the direction OPPOSITE to the mouse.
            // this line also flips the vertical orientation.
            PixelOffset offset = new(-(mouseUp.X - mouseDown.X), mouseUp.Y - mouseDown.Y);

            Pan(offset);
        }
    }

    /// <summary>Pans (moves) all axis limits by a distance in pixels. Does nothing before the first render.</summary>
    /// <param name="offset">The horizontal and vertical distances in pixels.</param>
    public void Pan(PixelOffset offset)
    {
        lock (_plotSync)
        {
            // at least one render is required before pixel panning is possible
            if (_plot.RenderManager.LastRender.Count == 0)
            {
                return;
            }

            XAxes.ForEach(ax => ax.Range.Pan(ax.GetCoordinateDistance(offset.X, _plot.RenderManager.LastRender.DataRect)));
            YAxes.ForEach(ax => ax.Range.Pan(ax.GetCoordinateDistance(offset.Y, _plot.RenderManager.LastRender.DataRect)));
        }
    }

    /// <summary>Pans (moves) all axis limits by a distance in axis units.</summary>
    /// <param name="distance">The amounts added to the limits of the horizontal and vertical axes.</param>
    public void Pan(CoordinateOffset distance)
    {
        lock (_plotSync)
        {
            XAxes.ForEach(x => x.Range.Pan(distance.X));
            YAxes.ForEach(x => x.Range.Pan(distance.Y));
        }
    }

    /// <summary>Zooms all axes as if the user dragged with the right mouse button. Dragging right or up zooms in. Does nothing before the first render.</summary>
    /// <param name="px1">The starting pixel position.</param>
    /// <param name="px2">The ending pixel position.</param>
    public void Zoom(Pixel px1, Pixel px2)
    {
        lock (_plotSync)
        {
            // at least one render is required before pixel panning is possible
            if (_plot.RenderManager.LastRender.Count == 0)
            {
                return;
            }

            var pixelDeltaX = px2.X - px1.X;
            var pixelDeltaY = -(px2.Y - px1.Y);

            XAxes.ForEach(horizontalAxis => horizontalAxis.Range.ZoomMouseDelta(pixelDeltaX, _plot.LastRender.DataRect.Width));
            YAxes.ForEach(verticalAxis => verticalAxis.Range.ZoomMouseDelta(pixelDeltaY, _plot.LastRender.DataRect.Height));
        }
    }

    /// <summary>Zooms all axes around a pixel position. Does nothing before the first render.</summary>
    /// <param name="px">The pixel position used as the zoom center.</param>
    /// <param name="fracX">The horizontal zoom fraction. Values above 1 zoom in and values between 0 and 1 zoom out.</param>
    /// <param name="fracY">The vertical zoom fraction. Values above 1 zoom in and values between 0 and 1 zoom out.</param>
    public void Zoom(Pixel px, double fracX, double fracY)
    {
        lock (_plotSync)
        {
            // at least one render is required before pixel panning is possible
            if (_plot.RenderManager.LastRender.Count == 0)
            {
                return;
            }

            XAxes.ForEach(horizontalAxis => horizontalAxis.Range.ZoomFrac(fracX, horizontalAxis.GetCoordinate(px.X, _plot.LastRender.DataRect)));
            YAxes.ForEach(verticalAxis => verticalAxis.Range.ZoomFrac(fracY, verticalAxis.GetCoordinate(px.Y, _plot.LastRender.DataRect)));
        }
    }

    /// <summary>Zooms all axes around their centers. Fractions greater than one zoom in, and fractions less than one zoom out.</summary>
    /// <param name="fracX">The horizontal zoom fraction. The default is 1, which makes no change.</param>
    /// <param name="fracY">The vertical zoom fraction. The default is 1, which makes no change.</param>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom defaults are part of the established public API; removing them would break source compatibility.")]
    public void Zoom(double fracX = DefaultZoom, double fracY = DefaultZoom)
    {
        lock (_plotSync)
        {
            if (fracX <= InvalidZoom || fracY <= InvalidZoom)
            {
                throw new ArgumentException(ZoomFractionErrorMessage);
            }

            XAxes.ForEach(horizontalAxis => horizontalAxis.Range.ZoomFrac(fracX));
            YAxes.ForEach(verticalAxis => verticalAxis.Range.ZoomFrac(fracY));
        }
    }

    /// <summary>Zooms all axes in around their centers. It works like <see cref="Zoom(double, double)"/>, so a fraction less than one zooms out.</summary>
    /// <param name="fracX">The horizontal zoom fraction. The default is 1, which makes no change.</param>
    /// <param name="fracY">The vertical zoom fraction. The default is 1, which makes no change.</param>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom defaults are part of the established public API; removing them would break source compatibility.")]
    public void ZoomIn(double fracX = DefaultZoom, double fracY = DefaultZoom)
    {
        lock (_plotSync)
        {
            if (fracX <= InvalidZoom || fracY <= InvalidZoom)
            {
                throw new ArgumentException(ZoomFractionErrorMessage);
            }

            Zoom(fracX, fracY);
        }
    }

    /// <summary>Zooms all axes out around their centers by multiplying each axis span. A span is the distance between the two limits.</summary>
    /// <param name="x">The horizontal span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <param name="y">The vertical span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">A multiplier is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom-out defaults are part of the established public API; removing them would break source compatibility.")]
    public void ZoomOut(double x = DefaultZoom, double y = DefaultZoom)
    {
        lock (_plotSync)
        {
            if (x <= InvalidZoom || y <= InvalidZoom)
            {
                throw new ArgumentException(ZoomFractionErrorMessage);
            }

            XAxes.ForEach(horizontalAxis => horizontalAxis.Range.ZoomOut(x));
            YAxes.ForEach(verticalAxis => verticalAxis.Range.ZoomOut(y));
        }
    }

    /// <summary>Zooms the horizontal axes out around their centers by multiplying each span. Vertical axes keep their span.</summary>
    /// <param name="x">The horizontal span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">The multiplier is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom-out defaults are part of the established public API; removing them would break source compatibility.")]
    public void ZoomOutX(double x = DefaultZoom)
    {
        lock (_plotSync)
        {
            if (x <= InvalidZoom)
            {
                throw new ArgumentException(ZoomFractionErrorMessage);
            }

            ZoomOut(x);
        }
    }

    /// <summary>Zooms the vertical axes out around their centers by multiplying each span. Horizontal axes keep their span.</summary>
    /// <param name="y">The vertical span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">The multiplier is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom-out defaults are part of the established public API; removing them would break source compatibility.")]
    public void ZoomOutY(double y = DefaultZoom)
    {
        lock (_plotSync)
        {
            if (y <= InvalidZoom)
            {
                throw new ArgumentException(ZoomFractionErrorMessage);
            }

            ZoomOut(DefaultZoom, y);
        }
    }

    /// <summary>Widens a range where needed to hold another, keeping its direction.</summary>
    /// <param name="range">The range, which takes the other as it is when it has not been set.</param>
    /// <param name="wanted">The range to hold.</param>
    private static void ExpandRange(CoordinateRangeMutable range, in CoordinateRange wanted)
    {
        if (!range.HasBeenSet)
        {
            range.Set(wanted.Value1, wanted.Value2);
            return;
        }

        var lowest = Math.Min(Math.Min(range.Min, range.Max), wanted.Min);
        var highest = Math.Max(Math.Max(range.Min, range.Max), wanted.Max);
        if (range.Min > range.Max)
        {
            range.Set(highest, lowest);
        }
        else
        {
            range.Set(lowest, highest);
        }
    }

    /// <summary>Determines whether the supplied sequence contains no plottables.</summary>
    /// <param name="plottables">The plottables to inspect.</param>
    /// <returns><see langword="true"/> if the sequence contains no plottables; otherwise, <see langword="false"/>.</returns>
    private static bool HasNoPlottables(IEnumerable<IPlottable> plottables)
    {
        var enumerator = plottables.GetEnumerator();
        try
        {
            return !enumerator.MoveNext();
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    /// <summary>Returns the supplied plottables that belong to this plot.</summary>
    /// <param name="plottables">The plottables to filter.</param>
    /// <returns>An array containing plottables owned by this plot.</returns>
    private IPlottable[] GetPlottablesInPlot(IEnumerable<IPlottable> plottables)
    {
        List<IPlottable> result = [];
        foreach (var plottable in plottables)
        {
            if (_plot.PlottableList.Contains(plottable))
            {
                result.Add(plottable);
            }
        }

        return [.. result];
    }
}
