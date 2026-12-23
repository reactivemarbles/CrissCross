// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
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
    /// <param name="sources">The new sources.</param>
    private void ChangeReactivePlotSources(IEnumerable<IReactivePlotSource> sources)
    {
        DisposeReactivePlotConnection();
        ViewModel.ClearContent();
        ResetChartControls();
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

    /// <summary>Unlocks the chart, scales it automatically and hides the pointer values, ready for new data.</summary>
    private void ResetChartControls()
    {
        _needLock = true;
        ExecuteLockUnlock();
        _needAutoScale = true;
        ExecuteManAutoScale();
        SetPointerValues(false);
    }

    /// <summary>Puts the axis lines back after the data changed, and stops watching the crosshair setting.</summary>
    private void CompleteDataChange()
    {
        ViewModel.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Resets the chart controls and shows the supplied observable scatter streams.</summary>
    /// <param name="input">The scatter streams to show.</param>
    private void ChangeScatterObserver(ScatterEnumObsPoints input)
    {
        ResetChartControls();
        ViewModel.InitializeScatterPlotLines(input.Data);
        CompleteDataChange();
    }

    /// <summary>Shows the streams in <see cref="ScatterObservablesWithTimeStamp"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeScatterObserver() => ChangeScatterObserver(new(ScatterObservablesWithTimeStamp));

    /// <summary>Resets the chart controls, shows the supplied observable signal streams and watches the crosshair setting.</summary>
    /// <param name="input">The signal streams to show.</param>
    private void ChangeSignalObserver(SignalEnumObsTicks input)
    {
        ResetChartControls();
        ViewModel.InitializeSignalPlotLines(input.Data);
        CompleteDataChange();
        _crosshairDisposable = this
            .WhenAnyValue(static x => x.ViewModel.CrossHairEnabled)
            .Subscribe(ApplyCrosshairVisibility);
    }

    /// <summary>Shows the streams in <see cref="SignalObservablesWithTimeStamp"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalObserver() => ChangeSignalObserver(new(SignalObservablesWithTimeStamp));

    /// <summary>Resets the chart controls and shows the supplied data logger streams.</summary>
    /// <param name="input">The data logger streams to show.</param>
    private void ChangeDataLoggerObserver(DataLoggerEnumObsPoints input)
    {
        ResetChartControls();
        ViewModel.InitializeDataLoggerPlotLinesWithPoints(input.Data);
        CompleteDataChange();
    }

    /// <summary>Shows the streams in <see cref="DataLoggerObservablesWithPoints"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeDataLoggerObserver() => ChangeDataLoggerObserver(new(DataLoggerObservablesWithPoints));

    /// <summary>Resets the chart controls and shows the supplied time-stamped signal data.</summary>
    /// <param name="input">The signal data to show.</param>
    private void ChangeSignalData(SignalXYTimestamp input)
    {
        ResetChartControls();
        ViewModel.InitializeSignalPlotLines(input.Data);
        CompleteDataChange();
    }

    /// <summary>Shows the data in <see cref="DataWithTimeStamp"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalData() => ChangeSignalData(new(DataWithTimeStamp));

    /// <summary>Shows one set of XY signal points.</summary>
    /// <param name="input">The signal points to show.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints(SignalXYPoints input) => ChangeSignalDataWithPoints(((string? Name, IList<double>? Y, IList<double> X, int Axis)[])[input.Data]);

    /// <summary>Resets the chart controls, shows the sets of signal points and rebuilds the control menu.</summary>
    /// <param name="data">The sets of signal points.</param>
    private void ChangeSignalDataWithPoints(
        IEnumerable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> data)
    {
        ResetChartControls();
        ViewModel.InitializeLinesForSignalPoints(data);
        InitializeControlMenu();
        CompleteDataChange();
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
        ResetChartControls();
        ViewModel.InitializeLinesForSignalObservablesPoints(
            input.Data,
            fs: Frequency,
            sampleCount: Convert.ToUInt32(NSamples));
        CompleteDataChange();
    }

    /// <summary>Shows the streams in <see cref="SignalObservablesWithPoints"/> as streamer plot lines.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataObserverWithPoints() => ChangeSignalDataObserverWithPoints(new(SignalObservablesWithPoints));

    /// <summary>Resets the chart controls, adds the supplied scatter points and rebuilds the control menu.</summary>
    /// <param name="input">The scatter points to show.</param>
    private void ChangeScatterDataWithPoints(ScatterPoints input)
    {
        ResetChartControls();
        ViewModel.InitializeLinesForScatterPoints(input.Data);
        InitializeControlMenu();
        CompleteDataChange();
    }

    /// <summary>Adds the points in <see cref="ScatterWithPoints"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeScatterDataWithPoints() => ChangeScatterDataWithPoints(new(ScatterWithPoints));

    /// <summary>Updates crosshair visibility for every active plot line.</summary>
    /// <param name="isVisible">A value indicating whether crosshairs are visible.</param>
    private void ApplyCrosshairVisibility(bool isVisible)
    {
        foreach (var plotLine in ViewModel.PlotLinesCollectionUI)
        {
            plotLine.ChartSettings.IsCrossHairVisible = isVisible;
        }
    }

    /// <summary>Fills the control menu with the settings of the active plot lines.</summary>
    private void InitializeControlMenu()
    {
        List<ChartObjects> settings = [];
        foreach (var plotLine in ViewModel.PlotLinesCollectionUI)
        {
            settings.Add(plotLine.ChartSettings);
        }

        ViewModel.InitializeControlMenu(settings);
    }
}
