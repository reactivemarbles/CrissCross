// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Threading;
using Microsoft.Maui.Controls;
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>A MAUI view that plots live data from reactive sources and lets the user edit the plot settings.</summary>
/// <seealso cref="ContentView" />
public partial class LiveChart
{
    /// <summary>Gets or sets observable streams of named Y-axis values.</summary>
    /// <remarks>Each stream sends a name and a value. Use it for live updates of several data series. When set on an
    /// attached chart, each stream becomes a data logger series on the first Y axis that keeps up to 600 points, and the
    /// result replaces <see cref="ReactivePlotSources"/>.</remarks>
    [Description("Gets or sets the Observables")]
    [Category("AICS Y Axis")]
    public IEnumerable<IObservable<(string Name, double Value)>> Observables
    {
        get => (IEnumerable<IObservable<(string Name, double Value)>>)GetValue(ObservablesProperty)!;
        set => SetValue(ObservablesProperty, value);
    }

    /// <summary>Gets or sets the reactive plot sources that feed this chart, or <see langword="null"/> for none. Changing the value disconnects the earlier sources.</summary>
    public IEnumerable<IReactivePlotSource>? ReactivePlotSources
    {
        get => (IEnumerable<IReactivePlotSource>?)GetValue(ReactivePlotSourcesProperty)!;
        set => SetValue(ReactivePlotSourcesProperty, value);
    }

    /// <summary>Gets or sets the width of the right column as a <see cref="GridLength"/> value.</summary>
    public GridLength RightWidth
    {
        get => (GridLength)GetValue(RightWidthProperty)!;
        set => SetValue(RightWidthProperty, value);
    }

    /// <summary>Gets or sets the width, in device-independent units (pixels), of the legend area.</summary>
    public double LegendWidth
    {
        get => (double)GetValue(LegendWidthProperty)!;
        set => SetValue(LegendWidthProperty, value);
    }

    /// <summary>Gets or sets the number of samples passed to streamer plot lines when they are created. The value must not be negative.</summary>
    public int NSamples
    {
        get => (int)GetValue(NSamplesProperty)!;
        set => SetValue(NSamplesProperty, value);
    }

    /// <summary>Gets or sets the sampling frequency passed to streamer plot lines.</summary>
    /// <remarks>The chart reads the value when it creates streamer plot lines. Set it before you set the streamer data
    /// source.</remarks>
    public int Frequency
    {
        get => (int)GetValue(FrequencyProperty)!;
        set => SetValue(FrequencyProperty, value);
    }

    /// <summary>Gets or sets the text content displayed in the title area of the control.</summary>
    public string TitleContent
    {
        get => (string)GetValue(TitleProperty)!;
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the position of the legend within the chart.</summary>
    /// <remarks>Changing this property moves the legend. The <see cref="LegendPosition"/> enumeration lists the values.
    /// The right value puts the legend in the upper right corner. Any other value puts it in the upper left
    /// corner.</remarks>
    public LegendPosition LegendPosition
    {
        get => (LegendPosition)GetValue(LegendPositionProperty)!;
        set => SetValue(LegendPositionProperty, value);
    }

    /// <summary>Gets or sets the observable streams of scatter plot points with time stamps and Y axis indexes.</summary>
    /// <remarks>Each stream sends an optional series name, optional X values, Y values and a Y axis index. Use it for
    /// scatter data that arrives or changes over time, such as in live charts. The chart uses a date and time X axis and
    /// shows up to 16 streams.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>
    > ScatterObservablesWithTimeStamp
    {
        get => (IEnumerable<IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>>?)GetValue(ScatterObservablesWithTimeStampProperty)!;
        set => SetValue(ScatterObservablesWithTimeStampProperty, value);
    }

    /// <summary>Gets or sets the observable streams of signal data with time stamps and Y axis indexes.</summary>
    /// <remarks>Each stream sends a signal name, its values, a list of time stamp values and a Y axis index. Use it to
    /// watch several time-stamped signals at once. The chart uses a date and time X axis and shows up to 16
    /// streams.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>
    > SignalObservablesWithTimeStamp
    {
        get => (IEnumerable<IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>>?)GetValue(SignalObservablesWithTimeStampProperty)!;
        set => SetValue(SignalObservablesWithTimeStampProperty, value);
    }

    /// <summary>Gets or sets the observable data logger streams, each with a Y axis index and the largest number of points to keep.</summary>
    /// <remarks>Each stream sends the series name, a list of values, the Y axis index and the largest number of points to
    /// keep. Use it to bind several sources for live logging or display. The chart uses a numeric X axis and shows up to
    /// 16 streams.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>
    > DataLoggerObservablesWithPoints
    {
        get => (IEnumerable<IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>>?)GetValue(DataLoggerObservablesWithPointsProperty)!;
        set => SetValue(DataLoggerObservablesWithPointsProperty, value);
    }

    /// <summary>Gets or sets one fixed set of signal data with time stamps and a Y axis index.</summary>
    /// <remarks>The tuple holds the signal name, its values, the matching time stamps and the Y axis index. The
    /// <c>Value</c> and <c>DateTime</c> lists may be null or empty, depending on the data source.
    /// Changing this property redraws the signal on an attached chart with a date and time X axis.</remarks>
    public (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) DataWithTimeStamp
    {
        get => ((string? Name, IList<double>? Value, IList<double> DateTime, int Axis))GetValue(DataWithTimeStampProperty)!;
        set => SetValue(DataWithTimeStampProperty, value);
    }

    /// <summary>Gets or sets one fixed set of signal points with a name, Y values, X values and a Y axis index.</summary>
    /// <remarks>The tuple holds the signal name, a list of Y values, a list of X values and the index of the Y axis for the
    /// signal. A null Y list means that the data is missing. Changing this property redraws the signal on an attached chart
    /// with a numeric X axis.</remarks>
    public (string? Name, IList<double>? Y, IList<double> X, int Axis) SignalWithPoints
    {
        get => ((string? Name, IList<double>? Y, IList<double> X, int Axis))GetValue(SignalWithPointsProperty)!;
        set => SetValue(SignalWithPointsProperty, value);
    }

    /// <summary>Gets or sets several fixed sets of signal points, each with a name, Y values, X values and a Y axis index.</summary>
    /// <remarks>Each tuple is a separate signal. The name may be null when the signal has no name. The Y and X lists of a
    /// signal must have the same length. The axis index selects the Y axis for the signal. Setting this property redraws
    /// the signals on an attached chart with a numeric X axis, showing up to 16 signals.</remarks>
    public IEnumerable<(string? Name, IList<double>? Y, IList<double> X, int Axis)> SignalsWithPoints
    {
        get => (IEnumerable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>)GetValue(SignalsWithPointsProperty)!;
        set => SetValue(SignalsWithPointsProperty, value);
    }

    /// <summary>Gets or sets the observable streams of signal points for streamer plot lines.</summary>
    /// <remarks>Each stream sends a signal name, Y values, X values and a Y axis index. Use it to bind several changing
    /// sources to the chart. Setting a new collection replaces the plot lines, which use <see cref="Frequency"/> and
    /// <see cref="NSamples"/> and a numeric X axis. The chart shows up to 16 streams.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>
    > SignalObservablesWithPoints
    {
        get => (IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>>?)GetValue(SignalObservablesWithPointsProperty)!;
        set => SetValue(SignalObservablesWithPointsProperty, value);
    }

    /// <summary>Gets or sets one fixed set of scatter points with a series name, X values, Y values and a Y axis index.</summary>
    /// <remarks>Setting this property on an attached chart adds a scatter plot line with these points. The X and Y lists
    /// must have the same number of items. The axis index must match a Y axis of the plot.</remarks>
    public (string? Name, IList<double> X, IList<double> Y, int Axis) ScatterWithPoints
    {
        get => ((string? Name, IList<double> X, IList<double> Y, int Axis))GetValue(ScatterWithPointsProperty)!;
        set => SetValue(ScatterWithPointsProperty, value);
    }

    /// <summary>Gets or sets the collection of Y-axis names and their associated colors for the chart.</summary>
    /// <remarks>The names are a list of strings, and each has a color in hexadecimal format. The two lists must be in the
    /// same order. The chart creates one right-side Y axis for each pair, so names or colors without a partner are ignored.
    /// The axes change only when both lists have at least one item.</remarks>
    public (IList<string> YNames, IList<string> HexColors) YAxisName
    {
        get => ((IList<string> YNames, IList<string> HexColors))GetValue(YAxisNameProperty)!;
        set => SetValue(YAxisNameProperty, value);
    }

#if NET8_0_OR_GREATER
    /// <summary>Gets the collection of chart objects displayed in the control menu.</summary>
    public QuaternaryList<ChartObjects> ControlMenu
    {
        get => (QuaternaryList<ChartObjects>)GetValue(ControlMenuProperty)!;
        private set => SetValue(ControlMenuProperty, value);
    }
#else
    /// <summary>Gets the collection of chart objects displayed in the control menu.</summary>
    public ReactiveList<ChartObjects> ControlMenu
    {
        get => (ReactiveList<ChartObjects>)GetValue(ControlMenuProperty)!;
        private set => SetValue(ControlMenuProperty, value);
    }
#endif

    /// <summary>Gets or sets the number of data points that the chart shows on each plot line.</summary>
    public int NumberPointsPlotted
    {
        get => (int)GetValue(NumberPointsPlottedProperty)!;
        set => SetValue(NumberPointsPlottedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the chart draws a fixed number of points.</summary>
    /// <remarks>When <see langword="true"/>, the chart uses the number in <see cref="NumberPointsPlotted"/>, which may
    /// affect speed and accuracy. When <see langword="false"/>, other settings and the data decide the number of
    /// points.</remarks>
    public bool UseFixedNumberOfPoints
    {
        get => (bool)GetValue(UseFixedNumberOfPointsProperty)!;
        set => SetValue(UseFixedNumberOfPointsProperty, value);
    }

    /// <summary>Shows live data on the chart as the chosen plot type, after disconnecting any reactive plot sources.</summary>
    /// <param name="source">The data wrapper that matches <paramref name="type"/>, such as <see cref="ScatterPoints"/>.</param>
    /// <param name="type">The plot type to use. Nothing happens when the data does not match it, or when the chart is unloaded or disposed.</param>
    public void AssignLiveChartData(object source, UserPlotType type)
    {
        var assignment = ResolveLiveChartDataAssignment(source, type);
        if (assignment is null || _detached || Volatile.Read(ref _disposed) != 0)
        {
            return;
        }

        DisposeReactivePlotConnection();
        assignment.Invoke();
    }

    /// <summary>Selects the action that shows the data as the chosen plot type.</summary>
    /// <param name="source">The data wrapper.</param>
    /// <param name="type">The plot type to use.</param>
    /// <returns>The assignment action, or <see langword="null"/> when the source does not match the plot type.</returns>
    private Action? ResolveLiveChartDataAssignment(object source, UserPlotType type) =>
        (type, source) switch
        {
            (UserPlotType.SignalEnumObsTicks, SignalEnumObsTicks data) => () => ChangeSignalObserver(data),
            (UserPlotType.DataLoggerEnumObsPoints, DataLoggerEnumObsPoints data) => () => ChangeDataLoggerObserver(data),
            (UserPlotType.SignalXYTimestamp, SignalXYTimestamp data) => () => ChangeSignalData(data),
            (UserPlotType.SignalXYPoints, SignalXYPoints data) => () => ChangeSignalDataWithPoints(data),
            (UserPlotType.SignalXYEnumPoints, SignalXYEnumPoints data) => () => ChangeSignalsDataWithPoints(data),
            (UserPlotType.StreamerEnumObsPoints, StreamerEnumObsPoints data) => () => ChangeSignalDataObserverWithPoints(data),
            (UserPlotType.ScatterEnumObsPoints, ScatterEnumObsPoints data) => () => ChangeScatterObserver(data),
            (UserPlotType.ScatterPoints, ScatterPoints data) => () => ChangeScatterDataWithPoints(data),
            _ => null,
        };

    /// <summary>Holds observable streams of named XY signal series with Y axis indexes.</summary>
    /// <param name="Data">The streams. Each sends a name, Y values, X values and a Y axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalEnumObsTicks: {ToString(),nq}")]
    public sealed record SignalEnumObsTicks(
        IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>> Data);

    /// <summary>Holds observable streams of named data logger values with Y axis indexes and point limits.</summary>
    /// <param name="Data">The streams. Each sends a name, values, a Y axis index and the largest number of points to keep.</param>
    [System.Diagnostics.DebuggerDisplay("DataLoggerEnumObsPoints: {ToString(),nq}")]
    public sealed record DataLoggerEnumObsPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>> Data);

    /// <summary>Holds one set of signal values with time stamps and a Y axis index.</summary>
    /// <param name="Data">The signal name, values, date and time values and Y axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYTimestamp: {ToString(),nq}")]
    public sealed record SignalXYTimestamp((string? Name, IList<double>? Value, IList<double> DateTime, int Axis) Data);

    /// <summary>Holds one set of XY signal points with an optional name and a Y axis index.</summary>
    /// <param name="Data">The signal name, Y values, X values and Y axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYPoints: {ToString(),nq}")]
    public sealed record SignalXYPoints((string? Name, IList<double>? Y, IList<double> X, int Axis) Data);

    /// <summary>Holds several named sets of XY signal points with Y axis indexes.</summary>
    /// <param name="Data">The sets of points. Each holds a name, Y values, X values and a Y axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYEnumPoints: {ToString(),nq}")]
    public sealed record SignalXYEnumPoints(
        IEnumerable<(string? Name, IList<double>? Y, IList<double> X, int Axis)> Data);

    /// <summary>Holds observable streams of named points for streamer plot lines.</summary>
    /// <param name="Data">The streams. Each sends a name, Y values, X values and a Y axis index.</param>
    [System.Diagnostics.DebuggerDisplay("StreamerEnumObsPoints: {ToString(),nq}")]
    public sealed record StreamerEnumObsPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>> Data);

    /// <summary>Holds observable streams of named scatter points with Y axis indexes.</summary>
    /// <param name="Data">The streams. Each sends a name, X values, Y values and a Y axis index.</param>
    [System.Diagnostics.DebuggerDisplay("ScatterEnumObsPoints: {ToString(),nq}")]
    public sealed record ScatterEnumObsPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>> Data);

    /// <summary>Holds one named set of scatter points with a Y axis index.</summary>
    /// <param name="Data">The series name, X values, Y values and Y axis index.</param>
    [System.Diagnostics.DebuggerDisplay("ScatterPoints: {ToString(),nq}")]
    public sealed record ScatterPoints((string? Name, IList<double> X, IList<double> Y, int Axis) Data);
}
