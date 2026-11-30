// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CrissCross.Maui.UI;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using ReactiveUI;

namespace CrissCross.MAUI.Test;

/// <summary>Reactive manual-QA view model for the gallery feature playground.</summary>
[System.Diagnostics.DebuggerDisplay("ControlsGalleryViewModel: {RunImportCommand}")]
public sealed class ControlsGalleryViewModel : RxObject
{
    /// <summary>Default sample page index for initial gallery pagination.</summary>
    private const int InitialPageIndex = 1;

    /// <summary>Default sample page index used after refreshing imported data.</summary>
    private const int RefreshedPageIndex = 0;

    /// <summary>Default number of sample rows displayed by the pager.</summary>
    private const int SamplePageSize = 10;

    /// <summary>Total number of rows in the deterministic sample data set.</summary>
    private const int SampleTotalItemCount = 42;

    /// <summary>Number of matching rows shown after applying the sample search text.</summary>
    private const int FilteredResultCount = 7;

    /// <summary>Activation heartbeat interval in seconds.</summary>
    private const int ActivationHeartbeatSeconds = 5;

    /// <summary>Number of hours included by the default range sample.</summary>
    private const int DefaultRangeHours = -4;

    /// <summary>Initial command progress shown by the busy command sample.</summary>
    private const double ImportStartingProgress = 0.35;

    /// <summary>Artificial import delay for deterministic manual QA feedback.</summary>
    private const int ImportDelayMilliseconds = 250;

    /// <summary>Artificial search delay for deterministic manual QA feedback.</summary>
    private const int SearchDelayMilliseconds = 150;

    /// <summary>Provides the NormalTemperature sample value.</summary>
    private const double NormalTemperature = 72.4;

    /// <summary>Provides the TemperatureMaximum sample value.</summary>
    private const double TemperatureMaximum = 100;

    /// <summary>Provides the TemperatureLowAlarm sample value.</summary>
    private const double TemperatureLowAlarm = 10;

    /// <summary>Provides the TemperatureHighAlarm sample value.</summary>
    private const double TemperatureHighAlarm = 90;

    /// <summary>Provides the AlarmPressure sample value.</summary>
    private const double AlarmPressure = 126.8;

    /// <summary>Provides the PressureMaximum sample value.</summary>
    private const double PressureMaximum = 140;

    /// <summary>Provides the PressureHighAlarm sample value.</summary>
    private const double PressureHighAlarm = 120;

    /// <summary>Provides the FlowMaximum sample value.</summary>
    private const double FlowMaximum = 500;

    /// <summary>Provides the alarms chip key.</summary>
    private const string AlarmsChipKey = "alarms";

    /// <summary>Provides the review step key.</summary>
    private const string ReviewStepKey = "review";

    /// <summary>Provides the clock used by the gallery.</summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>Provides the _isOperationRunning member.</summary>
    private ObservableAsPropertyHelper<bool>? _isOperationRunning;

    /// <summary>Provides the _searchText member.</summary>
    private string? _searchText = "pump alarm";

    /// <summary>Provides the _searchState member.</summary>
    private SearchQueryState _searchState;

    /// <summary>Provides the _paginationState member.</summary>
    private PaginationState _paginationState;

    /// <summary>Provides the _currentRange member.</summary>
    private DateTimeRange _currentRange;

    /// <summary>Provides the _segmentState member.</summary>
    private SegmentedSelectionState _segmentState;

    /// <summary>Provides the _chipGroupState member.</summary>
    private ChipGroupState _chipGroupState;

    /// <summary>Provides the _stepperState member.</summary>
    private StepperState _stepperState;

    /// <summary>Provides the _selectedTheme member.</summary>
    private ThemeChoice _selectedTheme;

    /// <summary>Provides the _themeState member.</summary>
    private ThemePreferenceState _themeState;

    /// <summary>Initializes a new instance of the <see cref="ControlsGalleryViewModel"/> class.</summary>
    public ControlsGalleryViewModel()
        : this(TimeProvider.System)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ControlsGalleryViewModel"/> class.</summary>
    /// <param name="timeProvider">The clock used by the gallery.</param>
    public ControlsGalleryViewModel(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        _timeProvider = timeProvider;
        DisplayName = "Reactive feature playground";
        _searchState = CreateSearchState(_searchText, false);
        _paginationState = new(InitialPageIndex, SamplePageSize, SampleTotalItemCount);
        _currentRange = CreateRange(_timeProvider.GetLocalNow());
        _segmentState = new(CreateSegments(), "table");
        _chipGroupState = new(CreateChips(AlarmsChipKey), ChipGroupSelectionMode.Multiple);
        _stepperState = new(CreateSteps(ReviewStepKey), ReviewStepKey, StepperOrientation.Horizontal);
        _themeState = CreateThemeState(_selectedTheme);

        RunImportCommand = ReactiveCommand.CreateFromTask(RunImportAsync);
        SearchCommand = ReactiveCommand.CreateFromTask<string>(SearchAsync);
        ClearSearchCommand = ReactiveCommand.Create(ClearSearch);
        PageRequestCommand = ReactiveCommand.Create<PageRequest>(ApplyPageRequest);
        RangeChangedCommand = ReactiveCommand.Create<DateTimeRange>(ApplyRange);
        SegmentChangedCommand = ReactiveCommand.Create<string>(ApplySegment);
        ChipChangedCommand = ReactiveCommand.Create<string>(ApplyChip);
        StepRequestedCommand = ReactiveCommand.Create<string>(ApplyStep);
        ThemeChangedCommand = ReactiveCommand.Create<ThemeChoice>(ApplyTheme);
    }

    /// <summary>Gets the async command used by the command button and busy overlay demos.</summary>
    public ReactiveCommand<Unit, Unit> RunImportCommand { get; }

    /// <summary>Gets the search submit command.</summary>
    public ReactiveCommand<string, Unit> SearchCommand { get; }

    /// <summary>Gets the search clear command.</summary>
    public ReactiveCommand<Unit, Unit> ClearSearchCommand { get; }

    /// <summary>Gets the page request command used by DataPager.</summary>
    public ReactiveCommand<PageRequest, Unit> PageRequestCommand { get; }

    /// <summary>Gets the date range command.</summary>
    public ReactiveCommand<DateTimeRange, Unit> RangeChangedCommand { get; }

    /// <summary>Gets the segmented selection command.</summary>
    public ReactiveCommand<string, Unit> SegmentChangedCommand { get; }

    /// <summary>Gets the chip selection command.</summary>
    public ReactiveCommand<string, Unit> ChipChangedCommand { get; }

    /// <summary>Gets the workflow step command.</summary>
    public ReactiveCommand<string, Unit> StepRequestedCommand { get; }

    /// <summary>Gets the theme changed command.</summary>
    public ReactiveCommand<ThemeChoice, Unit> ThemeChangedCommand { get; }

    /// <summary>Gets or sets the search text.</summary>
    public string? SearchText
    {
        get => _searchText;
        set
        {
            if (string.Equals(_searchText, value, StringComparison.Ordinal))
            {
                return;
            }

            _ = this.RaiseAndSetIfChanged(ref _searchText, value);
            SearchState = CreateSearchState(value, false);
        }
    }

    /// <summary>Gets the aggregate search state.</summary>
    public SearchQueryState SearchState
    {
        get => _searchState;
        private set => this.RaiseAndSetIfChanged(ref _searchState, value);
    }

    /// <summary>Gets the active busy operation, when any.</summary>
    public BusyOperation? CurrentOperation
    {
        get => field;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets a value indicating whether the async import command is executing.</summary>
    public bool IsOperationRunning =>
        (
            _isOperationRunning ??= RunImportCommand.IsExecuting.ToProperty(
                this,
                nameof(IsOperationRunning),
                scheduler: RxSchedulers.MainThreadScheduler)).Value;

    /// <summary>Gets the command button visual state.</summary>
    public CommandButtonState CommandState
    {
        get => field;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets normalized command progress.</summary>
    public double? CommandProgress
    {
        get => field;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets current pagination state.</summary>
    public PaginationState PaginationState
    {
        get => _paginationState;
        private set => this.RaiseAndSetIfChanged(ref _paginationState, value);
    }

    /// <summary>Gets the current date/time range.</summary>
    public DateTimeRange CurrentRange
    {
        get => _currentRange;
        private set => this.RaiseAndSetIfChanged(ref _currentRange, value);
    }

    /// <summary>Gets the segmented control state.</summary>
    public SegmentedSelectionState SegmentState
    {
        get => _segmentState;
        private set => this.RaiseAndSetIfChanged(ref _segmentState, value);
    }

    /// <summary>Gets the chip group state.</summary>
    public ChipGroupState ChipGroupState
    {
        get => _chipGroupState;
        private set => this.RaiseAndSetIfChanged(ref _chipGroupState, value);
    }

    /// <summary>Gets the stepper workflow state.</summary>
    public StepperState StepperState
    {
        get => _stepperState;
        private set => this.RaiseAndSetIfChanged(ref _stepperState, value);
    }

    /// <summary>Gets or sets the selected theme.</summary>
    public ThemeChoice SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (_selectedTheme != value)
            {
                _ = this.RaiseAndSetIfChanged(ref _selectedTheme, value);
            }

            ThemeState = CreateThemeState(value);
        }
    }

    /// <summary>Gets the current theme state.</summary>
    public ThemePreferenceState ThemeState
    {
        get => _themeState;
        private set => this.RaiseAndSetIfChanged(ref _themeState, value);
    }

    /// <summary>Gets the normal process-value sample.</summary>
    public ProcessValueState NormalProcessValue { get; } = new("Reactor temperature", NormalTemperature, "C", 0, TemperatureMaximum, TemperatureLowAlarm, TemperatureHighAlarm);

    /// <summary>Gets the alarm process-value sample.</summary>
    public ProcessValueState AlarmProcessValue { get; } = new("Line pressure", AlarmPressure, "bar", 0, PressureMaximum, new ProcessValueOptions { HighAlarmLimit = PressureHighAlarm });

    /// <summary>Gets the bad-quality process-value sample.</summary>
    public ProcessValueState BadQualityProcessValue { get; } = new("Flow transmitter", null, "L/min", 0, FlowMaximum, new ProcessValueOptions { IsGoodQuality = false });

    /// <summary>Gets deterministic platform notes for manual QA.</summary>
    public string PlatformNotes { get; } = GetPlatformNotes();

    /// <summary>Gets activation/disposal trace text.</summary>
    public string ActivationLog
    {
        get => field;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    } = "Not activated yet.";

    /// <inheritdoc/>
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
        ArgumentNullException.ThrowIfNull(e);
        ArgumentNullException.ThrowIfNull(disposables);

        var initialTimestamp = _timeProvider.GetLocalNow().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        ActivationLog = $"Activated {initialTimestamp} from {e.From?.Name ?? "<cold start>"}.";
        _ = Observable
            .Interval(TimeSpan.FromSeconds(ActivationHeartbeatSeconds), RxSchedulers.TaskpoolScheduler)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ =>
            {
                var heartbeatTimestamp = _timeProvider.GetLocalNow().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
                ActivationLog = $"Still active {heartbeatTimestamp}; dispose this page by navigating away.";
            })
            .DisposeWith(disposables);
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _isOperationRunning?.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Gets platform-specific notes for the current device.</summary>
    /// <returns>The platform notes.</returns>
    private static string GetPlatformNotes()
    {
        if (OperatingSystem.IsAndroid())
        {
            return "Android: touch-first layout, Material handlers, compact spacing.";
        }

        if (OperatingSystem.IsWindows())
        {
            return "Windows: desktop windowing with pointer and keyboard QA.";
        }

        return OperatingSystem.IsIOS()
            ? "iOS: safe-area and touch interaction QA."
            : "MAUI: platform-specific handlers are active for the current device.";
    }

    /// <summary>Creates a theme snapshot using the current MAUI requested theme for System.</summary>
    /// <param name="choice">The selected theme choice.</param>
    /// <returns>The theme snapshot.</returns>
    private static ThemePreferenceState CreateThemeState(ThemeChoice choice) =>
        new(choice, GetSystemTheme(), supportsHighContrast: true);

    /// <summary>Gets the current MAUI application theme as a shared concrete theme choice.</summary>
    /// <returns>The current concrete system theme choice.</returns>
    private static ThemeChoice GetSystemTheme() =>
        Application.Current?.RequestedTheme == AppTheme.Dark ? ThemeChoice.Dark : ThemeChoice.Light;

    /// <summary>Maps a shared theme choice to the MAUI app theme override.</summary>
    /// <param name="choice">The selected shared theme choice.</param>
    /// <returns>The MAUI app theme override.</returns>
    private static AppTheme ToApplicationTheme(ThemeChoice choice) => choice switch
    {
        ThemeChoice.Dark => AppTheme.Dark,
        ThemeChoice.Light => AppTheme.Light,
        _ => AppTheme.Unspecified,
    };

    /// <summary>Provides the CreateSearchState member.</summary>
    /// <param name="text">The text value.</param>
    /// <param name="isSearching">The isSearching value.</param>
    /// <returns>The result.</returns>
    private static SearchQueryState CreateSearchState(string? text, bool isSearching) =>
        new(
            text,
            debouncedText: text?.Trim(),
            submittedText: text?.Trim(),
            isSearching: isSearching,
            resultCount: string.IsNullOrWhiteSpace(text) ? SampleTotalItemCount : FilteredResultCount,
            filters:
            (FilterToken[])[
                new FilterToken("area", FilterOperator.Equals, "north", "Area: North"),
                new FilterToken("status", FilterOperator.NotEquals, "closed", "Status: Active"),]);

    /// <summary>Provides the CreateRange member.</summary>
    /// <param name="now">The now value.</param>
    /// <returns>The result.</returns>
    private static DateTimeRange CreateRange(DateTimeOffset now) =>
        new(now.AddHours(DefaultRangeHours), now, DateTimeRangePreset.Custom, "Last four hours");

    /// <summary>Provides the CreateSegments member.</summary>
    /// <returns>The result.</returns>
    private static SegmentItem[] CreateSegments() =>
        [new SegmentItem("table", "Table"), new SegmentItem("cards", "Cards"), new SegmentItem("timeline", "Timeline")];

    /// <summary>Provides the CreateChips member.</summary>
    /// <param name="selectedKey">The selectedKey value.</param>
    /// <returns>The result.</returns>
    private static ChipModel[] CreateChips(string selectedKey) =>
        [
            new ChipModel(AlarmsChipKey, "Alarms", new ChipModelOptions { IsSelected = selectedKey == AlarmsChipKey }),
            new ChipModel("events", "Events", new ChipModelOptions { IsSelected = selectedKey == "events" }),
            new ChipModel("quality", "Quality", new ChipModelOptions { IsSelected = selectedKey == "quality" }),];

    /// <summary>Provides the CreateSteps member.</summary>
    /// <param name="currentKey">The currentKey value.</param>
    /// <returns>The result.</returns>
    private static StepDescriptor[] CreateSteps(string currentKey) =>
        [
            new StepDescriptor(
                "connect",
                "Connect",
                new StepDescriptorOptions { Status = currentKey == "connect" ? StepStatus.Active : StepStatus.Completed }),
            new StepDescriptor(
                "query",
                "Query",
                new StepDescriptorOptions { Status = currentKey == "query" ? StepStatus.Active : StepStatus.Completed }),
            new StepDescriptor(
                ReviewStepKey,
                "Review",
                new StepDescriptorOptions { Status = currentKey == ReviewStepKey ? StepStatus.Active : StepStatus.Pending }),
            new StepDescriptor(
                "publish",
                "Publish",
                new StepDescriptorOptions { CanEnter = currentKey == ReviewStepKey }),];

    /// <summary>Provides the RunImportAsync member.</summary>
    /// <param name="cancellationToken">The cancellationToken value.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private async Task RunImportAsync(CancellationToken cancellationToken)
    {
        CommandState = CommandButtonState.Executing;
        CommandProgress = ImportStartingProgress;
        CurrentOperation = new(
            "Loading deterministic sample data",
            "Simulates a cancellable import without network access.",
            CommandProgress,
            ClearSearchCommand);

        await Task.Delay(ImportDelayMilliseconds, cancellationToken).ConfigureAwait(true);

        CommandProgress = 1.0;
        CurrentOperation = null;
        CommandState = CommandButtonState.Succeeded;
        PaginationState = new(RefreshedPageIndex, SamplePageSize, SampleTotalItemCount);
        SearchState = CreateSearchState(SearchText, false);
    }

    /// <summary>Provides the SearchAsync member.</summary>
    /// <param name="submittedText">The submittedText value.</param>
    /// <param name="cancellationToken">The cancellationToken value.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private async Task SearchAsync(string submittedText, CancellationToken cancellationToken)
    {
        SearchText = submittedText;
        SearchState = CreateSearchState(SearchText, true);
        await Task.Delay(SearchDelayMilliseconds, cancellationToken).ConfigureAwait(true);
        SearchState = CreateSearchState(SearchText, false);
    }

    /// <summary>Provides the ClearSearch member.</summary>
    private void ClearSearch()
    {
        SearchText = string.Empty;
        SearchState = CreateSearchState(SearchText, false);
    }

    /// <summary>Provides the ApplyPageRequest member.</summary>
    /// <param name="request">The request value.</param>
    private void ApplyPageRequest(PageRequest request) =>
        PaginationState = new(request.PageIndex, request.PageSize, SampleTotalItemCount);

    /// <summary>Provides the ApplyRange member.</summary>
    /// <param name="range">The range value.</param>
    private void ApplyRange(DateTimeRange range) => CurrentRange = range ?? CreateRange(_timeProvider.GetLocalNow());

    /// <summary>Provides the ApplySegment member.</summary>
    /// <param name="key">The key value.</param>
    private void ApplySegment(string key) => SegmentState = new(CreateSegments(), key);

    /// <summary>Provides the ApplyChip member.</summary>
    /// <param name="key">The key value.</param>
    private void ApplyChip(string key) => ChipGroupState = new(CreateChips(key), ChipGroupSelectionMode.Multiple);

    /// <summary>Provides the ApplyStep member.</summary>
    /// <param name="key">The key value.</param>
    private void ApplyStep(string key) => StepperState = new(CreateSteps(key), key, StepperOrientation.Horizontal);

    /// <summary>Provides the ApplyTheme member.</summary>
    /// <param name="choice">The choice value.</param>
    private void ApplyTheme(ThemeChoice choice)
    {
        if (Application.Current is { } application)
        {
            application.UserAppTheme = ToApplicationTheme(choice);
        }

        SelectedTheme = choice;
        if (Application.Current is not { } currentApplication)
        {
            return;
        }

        _ = currentApplication.Resources.UseCrissCrossMauiUiResources(ThemeState);
    }
}
