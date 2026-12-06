// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Details about a completed render.</summary>
[System.Diagnostics.DebuggerDisplay("RenderDetails: {AxisLimitsChanged}")]
public readonly record struct RenderDetails
{
    /// <summary>Initializes a new instance of the <see cref="RenderDetails"/> class.</summary>
    /// <param name="rp">The render pack containing the completed render data.</param>
    /// <param name="actionTimes">The render actions and their elapsed times.</param>
    /// <param name="lastRender">The details from the preceding render.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST2010",
        Justification = "RenderDetails records completion at construction; adding a TimeProvider parameter would change the existing public constructor API.")]
    public RenderDetails(RenderPack rp, (string ActionName, TimeSpan Duration)[] actionTimes, RenderDetails lastRender)
    {
        // TODO: extend actionTimes report individual plottables, axes, etc.
        FigureRect = rp.FigureRect;
        DataRect = rp.DataRect;
        Padding = new(rp.FigureRect.Size, rp.DataRect);
        Elapsed = rp.Elapsed;
        Timestamp = DateTime.UtcNow;
        TimedActions = actionTimes;
        AxisLimits = rp.Plot.Axes.GetLimits();
        PreviousAxisLimits = lastRender.AxisLimits;
        PreviousAxisLimitsByAxis = lastRender.AxisLimitsByAxis;

        var axisLimitsByAxis = new Dictionary<IAxis, CoordinateRange>();
        foreach (var axis in rp.Plot.Axes.GetAxes())
        {
            axisLimitsByAxis.Add(axis, axis.Range.ToCoordinateRange);
        }

        AxisLimitsByAxis = axisLimitsByAxis;
        Layout = rp.Layout;
        Count = lastRender.Count + 1;
        AxisLimitsChanged = AxisLimitsChangedChecker();
        SizeChanged = !DataRect.Equals(lastRender.DataRect);
    }

    /// <summary>Gets size of the plot image in pixel units.</summary>
    public PixelRect FigureRect { get; }

    /// <summary>Gets size of the data area of the plot in pixel units.</summary>
    public PixelRect DataRect { get; }

    /// <summary>Gets the distance between the data area and the edge of the figure.</summary>
    public PixelPadding Padding { get; }

    /// <summary>Gets total time required to render this image.</summary>
    public TimeSpan Elapsed { get; }

    /// <summary>Gets the time the render was completed.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST2016",
        Justification = "Changing the public field type from DateTime to DateTimeOffset would break the existing API.")]
    public DateTime Timestamp { get; }

    /// <summary>Gets each step of the render and how long it took to execute.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST2322",
        Justification = "Changing this public array to a read-only collection would alter the existing caller-visible API.")]
    public (string ActionName, TimeSpan Duration)[] TimedActions { get; }

    /// <summary>Gets axis limits of the primary axes for this render.</summary>
    public AxisLimits AxisLimits { get; }

    /// <summary>Gets axis limits of the primary axes for the previous render.</summary>
    public AxisLimits PreviousAxisLimits { get; }

    /// <summary>Gets axis limits for every axis.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST2322",
        Justification = "Changing this public dictionary to a read-only collection would alter the existing caller-visible API.")]
    public Dictionary<IAxis, CoordinateRange> AxisLimitsByAxis { get; }

    /// <summary>Gets axis limits of all axes from the previous render.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST2322",
        Justification = "Changing this public dictionary to a read-only collection would alter the existing caller-visible API.")]
    public Dictionary<IAxis, CoordinateRange> PreviousAxisLimitsByAxis { get; }

    /// <summary>Gets arrangement of all panels.</summary>
    public Layout Layout { get; }

    /// <summary>Gets the number of total renders including this one.</summary>
    public int Count { get; }

    /// <summary>Gets a value indicating whether axis limits changed since the preceding render.</summary>
    public bool AxisLimitsChanged { get; }

    /// <summary>Gets a value indicating whether the data area size changed since the preceding render.</summary>
    public bool SizeChanged { get; }

    /// <summary>Gets the number of pixels per horizontal coordinate unit.</summary>
    public double PxPerUnitX => DataRect.Width / AxisLimits.HorizontalSpan;

    /// <summary>Gets the number of pixels per vertical coordinate unit.</summary>
    public double PxPerUnitY => DataRect.Height / AxisLimits.VerticalSpan;

    /// <summary>Gets the number of horizontal coordinate units per pixel.</summary>
    public double UnitsPerPxX => AxisLimits.HorizontalSpan / DataRect.Width;

    /// <summary>Gets the number of vertical coordinate units per pixel.</summary>
    public double UnitsPerPxY => AxisLimits.VerticalSpan / DataRect.Height;

    /// <summary>Search the <see cref="AxisLimitsByAxis"/> for the specified <paramref name="axis"/> and calculate the pixels per unit.</summary>
    /// <param name="axis">the X-Axis to search for</param>
    /// <param name="value">the pxPerUnitX</param>
    /// <returns>
    /// <see langword="true"/> if the axis was in the collection and a result was calculated. Otherwise <see langword="false"/>
    /// <br/> When false, the <paramref name="value"/> will be set to <see cref="PxPerUnitX"/>
    /// </returns>
    public bool TryGetPixelPerUnitX(IXAxis? axis, out double value)
    {
        // To-DO : Convert to 'GetPixelPerUnitX' ? Throw if axis not found ?
        if (axis is not null && AxisLimitsByAxis.TryGetValue(axis, out var range) && range.Span != 0)
        {
            value = DataRect.Width / range.Span;
            return true;
        }

        value = PxPerUnitX;
        return false;
    }

    /// <summary>Search the <see cref="AxisLimitsByAxis"/> for the specified <paramref name="axis"/> and calculate the pixels per unit.</summary>
    /// <param name="axis">the Y-Axis to search for</param>
    /// <param name="value">the pxPerUnitX</param>
    /// <returns>
    /// <see langword="true"/> if the axis was in the collection and a result was calculated. Otherwise <see langword="false"/>
    /// <br/> When false, the <paramref name="value"/> will be set to <see cref="PxPerUnitY"/>
    /// </returns>
    public bool TryGetPixelPerUnitY(IYAxis? axis, out double value)
    {
        if (axis is not null && AxisLimitsByAxis.TryGetValue(axis, out var range) && range.Span != 0)
        {
            value = DataRect.Height / range.Span;
            return true;
        }

        value = PxPerUnitY;
        return false;
    }

    /// <summary>Search the <see cref="AxisLimitsByAxis"/> for the specified <paramref name="axis"/> and calculate the pixels per unit.</summary>
    /// <param name="axis">the X-Axis to search for</param>
    /// <param name="value">the pxPerUnitX</param>
    /// <returns>
    /// <see langword="true"/> if the axis was in the collection and a result was calculated. Otherwise <see langword="false"/>
    /// <br/> When false, the <paramref name="value"/> will be set to <see cref="PxPerUnitX"/>
    /// </returns>
    public bool TryGetUnitPerPixelX(IXAxis? axis, out double value)
    {
        if (axis is not null && AxisLimitsByAxis.TryGetValue(axis, out var range))
        {
            value = range.Span / DataRect.Width;
            return true;
        }

        value = PxPerUnitX;
        return false;
    }

    /// <summary>Search the <see cref="AxisLimitsByAxis"/> for the specified <paramref name="axis"/> and calculate the pixels per unit.</summary>
    /// <param name="axis">the Y-Axis to search for</param>
    /// <param name="value">the pxPerUnitX</param>
    /// <returns>
    /// <see langword="true"/> if the axis was in the collection and a result was calculated. Otherwise <see langword="false"/>
    /// <br/> When false, the <paramref name="value"/> will be set to <see cref="PxPerUnitY"/>
    /// </returns>
    public bool TryGetUnitPerPixelY(IYAxis? axis, out double value)
    {
        if (axis is not null && AxisLimitsByAxis.TryGetValue(axis, out var range))
        {
            value = range.Span / DataRect.Height;
            return true;
        }

        value = PxPerUnitY;
        return false;
    }

    /// <summary>Determines whether any axis limit changed since the preceding render.</summary>
    /// <returns><see langword="true"/> when the axis limits changed; otherwise, <see langword="false"/>.</returns>
    private bool AxisLimitsChangedChecker()
    {
        if (PreviousAxisLimitsByAxis is null)
        {
            return true;
        }

        foreach (var axis in AxisLimitsByAxis.Keys)
        {
            if (axis is null)
            {
                continue;
            }

            if (!PreviousAxisLimitsByAxis.TryGetValue(axis, out var rangeBefore))
            {
                return true;
            }

            var rangeNow = AxisLimitsByAxis[axis];
            if (rangeNow != rangeBefore)
            {
                return true;
            }
        }

        return false;
    }
}
