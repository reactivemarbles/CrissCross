// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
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

/// <summary>A Windows Presentation Foundation (WPF) chart control that shows live data, with settings for axes, legends and display.</summary>
/// <remarks>Use LiveChart when data changes often and must be shown as it arrives. Examples are signal monitoring, data logging and observable
/// streams. Dependency properties set the chart's appearance, data sources and behaviour. The chart supports several data series, Y-axis labels
/// and a choice of legend position. A reactive data source can update the chart while it is shown.</remarks>
public partial class LiveChart
{
    /// <summary>Identifies the <see cref="UseFixedNumberOfPoints"/> dependency property, which limits the chart to a fixed number of recent points.</summary>
    /// <remarks>Use this field with the WPF property system, for example with SetValue or GetValue. The default value is
    /// <see langword="false"/>.</remarks>
    public static readonly DependencyProperty UseFixedNumberOfPointsProperty = DependencyProperty.Register(
        nameof(UseFixedNumberOfPoints),
        typeof(bool),
        typeof(LiveChart),
        new(false, new(UseFixedNumberOfPointsCallback)));

    /// <summary>Identifies the <see cref="NumberPointsPlotted"/> dependency property, which sets how many recent data points the chart shows.</summary>
    /// <remarks>Use this field for data binding or property metadata operations. The default value is 600. The limit applies when
    /// <see cref="UseFixedNumberOfPoints"/> is <see langword="true"/>.</remarks>
    public static readonly DependencyProperty NumberPointsPlottedProperty = DependencyProperty.Register(
        nameof(NumberPointsPlotted),
        typeof(int),
        typeof(LiveChart),
        new(600, new(NumberPointsPlottedCallback)));

    /// <summary>Identifies the <see cref="TitleContent"/> dependency property, which holds the chart title.</summary>
    /// <remarks>Use this field to set the chart title in XAML, or with methods such as SetValue or GetValue. The default value is a single space
    /// character. A title of exactly one space hides the title.</remarks>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(TitleContent),
        typeof(string),
        typeof(LiveChart),
        new(" ", new(TitleCallback)));

    /// <summary>Identifies the <see cref="LegendPosition"/> dependency property, which sets where the chart shows its series selector legend.</summary>
    /// <remarks>Use this field in property system operations, such as data binding or styling. The default value is LegendPosition.Top.</remarks>
    public static readonly DependencyProperty LegendPositionProperty = DependencyProperty.Register(
        nameof(LegendPosition),
        typeof(LegendPosition),
        typeof(LiveChart),
        new(LegendPosition.Top, new(LegendPositionCallback)));

    /// <summary>Identifies the <see cref="RightWidth"/> dependency property, which holds the width of the right panel.</summary>
    /// <remarks>Use this field to get or set the width of the right panel in XAML or code. A change to the value may update the control's layout.
    /// The default value is a GridLength of 0.</remarks>
    public static readonly DependencyProperty RightWidthProperty = DependencyProperty.Register(
        nameof(RightWidth),
        typeof(GridLength),
        typeof(LiveChart),
        new(new GridLength(0), new(RightWidthCallback)));

    /// <summary>Identifies the <see cref="LegendWidth"/> dependency property, which sets the width of the legend on the right of the chart.</summary>
    /// <remarks>Use this field in property system operations, such as data binding or styling in XAML. Methods that need a DependencyProperty
    /// identifier take this field.</remarks>
    public static readonly DependencyProperty LegendWidthProperty = DependencyProperty.Register(
        nameof(LegendWidth),
        typeof(double),
        typeof(LiveChart),
        new(new(LegendWidthCallback)));

    /// <summary>Identifies the <see cref="NSamples"/> dependency property, which sets the sample count for streaming series.</summary>
    /// <remarks>Use this field in property system operations, such as data binding or property metadata configuration. The default value is
    /// 2024.</remarks>
    public static readonly DependencyProperty NSamplesProperty = DependencyProperty.Register(
        nameof(NSamples),
        typeof(int),
        typeof(LiveChart),
        new(2024, new(NSamplesCallback)));

    /// <summary>Identifies the <see cref="Frequency"/> dependency property, which sets the sampling frequency for streaming series.</summary>
    /// <remarks>Use this field in property system operations, such as data binding or property metadata overrides. The default value is 32,000.
    /// The chart reads the value when it creates streaming series.</remarks>
    public static readonly DependencyProperty FrequencyProperty = DependencyProperty.Register(
        nameof(Frequency),
        typeof(int),
        typeof(LiveChart),
        new(32_000, new(FrequencyCallback)));

    /// <summary>Identifies the <see cref="Observables"/> dependency property, which holds a collection of observable data series.</summary>
    /// <remarks>The value is a collection of <see cref="IObservable{T}"/> streams. Each stream sends pairs of a series name and a
    /// <see cref="double"/> value. Set or bind the property in XAML or code.</remarks>
    public static readonly DependencyProperty ObservablesProperty = DependencyProperty.Register(
        nameof(Observables),
        typeof(IEnumerable<IObservable<(string Name, double Value)>>),
        typeof(LiveChart));

    /// <summary>Identifies the <see cref="ReactivePlotSources"/> dependency property, which holds the reactive data sources for the chart.</summary>
    /// <remarks>A new value closes the current connection and connects the new sources. A <see langword="null"/> value only closes the connection.
    /// The default value is <see langword="null"/>.</remarks>
    public static readonly DependencyProperty ReactivePlotSourcesProperty = DependencyProperty.Register(
        nameof(ReactivePlotSources),
        typeof(IEnumerable<IReactivePlotSource>),
        typeof(LiveChart),
        new(null, new(ReactivePlotSourcesCallback)));

    /// <summary>Identifies the <see cref="SignalObservablesWithTimeStamp"/> dependency property, which holds streams of time-stamped signal data.</summary>
    /// <remarks>Each stream sends an optional signal name, optional Y values, time stamps for the X axis and a Y-axis index. Use the property to
    /// show live or past signal data. The chart redraws the series when code calls the property setter. A direct SetValue call or a XAML binding
    /// stores the value without that redraw.</remarks>
    public static readonly DependencyProperty SignalObservablesWithTimeStampProperty = DependencyProperty.Register(
        nameof(SignalObservablesWithTimeStamp),
        typeof(IEnumerable<IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>>),
        typeof(LiveChart));

    /// <summary>Identifies the <see cref="DataLoggerObservablesWithPoints"/> dependency property, which holds streams of data logger points.</summary>
    /// <remarks>Each stream sends an optional series name, optional data values, a Y-axis index and the maximum number of points. A data logger is
    /// a series that adds new values to the ones it holds. The chart redraws the series when code calls the property setter. A direct SetValue call
    /// or a XAML binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty DataLoggerObservablesWithPointsProperty = DependencyProperty.Register(
        nameof(DataLoggerObservablesWithPoints),
        typeof(IEnumerable<IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>>),
        typeof(LiveChart));

    /// <summary>Identifies the <see cref="DataWithTimeStamp"/> dependency property, which holds one time-stamped signal.</summary>
    /// <remarks>The value has four parts. They are an optional signal name, optional Y values, time stamps for the X axis and a Y-axis index.
    /// The field supports data binding, styling and animation. The chart redraws the signal when code calls the property setter. A direct SetValue
    /// call or a XAML binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty DataWithTimeStampProperty = DependencyProperty.Register(
        nameof(DataWithTimeStamp),
        typeof((string? Name, IList<double>? Value, IList<double> DateTime, int Axis)),
        typeof(LiveChart));

    /// <summary>Identifies the <see cref="SignalWithPoints"/> dependency property, which holds the name, points and Y axis of one signal.</summary>
    /// <remarks>The value has an optional signal name, an optional list of Y coordinates, a list of X coordinates and a Y-axis index. The field
    /// supports data binding and styling. The chart redraws the signal when code calls the property setter. A direct SetValue call or a XAML
    /// binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty SignalWithPointsProperty = DependencyProperty.Register(
        nameof(SignalWithPoints),
        typeof((string? Name, IList<double>? Value, IList<double> DateTime, int Axis)),
        typeof(LiveChart));

    /// <summary>Identifies the <see cref="SignalsWithPoints"/> dependency property, which holds the points for several signals.</summary>
    /// <remarks>Each item has an optional signal name, optional Y values, X values and a Y-axis index. The chart redraws the signals when code
    /// calls the property setter. A direct SetValue call or a XAML binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty SignalsWithPointsProperty = DependencyProperty.Register(
        nameof(SignalsWithPoints),
        typeof(IEnumerable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>),
        typeof(LiveChart));

    /// <summary>Identifies the <see cref="SignalObservablesWithPoints"/> dependency property, which holds streams of signal points.</summary>
    /// <remarks>The value is a collection of <see cref="IObservable{T}"/> streams. Each stream sends an optional series name, optional Y values,
    /// X values and a Y-axis index. The chart shows them as streaming series when code calls the property setter. A direct SetValue call or a XAML
    /// binding stores the value without that update.</remarks>
    public static readonly DependencyProperty SignalObservablesWithPointsProperty = DependencyProperty.Register(
        nameof(SignalObservablesWithPoints),
        typeof(IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>>),
        typeof(LiveChart));

    /// <summary>Identifies the <see cref="ScatterObservablesWithTimeStamp"/> dependency property, which holds streams of scatter plot points.</summary>
    /// <remarks>The value is a collection of <see cref="IObservable{T}"/> streams. Each stream sends (string?, IList{double}?, IList{double}, int).
    /// The parts are an optional series name, optional X values, required Y values and a Y-axis index. The chart redraws the series when code calls
    /// the property setter. A direct SetValue call or a XAML binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty ScatterObservablesWithTimeStampProperty = DependencyProperty.Register(
        nameof(ScatterObservablesWithTimeStamp),
        typeof(IEnumerable<IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>>),
        typeof(LiveChart));

    /// <summary>Identifies the <see cref="ScatterWithPoints"/> dependency property, which holds the data points for one scatter plot.</summary>
    /// <remarks>The value has an optional series name, a list of X coordinates, a list of Y coordinates and a Y-axis index. The chart redraws the
    /// scatter plot when code calls the property setter. A direct SetValue call or a XAML binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty ScatterWithPointsProperty = DependencyProperty.Register(
        nameof(ScatterWithPoints),
        typeof((string? Name, IList<double>? X, IList<double> Y, int Axis)),
        typeof(LiveChart));

    /// <summary>Identifies the <see cref="YAxisName"/> dependency property, which holds the Y-axis names and their colors.</summary>
    /// <remarks>The value is a pair of string lists: axis names and hexadecimal colors. The field supports data binding and styling in XAML. A new
    /// value rebuilds the Y axes if both lists have items. It also reconnects any reactive plot sources.</remarks>
    public static readonly DependencyProperty YAxisNameProperty = DependencyProperty.Register(
        nameof(YAxisName),
        typeof((IList<string> YNames, IList<string> HexColors)),
        typeof(LiveChart),
        new(
            default((IList<string> YNames, IList<string> HexColors)),
            new(static (d, _) => YAxisNameCallback(d))));

    /// <summary>Identifies the <see cref="ControlMenu"/> dependency property, which holds the chart objects for the control menu.</summary>
    /// <remarks>Use this field with the WPF property system, such as for data binding, styling or animation in XAML. To read the value in code, use
    /// the <see cref="ControlMenu"/> property on LiveChart. Only the control can set that property.</remarks>
#if NET8_0_OR_GREATER
    public static readonly DependencyProperty ControlMenuProperty = DependencyProperty.Register(
        nameof(ControlMenu),
        typeof(QuaternaryList<ChartObjects>),
        typeof(LiveChart));
#else
    public static readonly DependencyProperty ControlMenuProperty = DependencyProperty.Register(
        nameof(ControlMenu),
        typeof(ReactiveList<ChartObjects>),
        typeof(LiveChart));
#endif

    /// <summary>Handles a change to the right panel width of a LiveChart.</summary>
    /// <param name="d">The object whose property changed.</param>
    /// <param name="e">The old and new property values.</param>
    /// <remarks>This is the property changed callback for <see cref="RightWidthProperty"/>. It does nothing if <paramref name="d"/> is not a
    /// LiveChart or the new value is not a GridLength.</remarks>
    private static void RightWidthCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not LiveChart livechart || e.NewValue is not GridLength gridLength)
        {
            return;
        }

        livechart.ApplyRightWidth(gridLength);
    }

    /// <summary>Reconnects the chart when the reactive plot sources change.</summary>
    /// <param name="d">The object whose property changed. Nothing happens if it is not a LiveChart.</param>
    /// <param name="e">The old and new source collections.</param>
    private static void ReactivePlotSourcesCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not LiveChart livechart)
        {
            return;
        }

        livechart.ApplyReactivePlotSources(e.NewValue as IEnumerable<IReactivePlotSource>);
    }

    /// <summary>Rebuilds the Y axes and then reconnects the reactive plot sources.</summary>
    /// <param name="d">The object whose property changed. Nothing happens if it is not a LiveChart.</param>
    private static void YAxisNameCallback(DependencyObject d)
    {
        if (d is not LiveChart livechart)
        {
            return;
        }

        livechart.YAxisSetup();
        livechart.RefreshReactivePlotSources();
    }

    /// <summary>Updates the width of the chart's right legend.</summary>
    /// <param name="d">The object whose property changed. Nothing happens if it is not a LiveChart.</param>
    /// <param name="e">The old and new widths. Nothing happens if the new value is not a <see cref="double"/>.</param>
    private static void LegendWidthCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not LiveChart livechart || e.NewValue is not double gridLength)
        {
            return;
        }

        livechart.ApplyLegendWidth(gridLength);
    }

    /// <summary>Handles a change to the sample count of a LiveChart.</summary>
    /// <param name="d">The object whose property changed.</param>
    /// <param name="e">The old and new sample counts.</param>
    /// <remarks>This is the property changed callback for <see cref="NSamplesProperty"/>. It does nothing if <paramref name="d"/> is not a
    /// LiveChart or the new value is not an integer.</remarks>
    private static void NSamplesCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not LiveChart livechart || e.NewValue is not int sampleCount)
        {
            return;
        }

        livechart.ApplySampleCount(sampleCount);
    }

    /// <summary>Handles a change to the sampling frequency of a LiveChart.</summary>
    /// <param name="d">The object whose property changed.</param>
    /// <param name="e">The old and new frequencies.</param>
    /// <remarks>This is the property changed callback for <see cref="FrequencyProperty"/>. It does nothing if <paramref name="d"/> is not a
    /// LiveChart or the new value is not an integer.</remarks>
    private static void FrequencyCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not LiveChart livechart || e.NewValue is not int frequency)
        {
            return;
        }

        livechart.ApplyFrequency(frequency);
    }

    /// <summary>Updates the plotted-point count on the chart and its view model.</summary>
    /// <param name="d">The object whose property changed. Nothing happens if it is not a LiveChart.</param>
    /// <param name="e">The old and new point counts. Nothing happens if the new value is not an integer.</param>
    private static void NumberPointsPlottedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not LiveChart livechart || e.NewValue is not int numberOfSamples)
        {
            return;
        }

        livechart.ApplyNumberPointsPlotted(numberOfSamples);
    }

    /// <summary>Copies a changed chart title to the view model of the LiveChart.</summary>
    /// <param name="d">The object whose title changed. It must be a LiveChart.</param>
    /// <param name="e">The old and new titles.</param>
    /// <remarks>This is the property changed callback for <see cref="TitleProperty"/>. It does nothing if <paramref name="d"/> is not a LiveChart
    /// or the new value is not a string.</remarks>
    private static void TitleCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not LiveChart livechart || e.NewValue is not string title)
        {
            return;
        }

        livechart.ApplyTitle(title);
    }

    /// <summary>Copies a changed legend position to the view model of the LiveChart.</summary>
    /// <param name="d">The object whose property changed. Nothing happens if it is not a LiveChart.</param>
    /// <param name="e">The old and new positions. Nothing happens if the new value is not a legend position.</param>
    private static void LegendPositionCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not LiveChart livechart || e.NewValue is not LegendPosition position)
        {
            return;
        }

        livechart.ApplyLegendPosition(position);
    }

    /// <summary>Copies a changed fixed point count setting to the LiveChart and its view model.</summary>
    /// <param name="d">The object whose property changed.</param>
    /// <param name="e">The old and new settings.</param>
    /// <remarks>This is the property changed callback for <see cref="UseFixedNumberOfPointsProperty"/>. It does nothing if <paramref name="d"/> is
    /// not a LiveChart or the new value is not a <see cref="bool"/>.</remarks>
    private static void UseFixedNumberOfPointsCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not LiveChart livechart || e.NewValue is not bool fixedNumberOfSamples)
        {
            return;
        }

        livechart.ApplyUseFixedNumberOfPoints(fixedNumberOfSamples);
    }

    /// <summary>Applies the right panel width.</summary>
    /// <param name="gridLength">The right panel width.</param>
    private void ApplyRightWidth(GridLength gridLength) => RightWidth = gridLength;

    /// <summary>Applies the reactive plot sources.</summary>
    /// <param name="sources">The sources to bind.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ApplyReactivePlotSources(IEnumerable<IReactivePlotSource>? sources) =>
        ChangeReactivePlotSources(sources);

    /// <summary>Refreshes reactive plot sources after axis metadata changes.</summary>
    private void RefreshReactivePlotSources()
    {
        if (ReactivePlotSources is null)
        {
            return;
        }

        ChangeReactivePlotSources(ReactivePlotSources);
    }

    /// <summary>Applies the legend width.</summary>
    /// <param name="gridLength">The legend width.</param>
    private void ApplyLegendWidth(double gridLength) => RightLegend.Width = gridLength;

    /// <summary>Applies the sample count.</summary>
    /// <param name="sampleCount">The sample count.</param>
    private void ApplySampleCount(int sampleCount) => NSamples = sampleCount;

    /// <summary>Applies the chart frequency.</summary>
    /// <param name="frequency">The chart frequency.</param>
    private void ApplyFrequency(int frequency) => Frequency = frequency;

    /// <summary>Applies the plotted point count.</summary>
    /// <param name="numberOfSamples">The plotted point count.</param>
    private void ApplyNumberPointsPlotted(int numberOfSamples)
    {
        NumberPointsPlotted = numberOfSamples;
        ViewModel?.NumberPointsPlotted = numberOfSamples;
    }

    /// <summary>Applies the chart title.</summary>
    /// <param name="title">The chart title.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ApplyTitle(string title) => ViewModel?.Title = title;

    /// <summary>Applies the legend position.</summary>
    /// <param name="position">The legend position.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ApplyLegendPosition(LegendPosition position) => ViewModel?.LegendPosition = position;

    /// <summary>Sets whether the chart and its view model show a fixed number of points.</summary>
    /// <param name="fixedNumberOfSamples"><see langword="true"/> to show a fixed number of points; otherwise, <see langword="false"/>.</param>
    private void ApplyUseFixedNumberOfPoints(bool fixedNumberOfSamples)
    {
        UseFixedNumberOfPoints = fixedNumberOfSamples;
        ViewModel?.UseFixedNumberOfPoints = fixedNumberOfSamples;
    }
}
