// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>A MAUI view that plots live data from reactive sources and lets the user edit the plot settings.</summary>
public partial class LiveChart
{
    /// <summary>Copies reactive plot sources into a fixed array so that they can be read more than once.</summary>
    /// <param name="sources">The sources to copy.</param>
    /// <returns>A snapshot of the supplied sources.</returns>
    private static IReactivePlotSource[] CopyReactivePlotSources(IEnumerable<IReactivePlotSource> sources) => [.. sources];

    /// <summary>Disconnects the earlier sources, clears the chart and binds the new reactive plot sources.</summary>
    /// <param name="sources">The new sources, or <see langword="null"/> to leave the chart empty.</param>
    private void ChangeReactivePlotSources(IEnumerable<IReactivePlotSource>? sources)
    {
        DisposeReactivePlotConnection();
        ViewModel.ClearContent();
        if (sources is null)
        {
            return;
        }

        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
        var sourceArray = sources as IReactivePlotSource[] ?? CopyReactivePlotSources(sources);
        ConfigureReactivePlotXAxis(sourceArray);
        ViewModel.HideAllYAxis();
        ReactivePlotBindingOptions options = new()
        {
            UiScheduler = new MauiDispatcherSequencer(Dispatcher),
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

    /// <summary>Disposes the reactive plot connection and the crosshair subscription.</summary>
    private void DisposeReactivePlotConnection()
    {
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

    /// <summary>Resets the chart controls and shows the supplied observable scatter streams.</summary>
    /// <param name="input">The scatter streams to show.</param>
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

    /// <summary>Resets the chart controls and shows the streams in <see cref="ScatterObservablesWithTimeStamp"/>.</summary>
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

    /// <summary>Resets the chart controls, shows the supplied observable signal streams and watches the crosshair setting.</summary>
    /// <param name="input">The signal streams to show.</param>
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

    /// <summary>Resets the chart controls, shows the streams in <see cref="SignalObservablesWithTimeStamp"/> and watches the crosshair setting.</summary>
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

    /// <summary>Resets the chart controls and shows the supplied data logger streams.</summary>
    /// <param name="input">The data logger streams to show.</param>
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

    /// <summary>Resets the chart controls and shows the streams in <see cref="DataLoggerObservablesWithPoints"/>.</summary>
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

    /// <summary>Resets the chart controls and shows the supplied time-stamped signal data.</summary>
    /// <param name="input">The signal data to show.</param>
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

    /// <summary>Resets the chart controls and shows the data in <see cref="DataWithTimeStamp"/>.</summary>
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

    /// <summary>Shows one set of XY signal points.</summary>
    /// <param name="input">The signal points to show.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints(SignalXYPoints input) => ChangeSignalDataWithPoints(((string? Name, IList<double>? Y, IList<double> X, int Axis)[])[input.Data]);

    /// <summary>Resets the chart controls, shows the sets of signal points and rebuilds the control menu.</summary>
    /// <param name="data">The sets of signal points.</param>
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

    /// <summary>Shows the set of points in <see cref="SignalWithPoints"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints() => ChangeSignalDataWithPoints(((string? Name, IList<double>? Y, IList<double> X, int Axis)[])[SignalWithPoints]);

    /// <summary>Shows several sets of XY signal points.</summary>
    /// <param name="input">The sets of points to show.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalsDataWithPoints(SignalXYEnumPoints input) => ChangeSignalDataWithPoints(input.Data);

    /// <summary>Shows the sets of points in <see cref="SignalsWithPoints"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalsDataWithPoints() => ChangeSignalsDataWithPoints(new(SignalsWithPoints));

    /// <summary>Resets the chart controls and shows the supplied streams as streamer plot lines.</summary>
    /// <param name="input">The point streams to show.</param>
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

    /// <summary>Resets the chart controls and shows the streams in <see cref="SignalObservablesWithPoints"/> as streamer plot lines.</summary>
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

    /// <summary>Resets the chart controls, adds the supplied scatter points and rebuilds the control menu.</summary>
    /// <param name="input">The scatter points to show.</param>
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

    /// <summary>Resets the chart controls, adds the points in <see cref="ScatterWithPoints"/> and rebuilds the control menu.</summary>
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

    /// <summary>Fills the control menu with the settings of the active plot lines.</summary>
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
