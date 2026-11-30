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
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Provides the interactive Avalonia live chart.</summary>
public partial class LiveChart
{
    /// <summary>Copies reactive plot sources to a stable array for rebinding.</summary>
    /// <param name="sources">The sources to copy.</param>
    /// <returns>A snapshot of the supplied sources.</returns>
    private static IReactivePlotSource[] CopyReactivePlotSources(IEnumerable<IReactivePlotSource> sources) => [.. sources];

    /// <summary>Disconnects the current reactive plot sources, clears the chart and connects the new sources.</summary>
    /// <param name="sources">The new sources. If <see langword="null"/>, or if there is no view model, the old connection is only removed.</param>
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

    /// <summary>Closes the settings popup, disposes the reactive plot connection and removes the crosshair subscription.</summary>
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

    /// <summary>Shows the supplied live scatter streams on a date and time X axis.</summary>
    /// <param name="input">The wrapper that holds the scatter streams.</param>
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

    /// <summary>Shows the streams in <c>ScatterObservablesWithTimeStamp</c> as live scatter lines.</summary>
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

    /// <summary>Shows the supplied live signal streams on a date and time X axis and links crosshair visibility to them.</summary>
    /// <param name="input">The wrapper that holds the signal streams.</param>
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

    /// <summary>Shows the streams in <c>SignalObservablesWithTimeStamp</c> as live signal lines and links crosshair visibility to them.</summary>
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

    /// <summary>Shows the supplied live data logger streams on a numeric X axis.</summary>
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

    /// <summary>Shows the streams in <c>DataLoggerObservablesWithPoints</c> as live data logger lines.</summary>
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

    /// <summary>Shows the supplied fixed signal data on a date and time X axis.</summary>
    /// <param name="input">The wrapper that holds the time-stamped signal data.</param>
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

    /// <summary>Shows the data in <c>DataWithTimeStamp</c> as a fixed signal line on a date and time X axis.</summary>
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

    /// <summary>Shows one fixed signal series on a numeric X axis.</summary>
    /// <param name="input">The wrapper that holds the signal series.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints(SignalXYPoints input) => ChangeSignalDataWithPoints([input.Data]);

    /// <summary>Shows fixed signal series on a numeric X axis and fills the control menu with their settings.</summary>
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

    /// <summary>Shows the series in <c>SignalWithPoints</c> on a numeric X axis.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints() => ChangeSignalDataWithPoints([SignalWithPoints]);

    /// <summary>Shows several fixed signal series on a numeric X axis.</summary>
    /// <param name="input">The wrapper that holds the signal series.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalsDataWithPoints(SignalXYEnumPoints input) => ChangeSignalDataWithPoints(input.Data);

    /// <summary>Shows the series in <c>SignalsWithPoints</c> on a numeric X axis.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalsDataWithPoints() => ChangeSignalsDataWithPoints(new(SignalsWithPoints));

    /// <summary>Shows the supplied live streams as streamer lines, using the chart frequency and sample count.</summary>
    /// <param name="input">The wrapper that holds the streams.</param>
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

    /// <summary>Shows the streams in <c>SignalObservablesWithPoints</c> as streamer lines, using the chart frequency and sample count.</summary>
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

    /// <summary>Adds one fixed scatter series to the chart and fills the control menu.</summary>
    /// <param name="input">The wrapper that holds the scatter series.</param>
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

    /// <summary>Adds the series in <c>ScatterWithPoints</c> to the chart and fills the control menu.</summary>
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
