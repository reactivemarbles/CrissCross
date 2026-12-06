// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Holds the bindable properties of the live chart and the types used to pass data to it.</summary>
/// <seealso cref="UserControl" />
public partial class LiveChart
{
    /// <summary>Gets or sets the observable streams of named Y-axis values.</summary>
    /// <remarks>Each observable in the collection sends pairs of a name and a value.
    /// Use this property for live updates to the chart. It typically supplies several data series at once.</remarks>
    [Description("Gets or sets the Observables")]
    [Category("AICS Y Axis")]
    public IEnumerable<IObservable<(string Name, double Value)>> Observables
    {
        get => GetValue(ObservablesProperty)!;
        set => _ = SetValue(ObservablesProperty, value);
    }

    /// <summary>Gets or sets the reactive plot sources that feed data to this chart.</summary>
    /// <value>The sources to connect, or <see langword="null"/> when the chart has none. The settings popup shows feed delivery options only when this is set.</value>
    /// <remarks>A reactive plot source is a data feed that sends plot updates through an observable. All sources use the same update format.</remarks>
    public IEnumerable<IReactivePlotSource>? ReactivePlotSources
    {
        get => GetValue(ReactivePlotSourcesProperty)!;
        set => _ = SetValue(ReactivePlotSourcesProperty, value);
    }

    /// <summary>Gets or sets the width of the chart's right column as a <see cref="GridLength"/> value.</summary>
    public GridLength RightWidth
    {
        get => GetValue(RightWidthProperty);
        set => _ = SetValue(RightWidthProperty, value);
    }

    /// <summary>Gets or sets the width, in device-independent units (pixels), of the legend area.</summary>
    public double LegendWidth
    {
        get => GetValue(LegendWidthProperty);
        set => _ = SetValue(LegendWidthProperty, value);
    }

    /// <summary>Gets or sets the number of samples to use in calculations or data processing.</summary>
    public int NSamples
    {
        get => GetValue(NSamplesProperty);
        set => _ = SetValue(NSamplesProperty, value);
    }

    /// <summary>Gets or sets the frequency value used by the control.</summary>
    /// <remarks>The meaning and valid range of the frequency depend on how the control is used.
    /// Setting this property changes the frequency value that the control holds.</remarks>
    public int Frequency
    {
        get => GetValue(FrequencyProperty);
        set => _ = SetValue(FrequencyProperty, value);
    }

    /// <summary>Gets or sets the title text shown above the chart.</summary>
    /// <value>The title text. A single space hides the title.</value>
    public string TitleContent
    {
        get => GetValue(TitleProperty)!;
        set => _ = SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the position of the chart's series selector, also called its external legend.</summary>
    /// <remarks>The series selector is the list outside the plot that shows or hides each data feed.
    /// Changing this property moves the selector above or beside the chart. The left position hides the selector.
    /// The <see cref="LegendPosition"/> enumeration defines the available positions.</remarks>
    public LegendPosition LegendPosition
    {
        get => GetValue(LegendPositionProperty);
        set => _ = SetValue(LegendPositionProperty, value);
    }

    /// <summary>Gets or sets the observable streams of time-stamped scatter plot data, each with a Y-axis index.</summary>
    /// <remarks>Each observable in the collection sends tuples with an optional series name, optional X values,
    /// required Y values and an axis index. Use this property for scatter data that arrives or changes over time,
    /// such as in a real-time chart.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>
    > ScatterObservablesWithTimeStamp
    {
        get => GetValue(ScatterObservablesWithTimeStampProperty)!;
        set => _ = SetValue(ScatterObservablesWithTimeStampProperty, value);
    }

    /// <summary>Gets or sets the observable streams of time-stamped signal data, each with a Y-axis index.</summary>
    /// <remarks>Each observable in the collection sends tuples with a signal name, its values, a list of
    /// timestamps and an axis index. The name and the values may be null. Use this property to watch or draw several
    /// time-stamped signal streams at the same time.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>
    > SignalObservablesWithTimeStamp
    {
        get => GetValue(SignalObservablesWithTimeStampProperty)!;
        set => _ = SetValue(SignalObservablesWithTimeStampProperty, value);
    }

    /// <summary>Gets or sets the observable data streams for data logger plots, each with a Y-axis index and a limit on the points kept.</summary>
    /// <remarks>Each observable in the collection sends tuples with the series name, a list of data values,
    /// the axis index and the maximum number of points to keep. The name and the values may be null.
    /// Use this property to bind several data sources for real-time logging or charting.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>
    > DataLoggerObservablesWithPoints
    {
        get => GetValue(DataLoggerObservablesWithPointsProperty)!;
        set => _ = SetValue(DataLoggerObservablesWithPointsProperty, value);
    }

    /// <summary>Gets or sets one set of signal data with its timestamps and Y-axis index.</summary>
    /// <remarks>The tuple contains the signal name, its values, the matching timestamps and the axis index.
    /// The <see langword="Value"/> and <see langword="DateTime"/> lists may be null or empty, depending on the
    /// data source. Changing this property updates the signal data and may cause related events or screen updates.</remarks>
    public (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) DataWithTimeStamp
    {
        get => GetValue(DataWithTimeStampProperty)!;
        set => _ = SetValue(DataWithTimeStampProperty, value);
    }

    /// <summary>Gets or sets one signal's name, Y and X coordinate points and Y-axis index.</summary>
    /// <remarks>The tuple contains the signal name, a list of Y values, a list of X values and the index of the
    /// axis that the signal uses. A null Y list means the data is missing or not available. Changing this property
    /// updates the signal data with the new points.</remarks>
    public (string? Name, IList<double>? Y, IList<double> X, int Axis) SignalWithPoints
    {
        get => GetValue(SignalWithPointsProperty)!;
        set => _ = SetValue(SignalWithPointsProperty, value);
    }

    /// <summary>Gets or sets several signals, each with a name, Y values, X values and a Y-axis index.</summary>
    /// <remarks>Each tuple in the collection is a separate signal. The signal name may be null if the signal
    /// has no name. The Y and X lists of a signal must have the same length. The axis index chooses the axis that
    /// the signal uses. Setting this property updates the signal data and may cause related changes in the chart.</remarks>
    public IEnumerable<(string? Name, IList<double>? Y, IList<double> X, int Axis)> SignalsWithPoints
    {
        get => GetValue(SignalsWithPointsProperty)!;
        set => _ = SetValue(SignalsWithPointsProperty, value);
    }

    /// <summary>Gets or sets the observable streams of signal points.</summary>
    /// <remarks>Each observable in the collection sends tuples with a signal name, Y values, X values and an
    /// axis index. This property is typically used to bind several changing data sources to the chart.
    /// Changing the collection updates the subscriptions to the signal data.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>
    > SignalObservablesWithPoints
    {
        get => GetValue(SignalObservablesWithPointsProperty)!;
        set => _ = SetValue(SignalObservablesWithPointsProperty, value);
    }

    /// <summary>Gets or sets one scatter series: its name, X and Y coordinate lists and Y-axis index.</summary>
    /// <remarks>Setting this property updates the scatter plot with the new points and may change the data
    /// on screen. The X and Y lists must have the same number of items. The axis index must match an axis that the
    /// plot has.</remarks>
    public (string? Name, IList<double> X, IList<double> Y, int Axis) ScatterWithPoints
    {
        get => GetValue(ScatterWithPointsProperty)!;
        set => _ = SetValue(ScatterWithPointsProperty, value);
    }

    /// <summary>Gets or sets the names and label colors of the chart's Y axes.</summary>
    /// <remarks>The names are a list of strings. Each color is a hexadecimal color string. The name and the color
    /// at the same position describe one axis, which the chart adds on the right side. These axes replace the earlier
    /// Y axes. If the lists differ in length, the chart creates axes only for positions that have both a name and a color.
    /// The chart does not set up axes when either list is null or empty.</remarks>
    public (IList<string> YNames, IList<string> HexColors) YAxisName
    {
        get => GetValue(YAxisNameProperty)!;
        set => _ = SetValue(YAxisNameProperty, value);
    }

#if NET8_0_OR_GREATER
    /// <summary>Gets the chart objects shown in the chart's control menu.</summary>
    public QuaternaryList<ChartObjects> ControlMenu
    {
        get => GetValue(ControlMenuProperty)!;
        private set => SetValue(ControlMenuProperty, value);
    }
#else
    /// <summary>Gets the chart objects shown in the chart's control menu.</summary>
    public ReactiveList<ChartObjects> ControlMenu
    {
        get => GetValue(ControlMenuProperty)!;
        private set => SetValue(ControlMenuProperty, value);
    }
#endif

    /// <summary>Gets or sets the number of recent data points shown when the point limit is on.</summary>
    /// <value>A positive number of points. It applies when <see cref="UseFixedNumberOfPoints"/> is <see langword="true"/>.</value>
    public int NumberPointsPlotted
    {
        get => GetValue(NumberPointsPlottedProperty);
        set => _ = SetValue(NumberPointsPlottedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the chart draws a fixed number of data points.</summary>
    /// <remarks>When <see langword="true"/>, the chart shows only the most recent points, as set by
    /// <see cref="NumberPointsPlotted"/>, instead of all the history it keeps. This choice may affect speed and
    /// accuracy. When <see langword="false"/>, other factors may decide the number of points.</remarks>
    public bool UseFixedNumberOfPoints
    {
        get => GetValue(UseFixedNumberOfPointsProperty);
        set => _ = SetValue(UseFixedNumberOfPointsProperty, value);
    }

    /// <summary>Gives live data to the chart as the chosen plot type.</summary>
    /// <param name="source">The data record that matches <paramref name="type"/>, such as <see cref="ScatterPoints"/>. Other objects are ignored.</param>
    /// <param name="type">The plot type that the data is for. The method does nothing if the type and the record do not match.</param>
    public void AssignLiveChartData(object source, UserPlotType type)
    {
        var assignment = ResolveLiveChartDataAssignment(source, type);
        assignment?.Invoke();
    }

    /// <summary>Finds the action that gives live data to the chart for the chosen plot type.</summary>
    /// <param name="source">The data record to give to the chart.</param>
    /// <param name="type">The plot type that the data is for.</param>
    /// <returns>The action that applies the data, or <see langword="null"/> when the source does not match the plot type.</returns>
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

    /// <summary>Wraps observable XY signal series, each with a name and a Y-axis index, for the <see cref="UserPlotType.SignalEnumObsTicks"/> plot type.</summary>
    /// <param name="Data">The streams to plot. Each update holds an optional name, optional Y values, X values and an axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalEnumObsTicks: {ToString(),nq}")]
    public sealed record SignalEnumObsTicks(
        IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>> Data);

    /// <summary>Wraps named observable data streams, with axes and limits on the points kept, for the <see cref="UserPlotType.DataLoggerEnumObsPoints"/> plot type.</summary>
    /// <param name="Data">The streams to plot. Each update holds an optional name, optional values, an axis index and the maximum number of points to keep.</param>
    [System.Diagnostics.DebuggerDisplay("DataLoggerEnumObsPoints: {ToString(),nq}")]
    public sealed record DataLoggerEnumObsPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>> Data);

    /// <summary>Wraps one signal with its values, timestamps and Y-axis index, for the <see cref="UserPlotType.SignalXYTimestamp"/> plot type.</summary>
    /// <param name="Data">The optional name, optional signal values, timestamps and the axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYTimestamp: {ToString(),nq}")]
    public sealed record SignalXYTimestamp((string? Name, IList<double>? Value, IList<double> DateTime, int Axis) Data);

    /// <summary>Wraps one XY signal with an optional name and a Y-axis index, for the <see cref="UserPlotType.SignalXYPoints"/> plot type.</summary>
    /// <param name="Data">The optional name, optional Y values, X values and the axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYPoints: {ToString(),nq}")]
    public sealed record SignalXYPoints((string? Name, IList<double>? Y, IList<double> X, int Axis) Data);

    /// <summary>Wraps several named XY point series, each with a Y-axis index, for the <see cref="UserPlotType.SignalXYEnumPoints"/> plot type.</summary>
    /// <param name="Data">The series to plot. Each holds an optional name, optional Y values, X values and an axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYEnumPoints: {ToString(),nq}")]
    public sealed record SignalXYEnumPoints(
        IEnumerable<(string? Name, IList<double>? Y, IList<double> X, int Axis)> Data);

    /// <summary>Wraps named observable point streams for the <see cref="UserPlotType.StreamerEnumObsPoints"/> plot type.</summary>
    /// <param name="Data">The streams to plot. Each update holds an optional name, optional Y values, X values and an axis index.</param>
    [System.Diagnostics.DebuggerDisplay("StreamerEnumObsPoints: {ToString(),nq}")]
    public sealed record StreamerEnumObsPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>> Data);

    /// <summary>Wraps named observable scatter point streams, each with a Y-axis index, for the <see cref="UserPlotType.ScatterEnumObsPoints"/> plot type.</summary>
    /// <param name="Data">The streams to plot. Each update holds an optional name, optional X values, Y values and an axis index.</param>
    [System.Diagnostics.DebuggerDisplay("ScatterEnumObsPoints: {ToString(),nq}")]
    public sealed record ScatterEnumObsPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>> Data);

    /// <summary>Wraps one named set of scatter points with its Y-axis index, for the <see cref="UserPlotType.ScatterPoints"/> plot type.</summary>
    /// <param name="Data">The optional name, X coordinates, Y coordinates and the axis index.</param>
    [System.Diagnostics.DebuggerDisplay("ScatterPoints: {ToString(),nq}")]
    public sealed record ScatterPoints((string? Name, IList<double> X, IList<double> Y, int Axis) Data);
}
