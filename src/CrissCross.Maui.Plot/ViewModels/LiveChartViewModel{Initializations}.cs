// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using SkiaSharp.Views.Maui;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

using Color = CrissCross.Plot.Color;
using Colors = CrissCross.Plot.Colors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>The view model for a live chart in a MAUI application. It manages chart data, axes, labels, commands and user interactions.</summary>
/// <remarks>This part of the class creates plot lines, assigns their axes and manages the control menu. It supports
/// signal, scatter, data logger and streamer plots. Use it on MAUI desktop platforms. Thread safety and UI updates
/// depend on the base <c>RxObject</c> class and the chart components.</remarks>
public partial class LiveChartViewModel : RxObject
{
    /// <summary>The maximum number of generic plot lines.</summary>
    private const int MaximumGenericPlotLineCount = 16;

    /// <summary>The line width used for scatter points.</summary>
    private const float ScatterPointLineWidth = 0.3F;

    /// <summary>Gets or sets a value indicating whether the X axis shows date and time values.</summary>
    [Reactive]
    private bool _isXAxisDateTime;

    /// <summary>Gets or sets the number of data points that each plot line shows.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Gets or sets a value indicating whether each plot line shows a fixed number of points.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>
    /// Replaces the chart content with up to 16 new plot lines. It assigns each line to a Y axis and sets up the X axis for date and time or numeric values.
    /// </summary>
    /// <typeparam name="T">The type of the data item behind each plot line.</typeparam>
    /// <param name="data">The data items, one for each plot line. Items after the first 16 are ignored.</param>
    /// <param name="getYAxis">A function that returns the zero-based Y axis index of an item, as an <see cref="int"/> or an observable of
    /// <see cref="int"/>. Any other result selects the first axis. The function must not be null.</param>
    /// <param name="createPlotUI">A function that creates the signal, scatter, data logger, signal XY or streamer UI element for an item.</param>
    /// <param name="isXAxisDateTime">Whether the X-axis values are date/time values; <see langword="false"/> uses
    /// numeric points.</param>
    /// <exception cref="ArgumentNullException"><paramref name="data"/>, <paramref name="getYAxis"/> or
    /// <paramref name="createPlotUI"/> is null, or <paramref name="createPlotUI"/> returns null or an unsupported plot UI element.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index from <paramref name="getYAxis"/> is less than zero, or is not less
    /// than the number of Y axes.</exception>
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

    /// <summary>Replaces the chart content with scatter plot lines fed by observable data series, using a date and time X axis.</summary>
    /// <param name="observables">The data sources, one for each line. Each value holds a series name, values, date and time values and a Y axis index. Only the first 16 are used.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeScatterPlotLines(
        IEnumerable<IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new ScatterUI(MauiPlot1vm!, obs, SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: true);

    /// <summary>Replaces the chart content with scatter plot lines fed by observable point series, using a numeric X axis.</summary>
    /// <param name="observables">The data sources, one for each line. Each value holds a series name, X values, Y values and a Y axis index. Only the first 16 are used.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForScatterObservablesPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new ScatterUI(MauiPlot1vm!, obs, SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: false);

    /// <summary>Replaces the chart content with signal plot lines fed by observable data series, using a date and time X axis.</summary>
    /// <param name="observables">The data sources, one for each line. Each value holds a series name, values, date and time values and a Y axis index. Only the first 16 are used.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeSignalPlotLines(
        IEnumerable<IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: CreateSignalUI,
            isXAxisDateTime: true);

    /// <summary>Replaces the chart content with one signal XY plot line from a fixed set of points, using a date and time X axis.</summary>
    /// <param name="data">The series name, values, date and time values and zero-based Y axis index.</param>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index is less than zero, or is not less than the number of Y axes.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeSignalPlotLines(
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data) =>
        InitializeGenericPlotLines(
            data: new[] { data },
            getYAxis: static input => input.Axis,
            createPlotUI: d => new SignalXY_UI(
                MauiPlot1vm!,
                (data.Name, data.Value, data.DateTime, data.Axis),
                SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: true);

    /// <summary>Replaces the chart content with data logger plot lines fed by observable data series, using a numeric X axis.</summary>
    /// <param name="observables">The data sources, one for each line. Each value holds a series name, values, a Y axis index and the largest
    /// number of points to keep. Only the first 16 are used.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeDataLoggerPlotLinesWithPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new DataLoggerUI(
                plot: MauiPlot1vm!,
                observable: obs,
                color: SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: false);

    /// <summary>Replaces the chart content with one signal XY plot line from a fixed set of points, using a numeric X axis.</summary>
    /// <param name="data">The series name, Y values, X values and zero-based Y axis index.</param>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index is less than zero, or is not less than the number of Y axes.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForSignalPoints(
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data) =>
        InitializeGenericPlotLines(
            data: new[] { data },
            getYAxis: static input => input.Axis,
            createPlotUI: d => new SignalXY_UI(
                plot: MauiPlot1vm!,
                data: d,
                color: SetColorLegend(PlotLinesCollectionUI!),
                coordinatesObs: MouseCoordinatesObservable),
            isXAxisDateTime: false);

    /// <summary>Replaces the chart content with a signal XY plot line for each set of points, using a numeric X axis.</summary>
    /// <param name="data">The sets of points. Each holds a series name, Y values, X values and a zero-based Y axis index. Only the first 16 are used.</param>
    /// <exception cref="ArgumentNullException"><paramref name="data"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A Y axis index is less than zero, or is not less than the number of Y axes.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForSignalPoints(
        IEnumerable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> data) =>
        InitializeGenericPlotLines(
            data: data,
            getYAxis: static input => input.Axis,
            createPlotUI: d => new SignalXY_UI(
                plot: MauiPlot1vm!,
                data: d,
                color: SetColorLegend(PlotLinesCollectionUI!),
                coordinatesObs: MouseCoordinatesObservable),
            isXAxisDateTime: false);

    /// <summary>
    /// Replaces the chart content with streamer plot lines fed by observable data series, using a numeric X axis. A streamer shows a fixed number of the latest samples.
    /// </summary>
    /// <param name="observables">The data sources, one for each line. Each value holds a series name, Y values, X values and a Y axis index. Only the first 16 are used.</param>
    /// <param name="fs">The sampling frequency passed to each streamer.</param>
    /// <param name="sampleCount">The number of samples passed to each streamer.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForSignalObservablesPoints(
        IEnumerable<IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)>> observables,
        int fs,
        uint sampleCount) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new StreamerUI(
                plot: MauiPlot1vm!,
                observable: obs,
                fs: fs,
                sampleCount: sampleCount,
                plottedPointCount: NumberPointsPlotted,
                color: SetColorLegend(PlotLinesCollectionUI!)),
            isXAxisDateTime: false);

    /// <summary>Adds a scatter plot line for a fixed set of points to the lines already on the chart, and makes its Y axis visible.</summary>
    /// <param name="data">The series name, X values, Y values and zero-based Y axis index.</param>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index is less than zero, or is not less than the number of Y axes.</exception>
    public void InitializeLinesForScatterPoints((string? Name, IList<double> X, IList<double> Y, int Axis) data)
    {
        var newMyItem = new ScatterUI(
            MauiPlot1vm!,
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
    /// <param name="settings">The chart object settings to show in <see cref="ControlMenu"/>, or <see langword="null"/> to leave the menu unchanged.</param>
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

    /// <summary>Adds each line in <see cref="AxisLinesUI"/> to the plot.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index of a line does not exist in <see cref="YAxisList"/>.</exception>
    /// <remarks>The method attaches each line to its Y axis and to the bottom X axis. It does nothing when there are no
    /// axis lines.</remarks>
    public void InitializeAxisLines()
    {
        if (AxisLinesUI.Count == 0)
        {
            return;
        }

        foreach (var item in AxisLinesUI)
        {
            // A line adds itself to its plot, and is only missing after the plot was cleared.
            var plot = MauiPlot1vm!.Plot;
            if (!plot.PlottableList.Contains(item.AxisLine!))
            {
                _ = plot.Add.Plottable(item.AxisLine!);
            }

            item.AxisLine!.Axes.YAxis = YAxisList[item.Axis];
            item.AxisLine!.Axes.XAxis = XAxis1;
        }
    }

    /// <summary>Sends the plot coordinates of the pointer to <see cref="MouseCoordinatesObservable"/>.</summary>
    /// <param name="pixel">The position of the pointer on the plot.</param>
    internal void SendPointerPosition(Pixel pixel)
    {
        var position = MauiPlot1vm!.Plot.GetCoordinates(pixel, XAxis1, YAxisList.Count > 0 ? YAxisList[0] : null);
        try
        {
            MouseCoordinatesObservable.OnNext(position);
        }
        catch (Exception ex)
        {
            LogMouseLocationError(ex);
        }
    }

    /// <summary>Gets the drawn chart item from a plot UI element.</summary>
    /// <param name="newItem">The plot UI element.</param>
    /// <returns>The item that the element draws on the plot.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="newItem"/> is null or is not a supported plot UI element.</exception>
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

    /// <summary>Checks that none of the plot line setup arguments is null.</summary>
    /// <typeparam name="T">The data item type.</typeparam>
    /// <param name="data">The plot data items.</param>
    /// <param name="getYAxis">The function that selects the Y axis.</param>
    /// <param name="createPlotUI">The function that creates a plot UI element.</param>
    /// <exception cref="ArgumentNullException">An argument is null.</exception>
    private static void ValidateGenericPlotLineArguments<T>(
        IEnumerable<T> data,
        Func<T, object>? getYAxis,
        Func<T, object> createPlotUI)
    {
        ArgumentExceptionHelper.ThrowIfNull(data);
        ArgumentExceptionHelper.ThrowIfNull(getYAxis);
        ArgumentExceptionHelper.ThrowIfNull(createPlotUI);
    }

    /// <summary>Records the X axis type and replaces the bottom axis to match it.</summary>
    /// <param name="isXAxisDateTime"><see langword="true"/> for a date and time axis; <see langword="false"/> for a numeric axis.</param>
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

    /// <summary>Creates one plot line, assigns its Y axis and adds it to the chart collection.</summary>
    /// <typeparam name="T">The data item type.</typeparam>
    /// <param name="plotLine">The data item for the plot line.</param>
    /// <param name="getYAxis">The function that selects the Y axis.</param>
    /// <param name="createPlotUI">The function that creates the plot UI element.</param>
    /// <exception cref="ArgumentNullException">The created plot UI element is null or is not supported.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The selected Y axis index does not exist.</exception>
    private void AddGenericPlotLine<T>(T plotLine, Func<T, object> getYAxis, Func<T, object> createPlotUI)
    {
        var newItem = createPlotUI(plotLine);
        var line = GetPlottable(newItem);
        var lineUI = (IPlottableUI?)newItem ?? throw new ArgumentNullException(nameof(newItem));
        AssignYAxis(getYAxis(plotLine), line, lineUI);
        PlotLinesCollectionUI.Add(lineUI);
    }

    /// <summary>Creates a signal plot UI element that follows the chart point count settings and mouse coordinates.</summary>
    /// <param name="observable">The signal data source.</param>
    /// <returns>The new signal plot UI element.</returns>
    private SignalUI CreateSignalUI(
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> observable)
    {
        var fixedPoints = this.WhenAnyValue(static x => x.UseFixedNumberOfPoints);
        var numberPointsPlotted = this.WhenAnyValue(static x => x.NumberPointsPlotted);
        SignalUIOptions options = new() { FixedPoints = fixedPoints, NumberPointsPlotted = numberPointsPlotted };

        return new(
            MauiPlot1vm!,
            observable: observable,
            coordinatesObs: MouseCoordinatesObservable,
            SetColorLegend(PlotLinesCollectionUI!),
            options);
    }

    /// <summary>Assigns a Y axis to a plot line from an index or from a stream of indexes.</summary>
    /// <param name="axisSource">An <see cref="int"/> index or an observable of <see cref="int"/>. Any other value selects the first axis.</param>
    /// <param name="line">The drawn plot line.</param>
    /// <param name="lineUI">The plot UI element.</param>
    /// <exception cref="ArgumentOutOfRangeException">The index does not exist.</exception>
    private void AssignYAxis(object axisSource, IPlottable line, IPlottableUI lineUI)
    {
        if (axisSource is IObservable<int> observable)
        {
            _ = observable
                .DistinctUntilChanged()
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SubscribeSynchronized(MauiPlot1vm!.Plot, axis => AssignYAxis(axis, line, lineUI))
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

    /// <summary>Attaches a plot line, its marker, marker text and crosshair to the Y axis at an index.</summary>
    /// <param name="axis">The zero-based Y axis index.</param>
    /// <param name="line">The drawn plot line.</param>
    /// <param name="lineUI">The plot UI element.</param>
    /// <exception cref="ArgumentOutOfRangeException">The index does not exist.</exception>
    private void AssignYAxis(int axis, IPlottable line, IPlottableUI lineUI)
    {
        var verticalAxis = GetVisibleYAxis(axis);
        lineUI.ChartSettings!.Marker!.Axes.YAxis = verticalAxis;
        lineUI.ChartSettings.MarkerText!.Axes.YAxis = verticalAxis;
        lineUI.ChartSettings.Crosshair!.Axes.YAxis = verticalAxis;
        line.Axes.YAxis = verticalAxis;
    }

    /// <summary>Assigns the first Y axis to a plot line.</summary>
    /// <param name="line">The drawn plot line.</param>
    /// <param name="lineUI">The plot UI element.</param>
    /// <exception cref="ArgumentOutOfRangeException">There are no Y axes.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AssignDefaultYAxis(IPlottable line, IPlottableUI lineUI) => AssignYAxis(0, line, lineUI);

    /// <summary>Makes the Y axis at an index visible and returns it. Other axes keep their visibility.</summary>
    /// <param name="axis">The zero-based Y axis index.</param>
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

    /// <summary>Starts the mouse coordinate updates and redraws the plot.</summary>
    private void Initializations2()
    {
        InitializeMouseObservable();
        MauiPlot1vm?.Refresh();
    }

    /// <summary>Watches mouse and touch events on the plot and sends the matching plot coordinates to <see cref="MouseCoordinatesObservable"/>.</summary>
    /// <remarks>Each touch event on the plot surface sends the current coordinates to subscribers. The event stream retries
    /// after errors. An error raised while sending the coordinates is logged. The subscription ends when the view model's
    /// disposables are disposed. Call this method while the view model is being set up so that coordinate updates are
    /// available.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void InitializeMouseObservable() =>
        EventSignal
            .From<EventHandler<SKTouchEventArgs>, SKTouchEventArgs>(
                static handler => handler.Invoke,
                handler => MauiPlot1vm!.Touch += handler,
                handler => MauiPlot1vm!.Touch -= handler)
            .Retry(int.MaxValue)
            .Subscribe(e =>
            {
                var position = e.Location;
                SendPointerPosition(new(position.X, position.Y));
            })
            .DisposeWith(Disposables);
}
