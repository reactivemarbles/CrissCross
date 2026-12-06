// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>The data and display properties of the live chart control.</summary>
/// <seealso cref="UserControl" />
/// <seealso cref="System.Windows.Markup.IComponentConnector" />
public partial class LiveChart
{
    /// <summary>Gets or sets the observable streams of named Y values.</summary>
    /// <remarks>Each <see cref="IObservable{T}"/> in the collection sends pairs of a name and a value. The streams can feed data binding or live
    /// chart updates. The property can hold several data series.</remarks>
    [Description("Gets or sets the Observables")]
    [Category("AICS Y Axis")]
    public IEnumerable<IObservable<(string Name, double Value)>> Observables
    {
        get => (IEnumerable<IObservable<(string Name, double Value)>>)GetValue(ObservablesProperty);
        set => SetValue(ObservablesProperty, value);
    }

    /// <summary>Gets or sets the reactive data sources that this chart shows.</summary>
    /// <remarks>A new value closes the current connection, clears the chart and connects the new sources. The chart also turns on data following and
    /// automatic scaling, and turns off pointer values. A <see langword="null"/> value only closes the connection. The chart also closes it when the
    /// control unloads.</remarks>
    public IEnumerable<IReactivePlotSource>? ReactivePlotSources
    {
        get => (IEnumerable<IReactivePlotSource>?)GetValue(ReactivePlotSourcesProperty);
        set => SetValue(ReactivePlotSourcesProperty, value);
    }

    /// <summary>Gets or sets the width of the right column as a <see cref="GridLength"/> value.</summary>
    /// <value>The width of the right column. The default is a length of 0.</value>
    public GridLength RightWidth
    {
        get => (GridLength)GetValue(RightWidthProperty);
        set => SetValue(RightWidthProperty, value);
    }

    /// <summary>Gets or sets the width, in device-independent units (pixels), of the legend area.</summary>
    public double LegendWidth
    {
        get => (double)GetValue(LegendWidthProperty);
        set => SetValue(LegendWidthProperty, value);
    }

    /// <summary>Gets or sets the number of samples for each streaming series.</summary>
    /// <value>The sample count. The default is 2024. The value must not be negative when the chart creates streaming series.</value>
    /// <remarks>The chart reads this value when it creates series from <see cref="SignalObservablesWithPoints"/> or from streaming data passed to
    /// <see cref="AssignLiveChartData"/>. A later change does not rebuild those series.</remarks>
    public int NSamples
    {
        get => (int)GetValue(NSamplesProperty);
        set => SetValue(NSamplesProperty, value);
    }

    /// <summary>Gets or sets the sampling frequency for streaming series.</summary>
    /// <value>The sampling frequency. The default is 32,000.</value>
    /// <remarks>The chart reads this value when it creates series from <see cref="SignalObservablesWithPoints"/> or from streaming data passed to
    /// <see cref="AssignLiveChartData"/>. A later change does not rebuild those series.</remarks>
    public int Frequency
    {
        get => (int)GetValue(FrequencyProperty);
        set => SetValue(FrequencyProperty, value);
    }

    /// <summary>Gets or sets the text shown in the title area of the chart.</summary>
    /// <value>The title text. The default is a single space, which hides the title.</value>
    public string TitleContent
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the position of the legend within the chart.</summary>
    /// <remarks>A change moves the legend. The <see cref="LegendPosition"/> enumeration lists the positions. The legend shows at the top or on the
    /// right. Other values hide both.</remarks>
    public LegendPosition LegendPosition
    {
        get => (LegendPosition)GetValue(LegendPositionProperty);
        set => SetValue(LegendPositionProperty, value);
    }

    /// <summary>Gets or sets the observable streams of scatter plot points.</summary>
    /// <remarks>Each stream sends an optional series name, optional X values, required Y values and a Y-axis index. Use the property when scatter
    /// data arrives over time. The setter creates the scatter series, turns on data following and automatic scaling, and turns off pointer
    /// values. A XAML binding or direct SetValue call does not run these steps.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>
    > ScatterObservablesWithTimeStamp
    {
        get =>
            (IEnumerable<IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>>)
                GetValue(ScatterObservablesWithTimeStampProperty);
        set
        {
            SetValue(ScatterObservablesWithTimeStampProperty, value);
            ChangeScatterObserver();
        }
    }

    /// <summary>Gets or sets the observable streams of time-stamped signal data.</summary>
    /// <remarks>Each stream sends an optional signal name, optional Y values, a list of time stamps and a Y-axis index. Use the property to watch
    /// several time-stamped signals at once. The setter creates the signal series, turns on data following and automatic scaling, and turns off
    /// pointer values. A XAML binding or direct SetValue call does not run these steps.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>
    > SignalObservablesWithTimeStamp
    {
        get =>
            (IEnumerable<IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>>)
                GetValue(SignalObservablesWithTimeStampProperty);
        set
        {
            SetValue(SignalObservablesWithTimeStampProperty, value);
            ChangeSignalObserver();
        }
    }

    /// <summary>Gets or sets the observable streams for data logger series.</summary>
    /// <remarks>A data logger is a series that adds new values to the ones it holds. Each stream sends an optional series name, optional data
    /// values, a Y-axis index and the maximum number of points to keep. The setter creates the series, turns on data following and automatic
    /// scaling, and turns off pointer values. A XAML binding or direct SetValue call does not run these steps.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>
    > DataLoggerObservablesWithPoints
    {
        get =>
            (IEnumerable<IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>>)
                GetValue(DataLoggerObservablesWithPointsProperty);
        set
        {
            SetValue(DataLoggerObservablesWithPointsProperty, value);
            ChangeDataLoggerObserver();
        }
    }

    /// <summary>Gets or sets one signal with its time stamps and Y axis.</summary>
    /// <remarks>The value holds the signal name, its Y values, the matching time stamps and the Y-axis index. The name and the <c>Value</c> list
    /// may be <see langword="null"/>. The <c>Value</c> and <c>DateTime</c> lists may be empty, depending on the data source. The setter draws the
    /// signal, turns on data following and automatic scaling, and turns off pointer values. A XAML binding or direct SetValue call does not run
    /// these steps.</remarks>
    public (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) DataWithTimeStamp
    {
        get =>
            ((string? Name, IList<double>? Value, IList<double> DateTime, int Axis))GetValue(DataWithTimeStampProperty);
        set
        {
            SetValue(DataWithTimeStampProperty, value);
            ChangeSignalData();
        }
    }

    /// <summary>Gets or sets the name, points and Y axis of one signal.</summary>
    /// <remarks>The value holds the signal name, a list of Y values, a list of X values and the index of the Y axis for the signal. A
    /// <see langword="null"/> Y list means that the data is missing. The setter draws the points, turns on data following and automatic scaling,
    /// and turns off pointer values. A XAML binding or direct SetValue call does not run these steps.</remarks>
    public (string? Name, IList<double>? Y, IList<double> X, int Axis) SignalWithPoints
    {
        get => ((string? Name, IList<double>? Y, IList<double> X, int Axis))GetValue(SignalWithPointsProperty);
        set
        {
            SetValue(SignalWithPointsProperty, value);
            ChangeSignalDataWithPoints();
        }
    }

    /// <summary>Gets or sets the points for several signals.</summary>
    /// <remarks>Each item is one signal with a name, Y values, X values and a Y-axis index. The name is <see langword="null"/> for a signal with no
    /// name. The Y and X lists of each signal must have the same length. The setter draws the signals, turns on data following and automatic
    /// scaling, and turns off pointer values. A XAML binding or direct SetValue call does not run these steps.</remarks>
    public IEnumerable<(string? Name, IList<double>? Y, IList<double> X, int Axis)> SignalsWithPoints
    {
        get =>
            (IEnumerable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>)
                GetValue(SignalsWithPointsProperty);
        set
        {
            SetValue(SignalsWithPointsProperty, value);
            ChangeSignalsDataWithPoints();
        }
    }

    /// <summary>Gets or sets the observable streams of signal points for streaming series.</summary>
    /// <exception cref="OverflowException">The setter runs while <see cref="NSamples"/> is negative.</exception>
    /// <remarks>Each stream sends a signal name, Y values, X values and a Y-axis index. Use the property to show several live sources. The setter
    /// creates the streaming series with <see cref="Frequency"/> and <see cref="NSamples"/>. It also turns on data following and automatic scaling,
    /// and turns off pointer values. A XAML binding or direct SetValue call does not run these steps.</remarks>
    public IEnumerable<
        IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>
    > SignalObservablesWithPoints
    {
        get =>
            (IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>>)
                GetValue(SignalObservablesWithPointsProperty);
        set
        {
            SetValue(SignalObservablesWithPointsProperty, value);
            ChangeSignalDataObserverWithPoints();
        }
    }

    /// <summary>Gets or sets the data points and Y axis for one scatter plot.</summary>
    /// <remarks>The value holds the series name, a list of X coordinates, a list of Y coordinates and a Y-axis index. The X and Y lists must have
    /// the same number of items. The axis index must match a Y axis on the chart. The setter draws the points, turns on data following and
    /// automatic scaling, and turns off pointer values. A XAML binding or direct SetValue call does not run these steps.</remarks>
    public (string? Name, IList<double> X, IList<double> Y, int Axis) ScatterWithPoints
    {
        get => ((string? Name, IList<double> X, IList<double> Y, int Axis))GetValue(ScatterWithPointsProperty);
        set
        {
            SetValue(ScatterWithPointsProperty, value);
            ChangeScatterDataWithPoints();
        }
    }

    /// <summary>Gets or sets the Y-axis names of the chart and their colors.</summary>
    /// <remarks>Give the names as a list of strings and the colors as a list of hexadecimal color strings. Keep both lists in the same order. The
    /// chart creates one axis on the right for each pair. It ignores extra names or colors when the list lengths differ. The axes do not change if
    /// either list is <see langword="null"/> or empty. A new value also reconnects any <see cref="ReactivePlotSources"/>.</remarks>
    public (IList<string> YNames, IList<string> HexColors) YAxisName
    {
        get => ((IList<string> YNames, IList<string> HexColors))GetValue(YAxisNameProperty);
        set => SetValue(YAxisNameProperty, value);
    }

#if NET8_0_OR_GREATER
    /// <summary>Gets the collection of chart objects shown in the control menu.</summary>
    /// <value>The menu objects, or <see langword="null"/> if the control has not assigned a collection.</value>
    public QuaternaryList<ChartObjects> ControlMenu
    {
        get => (QuaternaryList<ChartObjects>)GetValue(ControlMenuProperty);
        private set => SetValue(ControlMenuProperty, value);
    }
#else
    /// <summary>Gets the collection of chart objects shown in the control menu.</summary>
    /// <value>The menu objects, or <see langword="null"/> if the control has not assigned a collection.</value>
    public ReactiveList<ChartObjects> ControlMenu
    {
        get => (ReactiveList<ChartObjects>)GetValue(ControlMenuProperty);
        private set => SetValue(ControlMenuProperty, value);
    }
#endif

    /// <summary>Gets or sets the number of recent data points that the chart shows.</summary>
    /// <value>The point count. The default is 600. The limit applies when <see cref="UseFixedNumberOfPoints"/> is <see langword="true"/>.</value>
    public int NumberPointsPlotted
    {
        get => (int)GetValue(NumberPointsPlottedProperty);
        set => SetValue(NumberPointsPlottedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the chart draws a fixed number of points. The default is <see langword="false"/>.</summary>
    /// <remarks>When <see langword="true"/>, the chart shows the number of recent points in <see cref="NumberPointsPlotted"/>. This may affect
    /// performance and the detail on screen. When <see langword="false"/>, the point count can vary with the data and the series settings.</remarks>
    public bool UseFixedNumberOfPoints
    {
        get => (bool)GetValue(UseFixedNumberOfPointsProperty);
        set => SetValue(UseFixedNumberOfPointsProperty, value);
    }

    /// <summary>Shows the supplied data on the chart as the selected plot type.</summary>
    /// <param name="source">The data record that matches <paramref name="type"/>, for example <see cref="ScatterPoints"/> for
    /// <see cref="UserPlotType.ScatterPoints"/>.</param>
    /// <param name="type">The plot type to create.</param>
    /// <exception cref="OverflowException">Streaming data is assigned while <see cref="NSamples"/> is negative.</exception>
    /// <remarks>The call does nothing if <paramref name="source"/> is <see langword="null"/> or does not match <paramref name="type"/>. A matching
    /// call turns on data following and automatic scaling, and turns off pointer values. It does not change the chart's data properties.</remarks>
    public void AssignLiveChartData(object source, UserPlotType type)
    {
        var assignment = ResolveLiveChartDataAssignment(source, type);
        assignment?.Invoke();
    }

    /// <summary>Finds the action that shows the data as the selected plot type.</summary>
    /// <param name="source">The data record to show.</param>
    /// <param name="type">The plot type to create.</param>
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

    /// <summary>Holds observable streams of named XY signal data, each with a Y axis.</summary>
    /// <param name="Data">The streams. Each sends an optional name, optional Y values, X values and a Y-axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalEnumObsTicks: {ToString(),nq}")]
    public sealed record SignalEnumObsTicks(
        IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>> Data);

    /// <summary>Holds observable streams for data logger series, each with a Y axis and a point limit.</summary>
    /// <param name="Data">The streams. Each sends an optional name, optional values, a Y-axis index and the maximum number of points to keep.</param>
    [System.Diagnostics.DebuggerDisplay("DataLoggerEnumObsPoints: {ToString(),nq}")]
    public sealed record DataLoggerEnumObsPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>> Data);

    /// <summary>Holds one signal with Y values, time stamps for the X axis and a Y axis.</summary>
    /// <param name="Data">The optional signal name, optional Y values, time stamps and Y-axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYTimestamp: {ToString(),nq}")]
    public sealed record SignalXYTimestamp((string? Name, IList<double>? Value, IList<double> DateTime, int Axis) Data);

    /// <summary>Holds the XY points of one signal, with an optional name and a Y axis.</summary>
    /// <param name="Data">The optional signal name, optional Y values, X values and Y-axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYPoints: {ToString(),nq}")]
    public sealed record SignalXYPoints((string? Name, IList<double>? Y, IList<double> X, int Axis) Data);

    /// <summary>Holds the XY points of several named signals, each with a Y axis.</summary>
    /// <param name="Data">The signals. Each has an optional name, optional Y values, X values and a Y-axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYEnumPoints: {ToString(),nq}")]
    public sealed record SignalXYEnumPoints(
        IEnumerable<(string? Name, IList<double>? Y, IList<double> X, int Axis)> Data);

    /// <summary>Holds observable streams of named point data for streaming series.</summary>
    /// <param name="Data">The streams. Each sends an optional name, optional Y values, X values and a Y-axis index.</param>
    [System.Diagnostics.DebuggerDisplay("StreamerEnumObsPoints: {ToString(),nq}")]
    public sealed record StreamerEnumObsPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>> Data);

    /// <summary>Holds observable streams of named scatter points, each with a Y axis.</summary>
    /// <param name="Data">The streams. Each sends an optional name, optional X values, Y values and a Y-axis index.</param>
    [System.Diagnostics.DebuggerDisplay("ScatterEnumObsPoints: {ToString(),nq}")]
    public sealed record ScatterEnumObsPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>> Data);

    /// <summary>Holds the points of one named scatter series, with its coordinates and Y axis.</summary>
    /// <param name="Data">The optional series name, X values, Y values and Y-axis index.</param>
    [System.Diagnostics.DebuggerDisplay("ScatterPoints: {ToString(),nq}")]
    public sealed record ScatterPoints((string? Name, IList<double> X, IList<double> Y, int Axis) Data);
}
