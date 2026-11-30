// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.Versioning;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVE_SHIM
using ReactiveUI.Binding.Reactive.Observables;
#else
using ReactiveUI.Binding.Observables;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using ReactiveUI.Primitives.ObservableEvents;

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

/// <summary>A WPF control that shows a live chart with its title, legends and settings panels.</summary>
[System.Diagnostics.DebuggerDisplay("LiveChart: {First}")]
[SupportedOSPlatform("windows")]
public partial class LiveChart : ReactiveUserControl<LiveChartViewModel>
{
    /// <summary>The boundary used to distinguish manual scale interactions.</summary>
    private const double ManualScaleBoundary = 50;

    /// <summary>The coordinate marker text offset.</summary>
    private const float CoordinateMarkerTextOffset = 7;

    /// <summary>The duration used for the plot coordinate hover tooltip.</summary>
    private const int HoverTooltipDurationMilliseconds = 60_000;

    /// <summary>Holds subscriptions that the control creates in its constructor.</summary>
    private readonly CompositeDisposable _dd = [];

    /// <summary>The active link between the reactive plot sources and the chart, or null if there is none.</summary>
    private IReactivePlotConnection? _reactivePlotConnection;

    /// <summary>The subscription that applies crosshair visibility to the plot lines, or null if there is none.</summary>
    private IDisposable? _crosshairDisposable;

    /// <summary>Whether the next lock or unlock step must lock the plot.</summary>
    private bool _needLock;

    /// <summary>Whether the next scaling step must select automatic scaling.</summary>
    private bool _needAutoScale = true;

    /// <summary>Whether automatic scaling is selected.</summary>
    private bool _autoScaled;

    /// <summary>Whether the plot is locked against user input.</summary>
    private bool _locked = true;

    /// <summary>The axis line that the user is dragging, or null if none.</summary>
    private AxisLine? _plottableBeingDragged;

    /// <summary>Initializes a new instance of the <see cref="LiveChart"/> class.</summary>
    public LiveChart()
    {
        InitializeComponent();
        First = false;
        var useFixedNumberOfPoints = UseFixedNumberOfPoints;
        var numberPointsPlotted = NumberPointsPlotted;
        LiveChartViewModel viewModel = new(MainChartGrid);
        viewModel.UseFixedNumberOfPoints = useFixedNumberOfPoints;
        viewModel.NumberPointsPlotted = numberPointsPlotted;
        ViewModel = viewModel;
        DataContext = ViewModel;
        ToolTipService.SetInitialShowDelay(ViewModel.WpfPlot1vm!, 0);
        ToolTipService.SetShowDuration(ViewModel.WpfPlot1vm!, HoverTooltipDurationMilliseconds);
        _ = ViewModel
            .ThrownExceptions.Subscribe(static ex => Debug.WriteLine($"Exception in LiveChart: {ex.Message}"))
            .DisposeWith(_dd);
        ExecuteLockUnlock();
        ExecuteManAutoScale();
        _ = this.WhenActivated(ElementBinding1);
    }

    /// <summary>Gets or sets a value indicating whether the first-use flag of the chart is set.</summary>
    /// <value>
    /// The default is <c>true</c>. The constructor sets it to <c>false</c>.
    /// </value>
    public bool First { get; set; } = true;

    /// <summary>Gets the right properties panel.</summary>
    public RightPropertiesView RightPropertiesPanel => RightProperties;

    /// <summary>Gets the chart title text block.</summary>
    public TextBlock ChartTitleTextBlock => Title;

    /// <summary>Gets the right legend scroll viewer.</summary>
    public ScrollViewer RightLegendViewer => RightLegend;

    /// <summary>Gets the top legend scroll viewer.</summary>
    public ScrollViewer TopLegendViewer => TopLegend;

    /// <summary>Sets up the bindings when the control is activated, and closes the plot connection when it is unloaded or deactivated.</summary>
    /// <param name="d">The collection that disposes the bindings on deactivation.</param>
    private void ElementBinding1(ActivationDisposable d)
    {
        _ = new ActionDisposable(DisposeReactivePlotConnection).DisposeWith(d);
        _ = this.Events().Unloaded.Subscribe(_ => DisposeReactivePlotConnection()).DisposeWith(d);
        BindRightProperties(d);
        BindChartMetadata(d);
    }

    /// <summary>Toggles the plot settings popup.</summary>
    /// <param name="sender">The settings button.</param>
    /// <param name="e">The click event.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void PlotSettings_Click(object sender, RoutedEventArgs e) => OpenPlotSettings();

    /// <summary>Binds the selected chart object to the right properties panel.</summary>
    /// <param name="disposables">The activation disposables.</param>
    private void BindRightProperties(ActivationDisposable disposables)
    {
        var viewModel = ViewModel!;
        _ = new PropertyObservable<Visibility>(
                viewModel,
                nameof(LiveChartViewModel.RightPropertyVisibility),
                static source => ((LiveChartViewModel)source).RightPropertyVisibility,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(visibility => RightPropertiesPanel.Visibility = visibility)
            .DisposeWith(disposables);

        _ = this.WhenAnyValue(static x => x.ViewModel!.SelectedSetting)
            .Where(static settings => settings is not null)
            .Select(static settings => settings!)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(settings =>
            {
                RightProperties.ViewModel!.ItemName = settings.ItemName;
                RightProperties.ViewModel!.LineWidth = settings.LineWidth;
                RightProperties.ViewModel!.LineColor = settings.Color;
                RightProperties.ViewModel!.ItemVisibility = settings.Visibility;
                RightProperties.ViewModel!.SelectedSetting = settings;
            })
            .DisposeWith(disposables);
    }

    /// <summary>Binds chart titles, legends, and point-window settings.</summary>
    /// <param name="disposables">The activation disposables.</param>
    private void BindChartMetadata(ActivationDisposable disposables)
    {
        var viewModel = ViewModel!;
        _ = new PropertyObservable<string>(
                viewModel,
                nameof(LiveChartViewModel.Title),
                static source => ((LiveChartViewModel)source).Title,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(title => ChartTitleTextBlock.Text = title)
            .DisposeWith(disposables);
        _ = new PropertyObservable<string>(
                viewModel,
                nameof(LiveChartViewModel.Title),
                static source => ((LiveChartViewModel)source).Title,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(title => ChartTitleTextBlock.Visibility = title == " " ? Visibility.Collapsed : Visibility.Visible)
            .DisposeWith(disposables);
        _ = new PropertyObservable<LegendPosition>(
                viewModel,
                nameof(LiveChartViewModel.LegendPosition),
                static source => ((LiveChartViewModel)source).LegendPosition,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(position => RightLegendViewer.Visibility = position == LegendPosition.Right
                ? Visibility.Visible
                : Visibility.Collapsed)
            .DisposeWith(disposables);
        _ = new PropertyObservable<LegendPosition>(
                viewModel,
                nameof(LiveChartViewModel.LegendPosition),
                static source => ((LiveChartViewModel)source).LegendPosition,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(position => TopLegendViewer.Visibility = position == LegendPosition.Top
                ? Visibility.Visible
                : Visibility.Collapsed)
            .DisposeWith(disposables);
        _ = new PropertyObservable<bool>(
                viewModel,
                nameof(LiveChartViewModel.UseFixedNumberOfPoints),
                static source => ((LiveChartViewModel)source).UseFixedNumberOfPoints,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(value => UseFixedNumberOfPoints = value)
            .DisposeWith(disposables);
        _ = new PropertyObservable<int>(
                viewModel,
                nameof(LiveChartViewModel.NumberPointsPlotted),
                static source => ((LiveChartViewModel)source).NumberPointsPlotted,
                true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(value => NumberPointsPlotted = value)
            .DisposeWith(disposables);
    }

    /// <summary>Opens the properties panel for the clicked series, or closes it if that series is already selected.</summary>
    /// <param name="sender">The clicked text block, whose data context is the series.</param>
    /// <param name="e">The mouse button event data.</param>
    private void IndexText_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is not TextBlock { DataContext: IPlottableUI item })
        {
            return;
        }

        var setting = item.ChartSettings;
        if (ViewModel!.SelectedSetting == setting)
        {
            ViewModel!.SelectedSetting = null;
            RightProperties.Visibility = Visibility.Collapsed;
            ViewModel!.RightPropertyVisibility = Visibility.Collapsed;
            return;
        }

        ViewModel!.SelectedSetting = setting;
        RightProperties.Visibility = Visibility.Visible;
        ViewModel!.RightPropertyVisibility = Visibility.Visible;
    }

    /// <summary>Turns the pointer value markers on if they are off, and off if they are on.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ExecuteMarkerOnOff() => SetPointerValues(!ViewModel!.CrossHairEnabled);

    /// <summary>Sets pointer markers for all supported series.</summary>
    /// <param name="enabled">Whether pointer values should be visible.</param>
    private void SetPointerValues(bool enabled)
    {
        ViewModel!.CrossHairEnabled = enabled;
        SynchronizePointerValues();
        ViewModel!.WpfPlot1vm?.Refresh();
    }

    /// <summary>Synchronizes supported per-series pointer markers.</summary>
    private void SynchronizePointerValues()
    {
        foreach (var settings in ViewModel!.SeriesSettings)
        {
            if (settings.PlotType is PlotType.Signal or PlotType.SignalXY)
            {
                settings.IsCrossHairVisible = ViewModel.CrossHairEnabled;
            }
        }

        foreach (var line in ViewModel.PlotLinesCollectionUI)
        {
            if (line is SignalUI or SignalXY_UI)
            {
                line.ChartSettings.IsCrossHairVisible = ViewModel.CrossHairEnabled;
            }
        }
    }

    /// <summary>Locks or unlocks the plot as requested, prepares the next request and refreshes the plot.</summary>
    private void ExecuteLockUnlock()
    {
        SetPlotLocked(_needLock);
        if (_needLock)
        {
            EnsureAutoScaleAfterLock();
        }

        _needLock = !(_needLock && _locked);
        ViewModel!.WpfPlot1vm?.Refresh();
    }

    /// <summary>Applies automatic or manual scaling as requested, locks the plot if it is unlocked, and refreshes it.</summary>
    private void ExecuteManAutoScale()
    {
        SetAutoScale(_needAutoScale);
        _needAutoScale = !(_needAutoScale && _autoScaled);
        if (!_locked)
        {
            _needLock = true;
            ExecuteLockUnlock();
        }

        ViewModel!.WpfPlot1vm?.Refresh();
    }

    /// <summary>Changes whether the plot accepts user input.</summary>
    /// <param name="locked">True to disable input and keep the plot scaling automatically.</param>
    private void SetPlotLocked(bool locked)
    {
        if (_locked == locked)
        {
            return;
        }

        var plot = ViewModel!.WpfPlot1vm!;
        plot.Plot.Axes.ContinuouslyAutoscale = locked;
        if (locked)
        {
            plot.UserInputProcessor.Disable();
        }
        else
        {
            plot.UserInputProcessor.Enable();
        }

        _locked = locked;
    }

    /// <summary>Changes which axes keep scaling to fit the data.</summary>
    /// <param name="enabled">True to scale all axes. False to fix the Y limits at -50 and 50 and scale only X.</param>
    private void SetAutoScale(bool enabled)
    {
        if (_autoScaled == enabled)
        {
            return;
        }

        var model = ViewModel!;
        var axes = model.WpfPlot1vm!.Plot.Axes;
        axes.ContinuouslyAutoscale = true;
        if (enabled)
        {
            axes.ContinuousAutoscaleAction = LiveChartViewModel.AutoScaleAll();
        }
        else
        {
            foreach (var verticalAxis in model.YAxisList)
            {
                axes.SetLimitsY(-ManualScaleBoundary, ManualScaleBoundary, verticalAxis);
            }

            axes.ContinuousAutoscaleAction = LiveChartViewModel.AutoScaleX(xaxis: model.XAxis1);
        }

        _autoScaled = enabled;
    }

    /// <summary>Rebuilds the Y axes from <c>YAxisName</c>. It does nothing without a view model, or if the names or colors are missing or empty.</summary>
    private void YAxisSetup()
    {
        var (yNames, hexColors) = YAxisName;
        if (ViewModel is null || yNames is null || hexColors is null || yNames.Count == 0 || hexColors.Count == 0)
        {
            return;
        }

        ViewModel.YAxesSetup(YAxisName);
    }
}
