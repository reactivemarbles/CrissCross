// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !REACTIVE_SHIM
using ReactiveUI;
#endif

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

/// <summary>A WPF control that shows a live chart. This part replaces the chart data when the data source properties change.</summary>
public partial class LiveChart
{
    /// <summary>Copies reactive plot sources to a stable array for rebinding.</summary>
    /// <param name="sources">The sources to copy.</param>
    /// <returns>A snapshot of the supplied sources.</returns>
    private static IReactivePlotSource[] CopyReactivePlotSources(IEnumerable<IReactivePlotSource> sources) => [.. sources];

    /// <summary>Closes the current plot connection, clears the chart and binds new reactive plot sources.</summary>
    /// <param name="sources">The new sources. If it is null, or there is no view model, the method only closes the current connection.</param>
    private void ChangeReactivePlotSources(IEnumerable<IReactivePlotSource>? sources)
    {
        DisposeReactivePlotConnection();
        if (ViewModel is null || sources is null)
        {
            return;
        }

        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel.ClearContent();
        var sourceArray = sources as IReactivePlotSource[] ?? CopyReactivePlotSources(sources);
        ConfigureReactivePlotXAxis(sourceArray);
        ViewModel.HideAllYAxis();
        ReactivePlotBindingOptions options = new()
        {
            UiScheduler = RxSchedulers.MainThreadScheduler,
            MaxAxisCount = Math.Max(1, ViewModel.YAxisList.Count),
            BatchWindow = _batchWindowMilliseconds > 0 ? TimeSpan.FromMilliseconds(_batchWindowMilliseconds) : null,
            MaxBatchSize = _maximumBatchSize,
            OverflowStrategy = _overflowStrategy,
            ErrorMode = _errorMode,
        };
        _reactivePlotConnection = new ReactivePlotBinder().Bind(
            ViewModel,
            sourceArray,
            options);
        ViewModel.InitializeAxisLines();
    }

    /// <summary>Closes the settings popup, disposes the reactive plot connection and ends the crosshair subscription.</summary>
    private void DisposeReactivePlotConnection()
    {
        if (_settingsPopup is not null)
        {
            _settingsPopup.IsOpen = false;
        }

        _reactivePlotConnection?.Dispose();
        _reactivePlotConnection = null;
        DisposeCrosshairSubscription();
    }

    /// <summary>Disposes the crosshair visibility subscription.</summary>
    private void DisposeCrosshairSubscription()
    {
        _crosshairDisposable?.Dispose();
        _crosshairDisposable = null;
    }

    /// <summary>Locks the plot, selects automatic scaling and shows scatter lines for the supplied data streams.</summary>
    /// <param name="input">The wrapper that holds the scatter data streams.</param>
    private void ChangeScatterObserver(ScatterEnumObsPoints input)
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeScatterPlotLines(input.Data);
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Locks the plot, selects automatic scaling and shows scatter lines for the streams in <c>ScatterObservablesWithTimeStamp</c>.</summary>
    private void ChangeScatterObserver()
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeScatterPlotLines(ScatterObservablesWithTimeStamp);
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Locks the plot, selects automatic scaling, shows signal lines for the supplied streams and tracks crosshair visibility.</summary>
    /// <param name="input">The wrapper that holds the signal data streams.</param>
    private void ChangeSignalObserver(SignalEnumObsTicks input)
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeSignalPlotLines(input.Data);
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
        _crosshairDisposable = this
            .WhenAnyValue(static x => x.ViewModel!.CrossHairEnabled)
            .Subscribe(ApplyCrosshairVisibility);
    }

    /// <summary>Shows signal lines for the streams in <c>SignalObservablesWithTimeStamp</c>, with automatic scaling and crosshair tracking.</summary>
    private void ChangeSignalObserver()
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeSignalPlotLines(SignalObservablesWithTimeStamp);
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
        _crosshairDisposable = this
            .WhenAnyValue(static x => x.ViewModel!.CrossHairEnabled)
            .Subscribe(ApplyCrosshairVisibility);
    }

    /// <summary>Locks the plot, selects automatic scaling and shows data logger lines for the supplied data streams.</summary>
    /// <param name="input">The wrapper that holds the data logger streams.</param>
    private void ChangeDataLoggerObserver(DataLoggerEnumObsPoints input)
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeDataLoggerPlotLinesWithPoints(input.Data);
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Locks the plot, selects automatic scaling and shows data logger lines for the streams in <c>DataLoggerObservablesWithPoints</c>.</summary>
    private void ChangeDataLoggerObserver()
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeDataLoggerPlotLinesWithPoints(DataLoggerObservablesWithPoints);
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Locks the plot, selects automatic scaling and shows the supplied fixed XY signal with a date and time X axis.</summary>
    /// <param name="input">The wrapper that holds the signal data.</param>
    private void ChangeSignalData(SignalXYTimestamp input)
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeSignalPlotLines(input.Data);
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Locks the plot, selects automatic scaling and shows the signal in <c>DataWithTimeStamp</c> with a date and time X axis.</summary>
    private void ChangeSignalData()
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeSignalPlotLines(DataWithTimeStamp);
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Shows one fixed XY signal with a numeric X axis.</summary>
    /// <param name="input">The wrapper that holds the signal data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints(SignalXYPoints input) => ChangeSignalDataWithPoints([input.Data]);

    /// <summary>Locks the plot, selects automatic scaling, shows fixed XY signals with a numeric X axis and fills the control menu.</summary>
    /// <param name="data">The signal data points.</param>
    private void ChangeSignalDataWithPoints(
        IEnumerable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> data)
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeLinesForSignalPoints(data);
        InitializeControlMenu();
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Shows the fixed XY signal in <c>SignalWithPoints</c> with a numeric X axis.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints() => ChangeSignalDataWithPoints([SignalWithPoints]);

    /// <summary>Shows a group of fixed XY signals with a numeric X axis.</summary>
    /// <param name="input">The wrapper that holds the group of signal data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalsDataWithPoints(SignalXYEnumPoints input) => ChangeSignalDataWithPoints(input.Data);

    /// <summary>Shows the fixed XY signals in <c>SignalsWithPoints</c> with a numeric X axis.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalsDataWithPoints() => ChangeSignalsDataWithPoints(new(SignalsWithPoints));

    /// <summary>Locks the plot, selects automatic scaling and shows streamer lines for the supplied data streams.
    /// It uses the <c>Frequency</c> and <c>NSamples</c> values.</summary>
    /// <param name="input">The wrapper that holds the streamer data streams.</param>
    private void ChangeSignalDataObserverWithPoints(StreamerEnumObsPoints input)
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeLinesForSignalObservablesPoints(
            input.Data,
            fs: Frequency,
            sampleCount: Convert.ToUInt32(NSamples));
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Shows streamer lines for the streams in <c>SignalObservablesWithPoints</c>, using <c>Frequency</c> and <c>NSamples</c>.</summary>
    private void ChangeSignalDataObserverWithPoints()
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeLinesForSignalObservablesPoints(
            SignalObservablesWithPoints,
            fs: Frequency,
            sampleCount: Convert.ToUInt32(NSamples));
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Locks the plot, selects automatic scaling, adds the supplied fixed scatter series and fills the control menu.
    /// It does not clear the existing series.</summary>
    /// <param name="input">The wrapper that holds the scatter data.</param>
    private void ChangeScatterDataWithPoints(ScatterPoints input)
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeLinesForScatterPoints(input.Data);
        InitializeControlMenu();
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Adds the scatter series in <c>ScatterWithPoints</c> and fills the control menu, without clearing the existing series.</summary>
    private void ChangeScatterDataWithPoints()
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        ViewModel?.InitializeLinesForScatterPoints(ScatterWithPoints);
        InitializeControlMenu();
        ViewModel?.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Updates crosshair visibility for every active plot line.</summary>
    /// <param name="isVisible">A value indicating whether crosshairs are visible.</param>
    private void ApplyCrosshairVisibility(bool isVisible)
    {
        if (ViewModel is null)
        {
            return;
        }

        foreach (var plotLine in ViewModel.PlotLinesCollectionUI)
        {
            plotLine.ChartSettings.IsCrossHairVisible = isVisible;
        }
    }

    /// <summary>Initializes the control menu from the active plot-line settings.</summary>
    private void InitializeControlMenu()
    {
        if (ViewModel is null)
        {
            return;
        }

        List<ChartObjects> settings = [];
        foreach (var plotLine in ViewModel.PlotLinesCollectionUI)
        {
            settings.Add(plotLine.ChartSettings);
        }

        ViewModel.InitializeControlMenu(settings);
    }
}
