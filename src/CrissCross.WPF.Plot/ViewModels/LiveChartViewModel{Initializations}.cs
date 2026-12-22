// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using System.Windows.Input;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot;
using ReactiveUI.SourceGenerators;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>
/// Provides functionality for managing and initializing live chart plot lines, axes, and control menus in a reactive
/// charting environment.
/// </summary>
/// <remarks>This class supports dynamic creation and configuration of various plot types, including signal,
/// scatter, and data logger plots, with flexible axis assignment and control menu management. It is intended for use on
/// Windows 10 version 19041 or later, as indicated by the platform requirement. Thread safety and UI update
/// considerations depend on the underlying RxObject and charting components.</remarks>
[SupportedOSPlatform("windows")]
public partial class LiveChartViewModel : RxObject
{
    /// <summary>The maximum number of generic plot lines.</summary>
    private const int MaximumGenericPlotLineCount = 16;

    /// <summary>The line width used for scatter points.</summary>
    private const float ScatterPointLineWidth = 0.3F;

    /// <summary>Whether the X axis shows dates and times.</summary>
    [Reactive]
    private bool _isXAxisDateTime;

    /// <summary>The number of points to show. A change is passed to every plot line.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether to limit plot lines to a fixed number of points. A change is passed to every plot line.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Clears the chart and creates up to 16 plot lines from the data. It gives each line a Y axis
    /// and sets up the X axis for dates and times or for numbers. Items after the first 16 are ignored.</summary>
    /// <typeparam name="T">The type of one data item.</typeparam>
    /// <param name="data">The data items. Each item produces one plot line.</param>
    /// <param name="getYAxis">A function that returns the zero-based Y-axis index of an item, as an <see cref="int"/> or a stream of integers.
    /// Any other result selects the first axis. It must not be null.</param>
    /// <param name="createPlotUI">A function that creates the series object for an item. It must return a <see cref="SignalUI"/>,
    /// <see cref="ScatterUI"/>, <see cref="DataLoggerUI"/>, <see cref="SignalXY_UI"/> or <see cref="StreamerUI"/>.</param>
    /// <param name="isXAxisDateTime">Whether the X-axis values are date/time values; <see langword="false"/> uses
    /// numeric points.</param>
    /// <exception cref="ArgumentNullException"><paramref name="data"/>, <paramref name="getYAxis"/> or
    /// <paramref name="createPlotUI"/> is null, or <paramref name="createPlotUI"/> returns null or an unsupported object.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A Y-axis index from <paramref name="getYAxis"/> is less than zero,
    /// or is not less than the number of Y axes.</exception>
    public void InitializeGenericPlotLines<T>(
        IEnumerable<T> data,
        Func<T, object>? getYAxis,
        Func<T, object> createPlotUI,
        bool isXAxisDateTime)
    {
        ValidateGenericPlotLineArguments(data, getYAxis, createPlotUI);
        ClearContent();
        ConfigureXAxis(isXAxisDateTime);
        HideAllYAxis();

        var plotLineCount = 0;
        foreach (var plotLine in data)
        {
            if (plotLineCount >= MaximumGenericPlotLineCount)
            {
                break;
            }

            AddGenericPlotLine(plotLine, getYAxis!, createPlotUI);
            plotLineCount++;
        }

        UpdateChartObjectsCollection();
    }

    /// <summary>Clears the chart and creates a scatter line for each data stream, with a date and time X axis. At most 16 lines are created.</summary>
    /// <param name="observables">The data streams. The scatter series takes its X values from Value and its Y values from DateTime.
    /// Axis is the zero-based Y-axis index.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A stream sends a Y-axis index that does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeScatterPlotLines(
        IEnumerable<IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new ScatterUI(WpfPlot1vm!, obs, SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: true);

    /// <summary>Clears the chart and creates a scatter line for each stream of points, with a numeric X axis. At most 16 lines are created.</summary>
    /// <param name="observables">The data streams, each with a series name, X values, Y values and zero-based Y-axis index.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A stream sends a Y-axis index that does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForScatterObservablesPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new ScatterUI(WpfPlot1vm!, obs, SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: false);

    /// <summary>Clears the chart and creates a signal line for each data stream, with a date and time X axis. At most 16 lines are created.</summary>
    /// <param name="observables">The data streams. Value holds the Y values, DateTime holds the X values and Axis is the zero-based Y-axis index.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A stream sends a Y-axis index that does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeSignalPlotLines(
        IEnumerable<IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: CreateSignalUI,
            isXAxisDateTime: true);

    /// <summary>Clears the chart and shows one fixed XY signal, with a date and time X axis and no mouse tracking.</summary>
    /// <param name="data">The series name, Y values (Value), X values (DateTime) and zero-based Y-axis index.</param>
    /// <exception cref="ArgumentNullException">The Y values or the X values are null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The Y-axis index does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeSignalPlotLines(
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data) =>
        InitializeGenericPlotLines(
            data: [data],
            getYAxis: static input => input.Axis,
            createPlotUI: d => new SignalXY_UI(
                WpfPlot1vm!,
                (data.Name, data.Value, data.DateTime, data.Axis),
                SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: true);

    /// <summary>Clears the chart and creates a data logger line for each stream, with a numeric X axis. At most 16 lines are created.</summary>
    /// <param name="observables">The data streams, each with a series name, the values to add, a zero-based Y-axis index and the most points to keep.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A stream sends a Y-axis index that does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeDataLoggerPlotLinesWithPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new DataLoggerUI(
                plot: WpfPlot1vm!,
                observable: obs,
                color: SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: false);

    /// <summary>Clears the chart and shows one fixed XY signal, with a numeric X axis and mouse tracking.</summary>
    /// <param name="data">The series name, Y values (Value), X values (DateTime) and zero-based Y-axis index.</param>
    /// <exception cref="ArgumentNullException">The Y values or the X values are null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The Y-axis index does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForSignalPoints(
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data) =>
        InitializeGenericPlotLines(
            data: [data],
            getYAxis: static input => input.Axis,
            createPlotUI: d => new SignalXY_UI(
                plot: WpfPlot1vm!,
                data: d,
                color: SetColorLegend(PlotLinesCollectionUI!),
                coordinatesObs: MouseCoordinatesObservable),
            isXAxisDateTime: false);

    /// <summary>Clears the chart and shows a fixed XY signal for each data item, with a numeric X axis and mouse tracking. At most 16 are shown.</summary>
    /// <param name="data">The items, each with a series name, Y values (Value), X values (DateTime) and zero-based Y-axis index.</param>
    /// <exception cref="ArgumentNullException"><paramref name="data"/> is null, or an item has null Y values or X values.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An item has a Y-axis index that does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForSignalPoints(
        IEnumerable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> data) =>
        InitializeGenericPlotLines(
            data: data,
            getYAxis: static input => input.Axis,
            createPlotUI: d => new SignalXY_UI(
                plot: WpfPlot1vm!,
                data: d,
                color: SetColorLegend(PlotLinesCollectionUI!),
                coordinatesObs: MouseCoordinatesObservable),
            isXAxisDateTime: false);

    /// <summary>Clears the chart and creates a streamer line for each data stream, with a numeric X axis. At most 16 lines are created.
    /// Each streamer holds <c>NumberPointsPlotted</c> points.</summary>
    /// <param name="observables">The data streams, each with a series name, Y values, X values and zero-based Y-axis index.</param>
    /// <param name="fs">The sampling frequency, in Hz.</param>
    /// <param name="sampleCount">The sample count that divides <paramref name="fs"/> to give the point period. It must be greater than 0.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0, or a stream sends a Y-axis index that does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForSignalObservablesPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>> observables,
        int fs,
        uint sampleCount) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new StreamerUI(
                plot: WpfPlot1vm!,
                observable: obs,
                fs: fs,
                sampleCount: sampleCount,
                plottedPointCount: NumberPointsPlotted,
                color: SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: false);

    /// <summary>Adds one fixed scatter series to the chart without clearing the existing series. It shows the Y axis that the series uses.</summary>
    /// <param name="data">The series name, X values, Y values and zero-based Y-axis index.</param>
    /// <exception cref="ArgumentNullException">The X values or the Y values are null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The Y-axis index does not exist, or there are fewer Y values than X values.</exception>
    public void InitializeLinesForScatterPoints((string? Name, IList<double> X, IList<double> Y, int Axis) data)
    {
        var newMyItem = new ScatterUI(
            WpfPlot1vm!,
            (data.Name, data.X, data.Y, data.Axis),
            SetColorLegend(PlotLinesCollectionUI!));
        newMyItem.PlotLine!.Axes.YAxis = YAxisList[data.Axis];
        newMyItem.PlotLine!.MarkerSize = 1F;
        newMyItem.PlotLine!.LineWidth = ScatterPointLineWidth;

        for (var j = 0; j < YAxisList.Count; j++)
        {
            YAxisList[j].IsVisible = YAxisList[j].IsVisible || data.Axis == j;
        }

        PlotLinesCollectionUI.Add(newMyItem);

        // UPDATE ChartObjects COLLECTION for external access
        UpdateChartObjectsCollection();
    }

    /// <summary>Disposes the current control menu items and replaces them with new ones.</summary>
    /// <param name="settings">The new menu items. If it is null, the method does nothing.</param>
    public void InitializeControlMenu(IList<ChartObjects>? settings)
    {
        if (settings is null)
        {
            return;
        }

        foreach (var item in ControlMenu)
        {
            item.Dispose();
        }

        ControlMenu.ReplaceAll(settings);
    }

    /// <summary>Adds every line in <c>AxisLinesUI</c> to the plot.</summary>
    /// <exception cref="ArgumentOutOfRangeException">An axis line has a Y-axis index that does not exist.</exception>
    /// <remarks>Each line gets the bottom X axis and the Y axis that matches its index. Each item must already hold a line.
    /// If there are no axis lines, the method does nothing. It does not refresh the plot.</remarks>
    public void InitializeAxisLines()
    {
        if (AxisLinesUI is null)
        {
            return;
        }

        if (AxisLinesUI.Count == 0)
        {
            return;
        }

        foreach (var item in AxisLinesUI)
        {
            // A line adds itself to its plot, and is only missing after the plot was cleared.
            var plot = WpfPlot1vm!.Plot;
            if (!plot.PlottableList.Contains(item.AxisLine!))
            {
                _ = plot.Add.Plottable(item.AxisLine!);
            }

            item.AxisLine!.Axes.YAxis = YAxisList[item.Axis];
            item.AxisLine!.Axes.XAxis = XAxis1;
        }
    }

    /// <summary>Gets the plottable, which is the item drawn on the plot, from a series object.</summary>
    /// <param name="newItem">The series object.</param>
    /// <returns>The plot item that the series object draws.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="newItem"/> is not a supported series type.</exception>
    private static IPlottable GetPlottable(object newItem) =>
        newItem switch
        {
            SignalUI signal => signal.PlotLine!,
            ScatterUI scatter => scatter.PlotLine!,
            DataLoggerUI logger => logger.PlotLine!,
            SignalXY_UI signalXY => signalXY.PlotLine!,
            StreamerUI streamer => streamer.PlotLine!,
            _ => throw new ArgumentNullException(nameof(newItem)),
        };

    /// <summary>Validates generic plot line initialization arguments.</summary>
    /// <typeparam name="T">The data item type.</typeparam>
    /// <param name="data">The plot data.</param>
    /// <param name="getYAxis">The axis selector.</param>
    /// <param name="createPlotUI">The plot UI factory.</param>
    private static void ValidateGenericPlotLineArguments<T>(
        IEnumerable<T> data,
        Func<T, object>? getYAxis,
        Func<T, object> createPlotUI)
    {
        ArgumentExceptionHelper.ThrowIfNull(data);
        ArgumentExceptionHelper.ThrowIfNull(getYAxis);
        ArgumentExceptionHelper.ThrowIfNull(createPlotUI);
    }

    /// <summary>Configures the X axis mode.</summary>
    /// <param name="isXAxisDateTime">A value indicating whether the X axis is date/time based.</param>
    private void ConfigureXAxis(bool isXAxisDateTime)
    {
        IsXAxisDateTime = isXAxisDateTime;
        if (isXAxisDateTime)
        {
            CreateAxisWithTimeStamp();
            return;
        }

        CreateAxisWithPoints();
    }

    /// <summary>Adds a single generic plot line.</summary>
    /// <typeparam name="T">The data item type.</typeparam>
    /// <param name="plotLine">The plot line data.</param>
    /// <param name="getYAxis">The axis selector.</param>
    /// <param name="createPlotUI">The plot UI factory.</param>
    /// <exception cref="ArgumentNullException">The factory returns null or an unsupported series object.</exception>
    private void AddGenericPlotLine<T>(T plotLine, Func<T, object> getYAxis, Func<T, object> createPlotUI)
    {
        var newItem = createPlotUI(plotLine);
        var line = GetPlottable(newItem);
        var lineUI = (IPlottableUI?)newItem ?? throw new ArgumentNullException(nameof(newItem));
        AssignYAxis(getYAxis(plotLine), line, lineUI);
        PlotLinesCollectionUI.Add(lineUI);
    }

    /// <summary>Creates a signal plot UI with the current point-window settings.</summary>
    /// <param name="observable">The signal data source.</param>
    /// <returns>The configured signal plot UI.</returns>
    private SignalUI CreateSignalUI(
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> observable)
    {
        var fixedPoints = this.WhenAnyValue(static x => x.UseFixedNumberOfPoints);
        var numberPointsPlotted = this.WhenAnyValue(static x => x.NumberPointsPlotted);
        SignalUIOptions options = new() { FixedPoints = fixedPoints, NumberPointsPlotted = numberPointsPlotted };

        return new(
            WpfPlot1vm!,
            observable: observable,
            coordinatesObs: MouseCoordinatesObservable,
            SetColorLegend(PlotLinesCollectionUI!),
            options);
    }

    /// <summary>Assigns the Y axis to a plot line.</summary>
    /// <param name="axisSource">The axis source.</param>
    /// <param name="line">The plottable line.</param>
    /// <param name="lineUI">The plot UI element.</param>
    private void AssignYAxis(object axisSource, IPlottable line, IPlottableUI lineUI)
    {
        if (axisSource is IObservable<int> observable)
        {
            _ = observable
                .DistinctUntilChanged()
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SubscribeSynchronized(WpfPlot1vm!.Plot, axis => AssignYAxis(axis, line, lineUI))
                .DisposeWith(Disposables);
            return;
        }

        if (axisSource is int axis)
        {
            AssignYAxis(axis, line, lineUI);
            return;
        }

        AssignDefaultYAxis(line, lineUI);
    }

    /// <summary>Assigns a Y axis by index.</summary>
    /// <param name="axis">The Y axis index.</param>
    /// <param name="line">The plottable line.</param>
    /// <param name="lineUI">The plot UI element.</param>
    private void AssignYAxis(int axis, IPlottable line, IPlottableUI lineUI)
    {
        var verticalAxis = GetVisibleYAxis(axis);
        lineUI.ChartSettings!.Marker!.Axes.YAxis = verticalAxis;
        lineUI.ChartSettings.MarkerText!.Axes.YAxis = verticalAxis;
        lineUI.ChartSettings.Crosshair!.Axes.YAxis = verticalAxis;
        line.Axes.YAxis = verticalAxis;
    }

    /// <summary>Assigns the default Y axis.</summary>
    /// <param name="line">The plottable line.</param>
    /// <param name="lineUI">The plot UI element.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void AssignDefaultYAxis(IPlottable line, IPlottableUI lineUI) => AssignYAxis(0, line, lineUI);

    /// <summary>Gets a visible Y axis by index.</summary>
    /// <param name="axis">The Y axis index.</param>
    /// <returns>The visible Y axis.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="axis"/> is less than zero, or is not less than the number of Y axes.</exception>
    private IYAxis GetVisibleYAxis(int axis)
    {
        if (axis < 0 || axis >= YAxisList.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(axis), axis, "Invalid Y-axis index.");
        }

        for (var j = 0; j < YAxisList.Count; j++)
        {
            YAxisList[j].IsVisible = YAxisList[j].IsVisible || axis == j;
        }

        return YAxisList[axis];
    }

    /// <summary>Performs initialization tasks related to mouse observables and refreshes the plot view model.</summary>
    private void Initializations2()
    {
        InitializeMouseObservable();
        WpfPlot1vm?.Refresh();
    }

    /// <summary>
    /// Initializes the observable sequence that monitors mouse movement events over the plot and publishes the
    /// corresponding plot coordinates.
    /// </summary>
    /// <remarks>This method sets up event handling so that each mouse movement over the plot surface results
    /// in the current mouse coordinates being emitted to observers. The observable sequence automatically retries on
    /// transient errors and disposes of its subscription when the parent disposables are disposed. This method should
    /// be called during view model initialization to ensure mouse coordinate updates are available.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void InitializeMouseObservable() =>
        EventSignal
            .From<MouseEventHandler, MouseEventArgs>(
                static handler => handler.Invoke,
                handler => WpfPlot1vm!.MouseMove += handler,
                handler => WpfPlot1vm!.MouseMove -= handler)
            .Retry(int.MaxValue)
            .Subscribe(e =>
            {
                // MOUSE EVENT
                var position = e.GetPosition(e.Device.Target);

                //// determine where the mouse is and send the coordinates
                Pixel mousePixel = new(position.X, position.Y);
                var mouseLocation = WpfPlot1vm!.Plot.GetCoordinates(mousePixel);
                try
                {
                    MouseCoordinatesObservable.OnNext(mouseLocation);
                }
                catch (Exception ex)
                {
                    LogMouseLocationError(ex);
                }
            })
            .DisposeWith(Disposables);
}
